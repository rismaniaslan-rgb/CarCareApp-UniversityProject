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
    public class BatteryCheckModel : PageModel
    {
        private readonly AppDbContext _db;

        public BatteryCheckModel(AppDbContext db)
        {
            _db = db;
        }

        [BindProperty]
        public BatteryCheck NewCheck { get; set; } = new BatteryCheck();

        public List<Vehicle> Vehicles { get; set; } = new();
        public BatteryReplacement? LatestReplacement { get; set; }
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
                LatestReplacement = await _db.BatteryReplacements
                    .Where(r => r.VehicleId == SelectedVehicleId && !r.IsDeleted)
                    .OrderByDescending(r => r.ReplacementDate)
                    .FirstOrDefaultAsync();

                NewCheck.VehicleId = SelectedVehicleId;
                if (LatestReplacement != null)
                    NewCheck.BatteryReplacementId = LatestReplacement.Id;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            NewCheck.Notes ??= string.Empty;
            ModelState.Remove("NewCheck.Vehicle");
            ModelState.Remove("NewCheck.Replacement");

            if (NewCheck.BatteryReplacementId == 0 && NewCheck.VehicleId != 0)
            {
                var latest = await _db.BatteryReplacements
                    .Where(r => r.VehicleId == NewCheck.VehicleId && !r.IsDeleted)
                    .OrderByDescending(r => r.ReplacementDate)
                    .FirstOrDefaultAsync();
                if (latest != null)
                    NewCheck.BatteryReplacementId = latest.Id;
                else
                {
                    TempData["ErrorMessage"] = "No battery replacement found. Please log one first.";
                    await OnGetAsync(NewCheck.VehicleId);
                    return Page();
                }
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                TempData["ErrorMessage"] = $"Validation failed: {string.Join("; ", errors)}";
                await OnGetAsync(NewCheck.VehicleId);
                return Page();
            }

            NewCheck.CheckDate = DateTime.UtcNow;
            _db.BatteryChecks.Add(NewCheck);
            int saved = await _db.SaveChangesAsync();

            if (saved > 0)
            {
                // ---- Update vehicle odometer ----
                var vehicle = await _db.Vehicles.FindAsync(NewCheck.VehicleId);
                if (vehicle != null)
                {
                    double newKm = NewCheck.Unit == "MI"
                        ? NewCheck.OdometerReading * 1.609
                        : NewCheck.OdometerReading;
                    if (newKm > vehicle.CurrentOdometer)
                    {
                        vehicle.CurrentOdometer = newKm;
                        await _db.SaveChangesAsync();
                    }
                }
                // --------------------------------

                TempData["SuccessMessage"] = "✅ Battery check saved!";
                return RedirectToPage("/Index");
            }
            else
            {
                TempData["ErrorMessage"] = "⚠️ No changes were saved.";
                await OnGetAsync(NewCheck.VehicleId);
                return Page();
            }
        }
    }
}