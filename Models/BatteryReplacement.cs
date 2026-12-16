using System;

namespace CarCareApp.Models
{
    public class BatteryReplacement
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; } = null!;
        public DateTime ReplacementDate { get; set; }
        public double OdometerReading { get; set; }
        public string Unit { get; set; } = "KM";
        public string Brand { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // Lead-Acid, AGM, EFB, Lithium
        public int CapacityAh { get; set; }
        public int RatedCCA { get; set; }
        public bool IsDeleted { get; set; }
    }
}