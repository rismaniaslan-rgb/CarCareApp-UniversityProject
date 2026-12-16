using System;

namespace CarCareApp.Models
{
    public class ClutchInspection
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; } = null!;
        public int ClutchReplacementId { get; set; }
        public ClutchReplacement Replacement { get; set; } = null!;
        public DateTime InspectionDate { get; set; }
        public double OdometerReading { get; set; }
        public string Unit { get; set; } = "KM";
        public double BitePoint { get; set; }
        public string PedalFeel { get; set; } = string.Empty;
        public bool IsSlipping { get; set; }
        public string Noise { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public bool IsDeleted { get; set; }
    }
}