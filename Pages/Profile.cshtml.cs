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
    public class ProfileModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly OilService _oilService;

        public ProfileModel(AppDbContext db, OilService oilService)
        {
            _db = db;
            _oilService = oilService;
        }

        public User? CurrentUser { get; set; }
        public List<Vehicle> Vehicles { get; set; } = new();

        public int VehicleHealthPercent { get; set; }
        public string VehicleHealthStatus { get; set; } = "No Data";
        public string VehicleHealthColor { get; set; } = "#64748b";
        public string VehicleHealthLabel { get; set; } = "No Data";

        [BindProperty]
        public User? UpdatedUser { get; set; }

        [BindProperty]
        public Vehicle NewVehicle { get; set; } = new Vehicle();

        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }

        public int TotalVehicles { get; set; }
        public int ServicesDone { get; set; }
        public int UpcomingServices { get; set; }
        public int AttentionItems { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            SuccessMessage = TempData["SuccessMessage"] as string;
            ErrorMessage = TempData["ErrorMessage"] as string;

            CurrentUser = await _db.Users.FirstOrDefaultAsync();
            if (CurrentUser == null)
                return RedirectToPage("/Setup");

            Vehicles = await _db.Vehicles
                .Where(v => v.UserId == CurrentUser.Id && !v.IsDeleted)
                .OrderByDescending(v => v.IsDefault)
                .ThenBy(v => v.Make)
                .ToListAsync();

            TotalVehicles = Vehicles.Count;
            var replacements = await _db.OilReplacements.Where(r => !r.IsDeleted).CountAsync();
            var inspections = await _db.OilInspections.Where(i => !i.IsDeleted).CountAsync();
            ServicesDone = replacements + inspections;

            var latestReplacement = await _db.OilReplacements
                .Where(r => !r.IsDeleted)
                .OrderByDescending(r => r.ReplacementDate)
                .FirstOrDefaultAsync();
            var latestInspection = await _db.OilInspections
                .Where(i => !i.IsDeleted)
                .OrderByDescending(i => i.InspectionDate)
                .FirstOrDefaultAsync();
            var health = _oilService.CalculateOilHealth(latestReplacement, latestInspection);

            VehicleHealthPercent = health.HealthPercentage;
            VehicleHealthStatus = health.OverallHealth;
            VehicleHealthColor = VehicleHealthPercent > 70 ? "#10b981" : (VehicleHealthPercent > 40 ? "#f59e0b" : "#ef4444");
            VehicleHealthLabel = VehicleHealthStatus == "Good" ? "Good Health" : (VehicleHealthStatus == "Inspect" ? "Needs Attention" : "Critical");

            UpcomingServices = (VehicleHealthStatus == "Replace Soon" || VehicleHealthStatus == "Overdue") ? 1 : 0;
            AttentionItems = (VehicleHealthStatus == "Inspect" || VehicleHealthStatus == "Critical") ? 1 : 0;

            UpdatedUser = new User
            {
                Id = CurrentUser.Id,
                FirstName = CurrentUser.FirstName,
                LastName = CurrentUser.LastName,
                PhoneNumber = CurrentUser.PhoneNumber,
                Email = CurrentUser.Email,
                Address = CurrentUser.Address,
            };

            ViewData["UserFullName"] = CurrentUser.FullName;
            ViewData["UserFirstName"] = CurrentUser.FirstName;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("UpdatedUser");

            if (UpdatedUser == null || UpdatedUser.Id == 0)
            {
                var current = await _db.Users.FirstOrDefaultAsync();
                if (current == null)
                {
                    TempData["ErrorMessage"] = "User not found.";
                    return RedirectToPage();
                }
                UpdatedUser ??= new User();
                UpdatedUser.Id = current.Id;
            }

            var user = await _db.Users.FindAsync(UpdatedUser.Id);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToPage();
            }

            user.FirstName = UpdatedUser.FirstName;
            user.LastName = UpdatedUser.LastName;
            user.PhoneNumber = UpdatedUser.PhoneNumber;
            user.Email = UpdatedUser.Email;
            user.Address = UpdatedUser.Address;

            await _db.SaveChangesAsync();
            TempData["SuccessMessage"] = "✅ Profile updated successfully!";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostAddVehicleAsync()
        {
            ModelState.Remove("UpdatedUser");
            CurrentUser = await _db.Users.FirstOrDefaultAsync();
            if (CurrentUser == null)
                return RedirectToPage("/Setup");

            ModelState.Remove("NewVehicle.User");

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                TempData["ErrorMessage"] = $"Validation failed: {string.Join("; ", errors)}";
                return RedirectToPage();
            }

            NewVehicle.UserId = CurrentUser.Id;
            NewVehicle.CreatedDate = DateTime.UtcNow;

            var existingVehicles = await _db.Vehicles
                .Where(v => v.UserId == CurrentUser.Id && !v.IsDeleted)
                .ToListAsync();

            if (!existingVehicles.Any())
                NewVehicle.IsDefault = true;
            else if (NewVehicle.IsDefault)
            {
                foreach (var v in existingVehicles)
                    v.IsDefault = false;
            }

            _db.Vehicles.Add(NewVehicle);
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = $"✅ Vehicle '{NewVehicle.FullName}' added successfully!";
            return RedirectToPage();
        }

        // ✅ CHANGED: OnPost → OnGet
        public async Task<IActionResult> OnGetSetDefaultAsync(int id)
        {
            var vehicle = await _db.Vehicles.FindAsync(id);
            if (vehicle != null)
            {
                var userVehicles = await _db.Vehicles
                    .Where(v => v.UserId == vehicle.UserId && !v.IsDeleted)
                    .ToListAsync();
                foreach (var v in userVehicles)
                    v.IsDefault = false;
                vehicle.IsDefault = true;
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = "✅ Vehicle activated as primary.";
            }
            else
            {
                TempData["ErrorMessage"] = "Vehicle not found.";
            }
            return RedirectToPage();
        }

        // ✅ CHANGED: OnPost → OnGet
        public async Task<IActionResult> OnGetDeleteVehicleAsync(int id)
        {
            var vehicle = await _db.Vehicles.FirstOrDefaultAsync(v => v.Id == id);
            if (vehicle != null)
            {
                vehicle.IsDeleted = true;
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = $"🗑️ Vehicle '{vehicle.FullName}' deleted.";
            }
            else
            {
                TempData["ErrorMessage"] = "Vehicle not found.";
            }
            return RedirectToPage();
        }
    }
}