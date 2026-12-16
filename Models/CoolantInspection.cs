using CarCareApp.Models;

public class CoolantInspection
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;
    public int CoolantReplacementId { get; set; }
    public CoolantReplacement Replacement { get; set; } = null!;
    public DateTime InspectionDate { get; set; }
    public double OdometerReading { get; set; }
    public string Unit { get; set; } = "KM";
    public string Level { get; set; } = string.Empty;
    public string ColorCondition { get; set; } = string.Empty;
    public string PhCondition { get; set; } = string.Empty;
    public double? FreezePoint { get; set; }
    public string? Notes { get; set; }
    public bool IsDeleted { get; set; }
}