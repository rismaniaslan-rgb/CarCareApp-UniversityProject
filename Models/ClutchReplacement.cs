using System;
using System.Collections.Generic;

namespace CarCareApp.Models
{
    public class ClutchReplacement
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; } = null!;
        public DateTime ReplacementDate { get; set; }
        public double OdometerReading { get; set; }
        public string Unit { get; set; } = "KM";
        public string Brand { get; set; } = string.Empty;
        public string ClutchType { get; set; } = string.Empty; // Organic, Ceramic, Kevlar
        public double BitePoint { get; set; }
        public bool IsDeleted { get; set; }
        public List<ClutchInspection> Inspections { get; set; } = new();
    }
}