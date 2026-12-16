using System;
using System.Collections.Generic;

namespace CarCareApp.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public List<Vehicle> Vehicles { get; set; } = new();

        public string FullName => $"{FirstName} {LastName}";
    }
}