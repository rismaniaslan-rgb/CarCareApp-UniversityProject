using System;

namespace CarCareApp.Models
{
    public class BatteryCheck
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; } = null!;
        public int BatteryReplacementId { get; set; }
        public BatteryReplacement Replacement { get; set; } = null!;
        public DateTime CheckDate { get; set; }
        public double OdometerReading { get; set; }
        public string Unit { get; set; } = "KM";
        public double Voltage { get; set; } // measured voltage
        public int? MeasuredCCA { get; set; } // optional
        public bool HasCorrosion { get; set; }
        public string? Notes { get; set; }
        public bool IsDeleted { get; set; }
    }
}