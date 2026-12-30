using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CarCareApp.Data;
using CarCareApp.Models;
using CarCareApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarCareApp.Pages
{
    public class AllHistoryModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly OilService _oilService;

        public AllHistoryModel(AppDbContext db, OilService oilService)
        {
            _db = db;
            _oilService = oilService;
        }

        public List<HistoryItem> HistoryItems { get; set; } = new();

        public async Task OnGetAsync()
        {
            var items = new List<HistoryItem>();

            var user = await _db.Users.FirstOrDefaultAsync();
            if (user == null) return;

            // ----- OIL INSPECTIONS -----
            var oilInspections = await _db.OilInspections
                .Include(i => i.Vehicle)
                .Where(i => !i.IsDeleted)
                .OrderByDescending(i => i.InspectionDate)
                .ToListAsync();

            foreach (var insp in oilInspections)
            {
                var health = _oilService.GetCombinedHealth(insp.OilColorHex, insp.Stickiness);
                var odometer = $"{insp.OdometerReading} {insp.Unit}";
                var vehicleName = insp.Vehicle?.FullName ?? "Deleted Vehicle";

                items.Add(new HistoryItem
                {
                    Id = insp.Id,
                    Type = "Inspection",
                    Component = "Oil",
                    Date = insp.InspectionDate,
                    Odometer = odometer,
                    VehicleName = vehicleName,
                    Status = health,
                    OilColorHex = insp.OilColorHex,
                    Stickiness = insp.Stickiness,
                    Notes = insp.Notes,
                    Details = $"{insp.OilColorHex} • {insp.Stickiness}" + (string.IsNullOrEmpty(insp.Notes) ? "" : $" • {insp.Notes}")
                });
            }

            // ----- OIL REPLACEMENTS -----
            var oilReplacements = await _db.OilReplacements
                .Include(r => r.Vehicle)
                .Where(r => !r.IsDeleted)
                .OrderByDescending(r => r.ReplacementDate)
                .ToListAsync();

            foreach (var rep in oilReplacements)
            {
                var odometer = $"{rep.OdometerReading} {rep.Unit}";
                var vehicleName = rep.Vehicle?.FullName ?? "Deleted Vehicle";

                items.Add(new HistoryItem
                {
                    Id = rep.Id,
                    Type = "Replacement",
                    Component = "Oil",
                    Date = rep.ReplacementDate,
                    Odometer = odometer,
                    VehicleName = vehicleName,
                    Status = "",
                    OilName = rep.OilName,
                    ApiGrade = rep.ApiGrade,
                    Viscosity = rep.Viscosity,
                    CapacityLiters = rep.CapacityLiters,
                    Details = $"{rep.OilName} ({rep.ApiGrade}, {rep.Viscosity}) • {rep.CapacityLiters}L"
                });
            }

            // ---- Brake Replacements ----
            var brakeReplacements = await _db.BrakeReplacements
                .Include(r => r.Vehicle)
                .Where(r => !r.IsDeleted)
                .OrderByDescending(r => r.ReplacementDate)
                .ToListAsync();

            foreach (var brakeRep in brakeReplacements)
            {
                items.Add(new HistoryItem
                {
                    Id = brakeRep.Id,
                    Type = "Replacement",
                    Component = "Brake Pads",
                    Date = brakeRep.ReplacementDate,
                    Odometer = $"{brakeRep.OdometerReading} {brakeRep.Unit}",
                    VehicleName = brakeRep.Vehicle?.FullName ?? "Deleted",
                    BrakeBrand = brakeRep.Brand,
                    BrakeType = brakeRep.Type,
                    InitialThickness = brakeRep.InitialThickness
                });
            }

            // ---- Brake Inspections ----
            var brakeInspections = await _db.BrakeInspections
                .Include(i => i.Vehicle)
                .Where(i => !i.IsDeleted)
                .OrderByDescending(i => i.InspectionDate)
                .ToListAsync();

            foreach (var brakeInsp in brakeInspections)
            {
                var status = brakeInsp.CurrentThickness > 4 ? "Good" : (brakeInsp.CurrentThickness > 3 ? "Inspect" : "Critical");
                items.Add(new HistoryItem
                {
                    Id = brakeInsp.Id,
                    Type = "Inspection",
                    Component = "Brake Pads",
                    Date = brakeInsp.InspectionDate,
                    Odometer = $"{brakeInsp.OdometerReading} {brakeInsp.Unit}",
                    VehicleName = brakeInsp.Vehicle?.FullName ?? "Deleted",
                    Status = status,
                    CurrentThickness = brakeInsp.CurrentThickness,
                    WearPattern = brakeInsp.WearPattern,
                    Notes = brakeInsp.Notes
                });
            }

            // ---- Tire Replacements ----
            var tireReplacements = await _db.TireReplacements
                .Include(r => r.Vehicle)
                .Where(r => !r.IsDeleted)
                .OrderByDescending(r => r.ReplacementDate)
                .ToListAsync();

            foreach (var tireRep in tireReplacements)
            {
                items.Add(new HistoryItem
                {
                    Id = tireRep.Id,
                    Type = "Replacement",
                    Component = "Tires",
                    Date = tireRep.ReplacementDate,
                    Odometer = $"{tireRep.OdometerReading} {tireRep.Unit}",
                    VehicleName = tireRep.Vehicle?.FullName ?? "Deleted",
                    TireBrand = tireRep.Brand,
                    TireSeason = tireRep.Season,
                    TireDimensions = tireRep.Dimensions,
                    InitialTreadDepth = tireRep.InitialTreadDepth
                });
            }

            // ---- Tire Inspections ----
            var tireInspections = await _db.TireInspections
                .Include(i => i.Vehicle)
                .Where(i => !i.IsDeleted)
                .OrderByDescending(i => i.InspectionDate)
                .ToListAsync();

            foreach (var tireInsp in tireInspections)
            {
                double avgDepth = (tireInsp.FrontLeftDepth + tireInsp.FrontRightDepth + tireInsp.RearLeftDepth + tireInsp.RearRightDepth) / 4.0;
                var status = avgDepth > 4 ? "Good" : (avgDepth > 3 ? "Inspect" : "Critical");
                items.Add(new HistoryItem
                {
                    Id = tireInsp.Id,
                    Type = "Inspection",
                    Component = "Tires",
                    Date = tireInsp.InspectionDate,
                    Odometer = $"{tireInsp.OdometerReading} {tireInsp.Unit}",
                    VehicleName = tireInsp.Vehicle?.FullName ?? "Deleted",
                    Status = status,
                    AvgTreadDepth = Math.Round(avgDepth, 1),
                    WearPattern = tireInsp.WearPattern,
                    FrontPressure = tireInsp.FrontPressure,
                    RearPressure = tireInsp.RearPressure,
                    WasRotated = tireInsp.WasRotated,
                    RotationPattern = tireInsp.RotationPattern,
                    Notes = tireInsp.Notes
                });
            }

            // ---- Gearbox Oil Replacements ----
            var gearboxOilReplacements = await _db.GearboxOilReplacements
                .Include(r => r.Vehicle)
                .Where(r => !r.IsDeleted)
                .OrderByDescending(r => r.ReplacementDate)
                .ToListAsync();

            foreach (var rep in gearboxOilReplacements)
            {
                items.Add(new HistoryItem
                {
                    Id = rep.Id,
                    Type = "Replacement",
                    Component = "Gearbox Oil",
                    Date = rep.ReplacementDate,
                    Odometer = $"{rep.OdometerReading} {rep.Unit}",
                    VehicleName = rep.Vehicle?.FullName ?? "Deleted",
                    GearboxOilBrand = rep.Brand,
                    GearboxOilType = rep.OilType,
                    GearboxOilViscosity = rep.Viscosity,
                    GearboxOilCapacity = rep.CapacityLiters
                });
            }

            // ---- Gearbox Oil Inspections ----
            var gearboxOilInspections = await _db.GearboxOilInspections
                .Include(i => i.Vehicle)
                .Where(i => !i.IsDeleted)
                .OrderByDescending(i => i.InspectionDate)
                .ToListAsync();

            foreach (var insp in gearboxOilInspections)
            {
                var status = insp.OilCondition == "Clean" ? "Good" : (insp.OilCondition == "Contaminated" ? "Inspect" : "Critical");
                if (insp.OilSmell == "Burnt" && status != "Critical") status = "Inspect";
                items.Add(new HistoryItem
                {
                    Id = insp.Id,
                    Type = "Inspection",
                    Component = "Gearbox Oil",
                    Date = insp.InspectionDate,
                    Odometer = $"{insp.OdometerReading} {insp.Unit}",
                    VehicleName = insp.Vehicle?.FullName ?? "Deleted",
                    Status = status,
                    GearboxOilLevel = insp.OilLevel,
                    GearboxOilColorHex = insp.OilColorHex,
                    GearboxOilSmell = insp.OilSmell,
                    GearboxOilCondition = insp.OilCondition,
                    Notes = insp.Notes
                });
            }

            // ---- Clutch Replacements ----
            var clutchReplacements = await _db.ClutchReplacements
                .Include(r => r.Vehicle)
                .Where(r => !r.IsDeleted)
                .OrderByDescending(r => r.ReplacementDate)
                .ToListAsync();

            foreach (var rep in clutchReplacements)
            {
                items.Add(new HistoryItem
                {
                    Id = rep.Id,
                    Type = "Replacement",
                    Component = "Clutch",
                    Date = rep.ReplacementDate,
                    Odometer = $"{rep.OdometerReading} {rep.Unit}",
                    VehicleName = rep.Vehicle?.FullName ?? "Deleted",
                    ClutchBrand = rep.Brand,
                    ClutchType = rep.ClutchType,
                    BitePoint = rep.BitePoint
                });
            }

            // ---- Clutch Inspections ----
            var clutchInspections = await _db.ClutchInspections
                .Include(i => i.Vehicle)
                .Where(i => !i.IsDeleted)
                .OrderByDescending(i => i.InspectionDate)
                .ToListAsync();

            foreach (var insp in clutchInspections)
            {
                var status = insp.IsSlipping ? "Critical" : (insp.PedalFeel != "Normal" ? "Inspect" : "Good");
                items.Add(new HistoryItem
                {
                    Id = insp.Id,
                    Type = "Inspection",
                    Component = "Clutch",
                    Date = insp.InspectionDate,
                    Odometer = $"{insp.OdometerReading} {insp.Unit}",
                    VehicleName = insp.Vehicle?.FullName ?? "Deleted",
                    Status = status,
                    BitePoint = insp.BitePoint,
                    PedalFeel = insp.PedalFeel,
                    IsSlipping = insp.IsSlipping,
                    ClutchNoise = insp.Noise,
                    Notes = insp.Notes
                });
            }

            // ---- Battery Replacements ----
            var batteryReps = await _db.BatteryReplacements
                .Include(r => r.Vehicle)
                .Where(r => !r.IsDeleted)
                .OrderByDescending(r => r.ReplacementDate)
                .ToListAsync();
            foreach (var rep in batteryReps)
            {
                items.Add(new HistoryItem
                {
                    Id = rep.Id,
                    Type = "Replacement",
                    Component = "Battery",
                    Date = rep.ReplacementDate,
                    Odometer = $"{rep.OdometerReading} {rep.Unit}",
                    VehicleName = rep.Vehicle?.FullName ?? "Deleted",
                    Details = $"{rep.Brand} ({rep.Type}) • {rep.CapacityAh}Ah • {rep.RatedCCA} CCA",
                    BatteryBrand = rep.Brand,
                    BatteryType = rep.Type,
                    BatteryCapacityAh = rep.CapacityAh,
                    BatteryRatedCCA = rep.RatedCCA
                });
            }

            // ---- Battery Checks ----
            var batteryChecks = await _db.BatteryChecks
                .Include(c => c.Vehicle)
                .Where(c => !c.IsDeleted)
                .OrderByDescending(c => c.CheckDate)
                .ToListAsync();
            foreach (var check in batteryChecks)
            {
                var status = check.Voltage >= 12.6 ? "Good" : (check.Voltage >= 12.4 ? "Inspect" : "Critical");
                items.Add(new HistoryItem
                {
                    Id = check.Id,
                    Type = "Inspection",
                    Component = "Battery",
                    Date = check.CheckDate,
                    Odometer = $"{check.OdometerReading} {check.Unit}",
                    VehicleName = check.Vehicle?.FullName ?? "Deleted",
                    Status = status,
                    Details = $"{check.Voltage}V • CCA: {(check.MeasuredCCA.HasValue ? check.MeasuredCCA.Value.ToString() : "N/A")} • Corrosion: {(check.HasCorrosion ? "Yes" : "No")}",
                    BatteryVoltage = check.Voltage,
                    BatteryMeasuredCCA = check.MeasuredCCA,
                    BatteryHasCorrosion = check.HasCorrosion,
                    Notes = check.Notes
                });
            }

            // ---- Coolant Replacements ----
            var coolantReps = await _db.CoolantReplacements
                .Include(r => r.Vehicle)
                .Where(r => !r.IsDeleted)
                .OrderByDescending(r => r.ReplacementDate)
                .ToListAsync();
            foreach (var rep in coolantReps)
            {
                items.Add(new HistoryItem
                {
                    Id = rep.Id,
                    Type = "Replacement",
                    Component = "Coolant",
                    Date = rep.ReplacementDate,
                    Odometer = $"{rep.OdometerReading} {rep.Unit}",
                    VehicleName = rep.Vehicle?.FullName ?? "Deleted",
                    Details = $"{rep.Brand} ({rep.Color}) • {rep.Type} • {rep.Dilution} • {rep.CapacityLiters}L",
                    CoolantBrand = rep.Brand,
                    CoolantColor = rep.Color,
                    CoolantType = rep.Type,
                    CoolantCapacityLiters = rep.CapacityLiters,
                    CoolantDilution = rep.Dilution
                });
            }

            // ---- Coolant Inspections ----
            var coolantInsps = await _db.CoolantInspections
                .Include(i => i.Vehicle)
                .Where(i => !i.IsDeleted)
                .OrderByDescending(i => i.InspectionDate)
                .ToListAsync();
            foreach (var insp in coolantInsps)
            {
                var status = insp.ColorCondition == "Milky" ? "Critical" : (insp.ColorCondition == "Rusty" || insp.ColorCondition == "Oily" ? "Inspect" : "Good");
                items.Add(new HistoryItem
                {
                    Id = insp.Id,
                    Type = "Inspection",
                    Component = "Coolant",
                    Date = insp.InspectionDate,
                    Odometer = $"{insp.OdometerReading} {insp.Unit}",
                    VehicleName = insp.Vehicle?.FullName ?? "Deleted",
                    Status = status,
                    Details = $"Level: {insp.Level} • Color: {insp.ColorCondition} • pH: {insp.PhCondition} • Freeze: {(insp.FreezePoint.HasValue ? insp.FreezePoint.Value.ToString() + "°C" : "N/A")}",
                    CoolantLevel = insp.Level,
                    CoolantColorCondition = insp.ColorCondition,
                    CoolantPhCondition = insp.PhCondition,
                    CoolantFreezePoint = insp.FreezePoint,
                    Notes = insp.Notes
                });
            }

            HistoryItems = items.OrderByDescending(i => i.Date).ToList();
        }
    }

    public class HistoryItem
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Component { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Odometer { get; set; } = string.Empty;
        public string VehicleName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;

        // ---- Oil ----
        public string? OilName { get; set; }
        public string? ApiGrade { get; set; }
        public string? Viscosity { get; set; }
        public double? CapacityLiters { get; set; }
        public string? OilColorHex { get; set; }
        public string? Stickiness { get; set; }
        public string? OilNotes { get; set; }

        // ---- Brake Pads ----
        public string? BrakeBrand { get; set; }
        public string? BrakeType { get; set; }
        public double? InitialThickness { get; set; }
        public double? CurrentThickness { get; set; }
        public string? WearPattern { get; set; }

        // ---- Tires ----
        public string? TireBrand { get; set; }
        public string? TireSeason { get; set; }
        public string? TireDimensions { get; set; }
        public double? InitialTreadDepth { get; set; }
        public double? AvgTreadDepth { get; set; }
        public double? FrontPressure { get; set; }
        public double? RearPressure { get; set; }
        public bool? WasRotated { get; set; }
        public string? RotationPattern { get; set; }

        // ---- Gearbox Oil ----
        public string? GearboxOilBrand { get; set; }
        public string? GearboxOilType { get; set; }
        public string? GearboxOilViscosity { get; set; }
        public double? GearboxOilCapacity { get; set; }
        public string? GearboxOilLevel { get; set; }
        public string? GearboxOilColorHex { get; set; }
        public string? GearboxOilSmell { get; set; }
        public string? GearboxOilCondition { get; set; }

        // ---- Clutch ----
        public string? ClutchBrand { get; set; }
        public string? ClutchType { get; set; }
        public double? BitePoint { get; set; }
        public string? PedalFeel { get; set; }
        public bool? IsSlipping { get; set; }
        public string? ClutchNoise { get; set; }

        // ---- Battery ----
        public string? BatteryBrand { get; set; }
        public string? BatteryType { get; set; }
        public int? BatteryCapacityAh { get; set; }
        public int? BatteryRatedCCA { get; set; }
        public double? BatteryVoltage { get; set; }
        public int? BatteryMeasuredCCA { get; set; }
        public bool? BatteryHasCorrosion { get; set; }

        // ---- Coolant ----
        public string? CoolantBrand { get; set; }
        public string? CoolantColor { get; set; }
        public string? CoolantType { get; set; }
        public double? CoolantCapacityLiters { get; set; }
        public string? CoolantDilution { get; set; }
        public string? CoolantLevel { get; set; }
        public string? CoolantColorCondition { get; set; }
        public string? CoolantPhCondition { get; set; }
        public double? CoolantFreezePoint { get; set; }

        public string? Notes { get; set; }
    }
}