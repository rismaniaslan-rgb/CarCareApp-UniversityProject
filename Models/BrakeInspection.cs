using System;

namespace CarCareApp.Models
{
    public class BrakeInspection
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; } = null!;
        public int BrakeReplacementId { get; set; }
        public BrakeReplacement Replacement { get; set; } = null!;
        public DateTime InspectionDate { get; set; }
        public double OdometerReading { get; set; }
        public string Unit { get; set; } = "KM";
        public double CurrentThickness { get; set; } // mm
        public string WearPattern { get; set; } = string.Empty; // Even, Inner/Outer, Cupping, Glazing
        public string? Notes { get; set; }
        public bool IsDeleted { get; set; }
    }
}