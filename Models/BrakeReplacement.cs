using System;
using System.Collections.Generic;

namespace CarCareApp.Models
{
    public class BrakeReplacement
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; } = null!;
        public DateTime ReplacementDate { get; set; }
        public double OdometerReading { get; set; }
        public string Unit { get; set; } = "KM";
        public string Brand { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // Ceramic, Semi-Metallic, Organic
        public double InitialThickness { get; set; } = 10.0; // mm
        public bool IsDeleted { get; set; }
        public List<BrakeInspection> Inspections { get; set; } = new();
    }
}