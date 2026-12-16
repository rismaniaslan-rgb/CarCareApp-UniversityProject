using System;

namespace CarCareApp.Models
{
    public class CoolantReplacement
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; } = null!;
        public DateTime ReplacementDate { get; set; }
        public double OdometerReading { get; set; }
        public string Unit { get; set; } = "KM";
        public string Brand { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty; // Green, Orange, Pink, Blue
        public string Type { get; set; } = string.Empty; // IAT, OAT, HOAT
        public double CapacityLiters { get; set; }
        public string Dilution { get; set; } = string.Empty; // 50/50, 70/30, Pre-mixed
        public bool IsDeleted { get; set; }
    }
}