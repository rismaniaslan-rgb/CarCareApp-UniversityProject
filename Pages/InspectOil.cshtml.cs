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
    public class InspectOilModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly OilService _oilService;

        public InspectOilModel(AppDbContext db, OilService oilService)
        {
            _db = db;
            _oilService = oilService;
        }

        [BindProperty]
        public OilInspection NewInspection { get; set; } = new OilInspection();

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
            NewInspection.Notes ??= string.Empty;
            ModelState.Remove("NewInspection.Vehicle");
            ModelState.Remove("NewInspection.Replacement");

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                TempData["ErrorMessage"] = $"Validation failed: {string.Join("; ", errors)}";
                await OnGetAsync();
                return Page();
            }

            NewInspection.InspectionDate = DateTime.UtcNow;

            _db.OilInspections.Add(NewInspection);
            int saved = await _db.SaveChangesAsync();

            if (saved > 0)
            {
                // ---- Update vehicle odometer ----
                var vehicle = await _db.Vehicles.FindAsync(NewInspection.VehicleId);
                if (vehicle != null)
                {
                    double newKm = NewInspection.Unit == "MI"
                        ? NewInspection.OdometerReading * 1.609
                        : NewInspection.OdometerReading;
                    if (newKm > vehicle.CurrentOdometer)
                    {
                        vehicle.CurrentOdometer = newKm;
                        await _db.SaveChangesAsync();
                    }
                }
                // --------------------------------

                TempData["SuccessMessage"] = "✅ Inspection saved successfully!";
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