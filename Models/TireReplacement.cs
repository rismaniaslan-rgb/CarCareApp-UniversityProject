using System;
using System.Collections.Generic;

namespace CarCareApp.Models
{
    public class TireReplacement
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; } = null!;
        public DateTime ReplacementDate { get; set; }
        public double OdometerReading { get; set; }
        public string Unit { get; set; } = "KM";
        public string Brand { get; set; } = string.Empty;
        public string Season { get; set; } = string.Empty; // Summer, All-Season, Winter
        public string Dimensions { get; set; } = string.Empty; // e.g. "225/45R17"
        public double InitialTreadDepth { get; set; } = 8.0; // mm
        public bool IsDeleted { get; set; }
        public List<TireInspection> Inspections { get; set; } = new();
    }
}