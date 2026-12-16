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
    public class GearboxOilInspectionModel : PageModel
    {
        private readonly AppDbContext _db;

        public GearboxOilInspectionModel(AppDbContext db)
        {
            _db = db;
        }

        [BindProperty]
        public GearboxOilInspection NewInspection { get; set; } = new GearboxOilInspection();

        public List<Vehicle> Vehicles { get; set; } = new();
        public GearboxOilReplacement? LatestReplacement { get; set; }
        public int SelectedVehicleId { get; set; }

        public async Task<IActionResult> OnGetAsync(int? vehicleId)
        {
            var user = await _db.Users.FirstOrDefaultAsync();
            if (user == null) return RedirectToPage("/Setup");

            Vehicles = await _db.Vehicles
                .Where(v => v.UserId == user.Id && !v.IsDeleted)
                .OrderBy(v => v.Make)
                .ToListAsync();

            if (Vehicles.Any())
            {
                SelectedVehicleId = vehicleId ?? Vehicles.First().Id;
                LatestReplacement = await _db.GearboxOilReplacements
                    .Where(r => r.VehicleId == SelectedVehicleId && !r.IsDeleted)
                    .OrderByDescending(r => r.ReplacementDate)
                    .FirstOrDefaultAsync();

                NewInspection.VehicleId = SelectedVehicleId;
                if (LatestReplacement != null)
                    NewInspection.GearboxOilReplacementId = LatestReplacement.Id;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            NewInspection.Notes ??= string.Empty;
            ModelState.Remove("NewInspection.Vehicle");
            ModelState.Remove("NewInspection.Replacement");

            if (NewInspection.GearboxOilReplacementId == 0 && NewInspection.VehicleId != 0)
            {
                var latest = await _db.GearboxOilReplacements
                    .Where(r => r.VehicleId == NewInspection.VehicleId && !r.IsDeleted)
                    .OrderByDescending(r => r.ReplacementDate)
                    .FirstOrDefaultAsync();
                if (latest != null)
                    NewInspection.GearboxOilReplacementId = latest.Id;
                else
                {
                    TempData["ErrorMessage"] = "No gearbox oil replacement found. Please log one first.";
                    await OnGetAsync(NewInspection.VehicleId);
                    return Page();
                }
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                TempData["ErrorMessage"] = $"Validation failed: {string.Join("; ", errors)}";
                await OnGetAsync(NewInspection.VehicleId);
                return Page();
            }

            NewInspection.InspectionDate = DateTime.UtcNow;
            _db.GearboxOilInspections.Add(NewInspection);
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

                TempData["SuccessMessage"] = "✅ Gearbox oil inspection saved!";
                return RedirectToPage("/Index");
            }
            else
            {
                TempData["ErrorMessage"] = "⚠️ No changes were saved.";
                await OnGetAsync(NewInspection.VehicleId);
                return Page();
            }
        }
    }
}