using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CarCareApp.Data;
using CarCareApp.Models;
using CarCareApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarCareApp.Pages
{
    public class ReplaceOilModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly OilService _oilService;

        public ReplaceOilModel(AppDbContext db, OilService oilService)
        {
            _db = db;
            _oilService = oilService;
        }

        [BindProperty]
        public OilReplacement NewReplacement { get; set; } = new OilReplacement();

        public List<Vehicle> Vehicles { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _db.Users.FirstOrDefaultAsync();
            if (user == null)
                return RedirectToPage("/Setup");

            Vehicles = await _db.Vehicles
                .Where(v => v.UserId == user.Id && !v.IsDeleted)
                .OrderBy(v => v.Make)
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Remove navigation property validation
            ModelState.Remove("NewReplacement.Vehicle");
            ModelState.Remove("NewReplacement.Inspections");

            // Validate BEFORE touching the vehicle odometer
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                TempData["ErrorMessage"] = $"Validation failed: {string.Join("; ", errors)}";
                await OnGetAsync();
                return Page();
            }

            NewReplacement.ReplacementDate = DateTime.UtcNow;

            _db.OilReplacements.Add(NewReplacement);
            int saved = await _db.SaveChangesAsync();

            if (saved > 0)
            {
                // ---- Update vehicle odometer (only after successful save) ----
                var vehicle = await _db.Vehicles.FindAsync(NewReplacement.VehicleId);
                if (vehicle != null)
                {
                    double newOdometerKm = NewReplacement.Unit == "MI"
                        ? NewReplacement.OdometerReading * 1.609
                        : NewReplacement.OdometerReading;
                    if (newOdometerKm > vehicle.CurrentOdometer)
                    {
                        vehicle.CurrentOdometer = newOdometerKm;
                        await _db.SaveChangesAsync();
                    }
                }
                // --------------------------------

                TempData["SuccessMessage"] = $"✅ Oil replacement logged for vehicle: {NewReplacement.VehicleId}";
                return RedirectToPage("/Index");
            }
            else
            {
                TempData["ErrorMessage"] = "⚠️ No changes were saved. Please try again.";
                await OnGetAsync();
                return Page();
            }
        }
    }
}