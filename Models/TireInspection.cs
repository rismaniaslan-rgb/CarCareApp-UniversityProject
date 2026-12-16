using System;

namespace CarCareApp.Models
{
    public class TireInspection
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; } = null!;
        public int TireReplacementId { get; set; }
        public TireReplacement Replacement { get; set; } = null!;
        public DateTime InspectionDate { get; set; }
        public double OdometerReading { get; set; }
        public string Unit { get; set; } = "KM";

        // Four tread depths
        public double FrontLeftDepth { get; set; }
        public double FrontRightDepth { get; set; }
        public double RearLeftDepth { get; set; }
        public double RearRightDepth { get; set; }

        // Optional pressure
        public double? FrontPressure { get; set; }
        public double? RearPressure { get; set; }

        // Rotation
        public bool WasRotated { get; set; }
        public string RotationPattern { get; set; } = string.Empty; // Standard, X-pattern, Spare

        public string WearPattern { get; set; } = string.Empty; // Even, Inner, Outer, Cupping, Feathering

        public string? Notes { get; set; }
        public bool IsDeleted { get; set; }
    }
}