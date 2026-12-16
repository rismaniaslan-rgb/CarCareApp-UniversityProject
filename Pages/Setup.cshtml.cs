using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CarCareApp.Data;
using CarCareApp.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CarCareApp.Pages
{
    public class SetupModel : PageModel
    {
        private readonly AppDbContext _db;

        public SetupModel(AppDbContext db)
        {
            _db = db;
        }

        [BindProperty]
        public User NewUser { get; set; } = new User();

        [BindProperty]
        public Vehicle NewVehicle { get; set; } = new Vehicle();

        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            // If user already has a vehicle, redirect to dashboard
            var hasVehicle = await _db.Vehicles.AnyAsync(v => !v.IsDeleted);
            if (hasVehicle)
            {
                return RedirectToPage("/Index");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Validate
            if (string.IsNullOrWhiteSpace(NewUser.FirstName) || string.IsNullOrWhiteSpace(NewUser.LastName))
            {
                ErrorMessage = "Please enter your full name.";
                return Page();
            }
            if (string.IsNullOrWhiteSpace(NewVehicle.Make) || string.IsNullOrWhiteSpace(NewVehicle.Model) || NewVehicle.Year < 1900)
            {
                ErrorMessage = "Please fill in all required vehicle fields (Make, Model, Year).";
                return Page();
            }

            // Check if a user already exists (should not, but just in case)
            var existingUser = await _db.Users.FirstOrDefaultAsync();
            if (existingUser != null)
            {
                // Use existing user
                NewUser.Id = existingUser.Id;
                NewUser.FirstName = NewUser.FirstName;
                NewUser.LastName = NewUser.LastName;
                NewUser.CreatedDate = existingUser.CreatedDate;
            }
            else
            {
                // Create new user
                NewUser.CreatedDate = DateTime.UtcNow;
                _db.Users.Add(NewUser);
                await _db.SaveChangesAsync();
            }

            // Now create vehicle
            NewVehicle.UserId = NewUser.Id;
            NewVehicle.CreatedDate = DateTime.UtcNow;
            NewVehicle.IsDefault = true; // first vehicle becomes default
            NewVehicle.IsDeleted = false;

            _db.Vehicles.Add(NewVehicle);
            await _db.SaveChangesAsync();

            // Redirect to dashboard
            return RedirectToPage("/Index");
        }
    }
}