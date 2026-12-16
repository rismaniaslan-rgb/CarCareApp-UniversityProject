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
    public class CoolantReplacementModel : PageModel
    {
        private readonly AppDbContext _db;

        public CoolantReplacementModel(AppDbContext db)
        {
            _db = db;
        }

        [BindProperty]
        public CoolantReplacement NewReplacement { get; set; } = new CoolantReplacement();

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

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                TempData["ErrorMessage"] = $"Validation failed: {string.Join("; ", errors)}";
                await OnGetAsync();
                return Page();
            }

            NewReplacement.ReplacementDate = DateTime.UtcNow;
            _db.CoolantReplacements.Add(NewReplacement);
            int saved = await _db.SaveChangesAsync();

            if (saved > 0)
            {
                TempData["SuccessMessage"] = "✅ Coolant replacement logged!";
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