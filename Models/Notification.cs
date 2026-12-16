using System;

namespace CarCareApp.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public int OilChangeRecordId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; } = false;
        public DateTime CreatedDate { get; set; }
        public string Type { get; set; } = string.Empty; // "Inspection", "Replacement"
        public string Severity { get; set; } = string.Empty; // "Info", "Warning", "Critical"
        public int? VehicleId { get; set; }
        public string? VehicleName { get; set; }
    }
}