using System;

namespace CarCareApp.Models
{
    public class GearboxOilInspection
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; } = null!;
        public int GearboxOilReplacementId { get; set; }
        public GearboxOilReplacement Replacement { get; set; } = null!;
        public DateTime InspectionDate { get; set; }
        public double OdometerReading { get; set; }
        public string Unit { get; set; } = "KM";
        public string OilLevel { get; set; } = string.Empty; // OK, Low, Overfilled
        public string OilColorHex { get; set; } = "#FFD700";
        public string OilSmell { get; set; } = string.Empty; // Normal, Burnt, Sweet
        public string OilCondition { get; set; } = string.Empty; // Clean, Contaminated, Milky
        public string? Notes { get; set; }
        public bool IsDeleted { get; set; }
    }
}