using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CarCareApp.Data;
using CarCareApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarCareApp.Pages
{
    public class GearboxOilReplacementModel : PageModel
    {
        private readonly AppDbContext _db;

        public GearboxOilReplacementModel(AppDbContext db)
        {
            _db = db;
        }

        [BindProperty]
        public GearboxOilReplacement NewReplacement { get; set; } = new GearboxOilReplacement();

        public List<Vehicle> Vehicles { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _db.Users.FirstOrDefaultAsync();
            if (user == null) return RedirectToPage("/Setup");

            Vehicles = await _db.Vehicles
                .Where(v => v.UserId == user.Id && !v.IsDeleted)
                .OrderBy(v => v.Make)
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("NewReplacement.Vehicle");
            ModelState.Remove("NewReplacement.Inspections");

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                TempData["ErrorMessage"] = $"Validation failed: {string.Join("; ", errors)}";
                await OnGetAsync();
                return Page();
            }

            NewReplacement.ReplacementDate = DateTime.UtcNow;
            _db.GearboxOilReplacements.Add(NewReplacement);
            int saved = await _db.SaveChangesAsync();

            if (saved > 0)
            {
                // ---- Update vehicle odometer ----
                var vehicle = await _db.Vehicles.FindAsync(NewReplacement.VehicleId);
                if (vehicle != null)
                {
                    double newKm = NewReplacement.Unit == "MI"
                        ? NewReplacement.OdometerReading * 1.609
                        : NewReplacement.OdometerReading;
                    if (newKm > vehicle.CurrentOdometer)
                    {
                        vehicle.CurrentOdometer = newKm;
                        await _db.SaveChangesAsync();
                    }
                }
                // --------------------------------

                TempData["SuccessMessage"] = "✅ Gearbox oil replacement logged!";
                return RedirectToPage("/Index");
            }
            else
            {
                TempData["ErrorMessage"] = "⚠️ No changes were saved.";
                await OnGetAsync();
                return Page();
            }
        }
    }
}