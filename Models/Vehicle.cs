using System;
using System.Collections.Generic;

namespace CarCareApp.Models
{
    public class Vehicle
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public string Name { get; set; } = string.Empty;
        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; } = DateTime.UtcNow.Year;
        public string? VIN { get; set; }
        public string? Color { get; set; }
        public string? LicensePlate { get; set; }
        public string? Notes { get; set; }
        public bool IsDefault { get; set; } = false;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;

        // 🆕 Current odometer (in KM)
        public double CurrentOdometer { get; set; }

        // Navigation properties (unchanged)
        public List<OilReplacement> OilReplacements { get; set; } = new();
        public List<OilInspection> OilInspections { get; set; } = new();
        public List<BrakeReplacement> BrakeReplacements { get; set; } = new();
        public List<BrakeInspection> BrakeInspections { get; set; } = new();
        public List<TireReplacement> TireReplacements { get; set; } = new();
        public List<TireInspection> TireInspections { get; set; } = new();
        public List<GearboxOilReplacement> GearboxOilReplacements { get; set; } = new();
        public List<GearboxOilInspection> GearboxOilInspections { get; set; } = new();
        public List<ClutchReplacement> ClutchReplacements { get; set; } = new();
        public List<ClutchInspection> ClutchInspections { get; set; } = new();
        public List<BatteryReplacement> BatteryReplacements { get; set; } = new();
        public List<CoolantReplacement> CoolantReplacements { get; set; } = new();

        public string DisplayName => $"{Year} {Make} {Model}";
        public string FullName => string.IsNullOrEmpty(Name) ? DisplayName : $"{Name} ({DisplayName})";
    }
}