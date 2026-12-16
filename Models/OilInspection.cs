using System;

namespace CarCareApp.Models
{
    public class OilInspection
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; } = null!;
        public DateTime InspectionDate { get; set; }
        public double OdometerReading { get; set; }
        public string Unit { get; set; } = "KM";
        public string OilColorHex { get; set; } = "#FFD700";
        public string Stickiness { get; set; } = string.Empty;
        public string? Notes { get; set; }  // ✅ Now optional
        public bool IsDeleted { get; set; }
        public int? OilReplacementId { get; set; }
        public OilReplacement? Replacement { get; set; }
    }
}