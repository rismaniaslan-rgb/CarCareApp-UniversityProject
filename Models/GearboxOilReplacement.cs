using System;
using System.Collections.Generic;

namespace CarCareApp.Models
{
    public class GearboxOilReplacement
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; } = null!;
        public DateTime ReplacementDate { get; set; }
        public double OdometerReading { get; set; }
        public string Unit { get; set; } = "KM";
        public string Brand { get; set; } = string.Empty;
        public string OilType { get; set; } = string.Empty; // Manual, Automatic, CVT, DCT
        public string Viscosity { get; set; } = string.Empty; // 75W-90, ATF, CVTF, etc.
        public double CapacityLiters { get; set; }
        public bool IsDeleted { get; set; }
        public List<GearboxOilInspection> Inspections { get; set; } = new();
    }
}