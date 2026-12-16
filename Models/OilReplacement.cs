using System;
using System.Collections.Generic;

namespace CarCareApp.Models
{
    public class OilReplacement
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }  // Foreign key to Vehicle
        public Vehicle Vehicle { get; set; } = null!;
        public DateTime ReplacementDate { get; set; }
        public double OdometerReading { get; set; }
        public string Unit { get; set; } = "KM";
        public string OilName { get; set; } = string.Empty;
        public string ApiGrade { get; set; } = string.Empty;
        public string Viscosity { get; set; } = string.Empty;
        public double CapacityLiters { get; set; }
        public bool IsDeleted { get; set; }
        public List<OilInspection> Inspections { get; set; } = new();
    }
}