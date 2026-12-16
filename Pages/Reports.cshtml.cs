using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CarCareApp.Data;
using CarCareApp.Models;
using CarCareApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace CarCareApp.Pages
{
    public class ReportsModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly OilService _oilService;
        private readonly BrakeService _brakeService;
        private readonly TireService _tireService;
        private readonly GearboxService _gearboxService;
        private readonly BatteryService _batteryService;
        private readonly CoolantService _coolantService;

        public ReportsModel(
            AppDbContext db,
            OilService oilService,
            BrakeService brakeService,
            TireService tireService,
            GearboxService gearboxService,
            BatteryService batteryService,
            CoolantService coolantService)
        {
            _db = db;
            _oilService = oilService;
            _brakeService = brakeService;
            _tireService = tireService;
            _gearboxService = gearboxService;
            _batteryService = batteryService;
            _coolantService = coolantService;
        }

        public User? CurrentUser { get; set; }
        public Vehicle? SelectedVehicle { get; set; }
        public List<Vehicle> Vehicles { get; set; } = new();

        // JSON data for the chart (each component has its own array of TimelineEvent)
        public string ChartDataJson { get; set; } = "{}";
        public string VehicleName { get; set; } = "";

        public async Task<IActionResult> OnGetAsync(int? vehicleId)
        {
            // Load user
            CurrentUser = await _db.Users.FirstOrDefaultAsync();
            if (CurrentUser == null) return RedirectToPage("/Setup");

            // Load vehicles
            Vehicles = await _db.Vehicles
                .Where(v => v.UserId == CurrentUser.Id && !v.IsDeleted)
                .OrderByDescending(v => v.IsDefault)
                .ThenBy(v => v.Make)
                .ToListAsync();

            // Determine selected vehicle
            if (vehicleId.HasValue && vehicleId.Value > 0)
                SelectedVehicle = Vehicles.FirstOrDefault(v => v.Id == vehicleId.Value);
            if (SelectedVehicle == null)
                SelectedVehicle = Vehicles.FirstOrDefault(v => v.IsDefault) ?? Vehicles.FirstOrDefault();

            if (SelectedVehicle == null)
            {
                return Page();
            }

            VehicleName = SelectedVehicle.FullName;

            // ---- Gather events per component ----
            var componentEvents = new Dictionary<string, List<TimelineEvent>>();

            // Helper to add events
            void AddEvent(string component, DateTime date, string type, int health, string details)
            {
                if (!componentEvents.ContainsKey(component))
                    componentEvents[component] = new List<TimelineEvent>();
                componentEvents[component].Add(new TimelineEvent
                {
                    Date = date,
                    Component = component,
                    Type = type,
                    Health = health,
                    Details = details
                });
            }

            // ---- Oil ----
            var oilReplacements = await _db.OilReplacements
                .Where(r => r.VehicleId == SelectedVehicle.Id && !r.IsDeleted)
                .ToListAsync();
            foreach (var r in oilReplacements)
            {
                AddEvent("Oil", r.ReplacementDate, "Replacement", 100,
                    $"{r.OilName} ({r.ApiGrade}, {r.Viscosity}) • {r.CapacityLiters}L • Odometer: {r.OdometerReading} {r.Unit}");
            }

            var oilInspections = await _db.OilInspections
                .Where(i => i.VehicleId == SelectedVehicle.Id && !i.IsDeleted)
                .ToListAsync();
            foreach (var i in oilInspections)
            {
                var rep = oilReplacements.LastOrDefault(r => r.ReplacementDate <= i.InspectionDate);
                if (rep != null)
                {
                    var health = _oilService.CalculateOilHealth(rep, i);
                    AddEvent("Oil", i.InspectionDate, "Inspection", health.HealthPercentage,
                        $"Color: {i.OilColorHex} • Stickiness: {i.Stickiness} • Odometer: {i.OdometerReading} {i.Unit}");
                }
            }

            // ---- Brake Pads ----
            var brakeReplacements = await _db.BrakeReplacements
                .Where(r => r.VehicleId == SelectedVehicle.Id && !r.IsDeleted)
                .ToListAsync();
            foreach (var r in brakeReplacements)
            {
                AddEvent("Brake Pads", r.ReplacementDate, "Replacement", 100,
                    $"{r.Brand} ({r.Type}) • {r.InitialThickness}mm • Odometer: {r.OdometerReading} {r.Unit}");
            }

            var brakeInspections = await _db.BrakeInspections
                .Where(i => i.VehicleId == SelectedVehicle.Id && !i.IsDeleted)
                .ToListAsync();
            foreach (var i in brakeInspections)
            {
                var rep = brakeReplacements.LastOrDefault(r => r.ReplacementDate <= i.InspectionDate);
                if (rep != null)
                {
                    var health = _brakeService.CalculateBrakeHealth(rep, i);
                    AddEvent("Brake Pads", i.InspectionDate, "Inspection", health.HealthPercentage,
                        $"Thickness: {i.CurrentThickness}mm • Wear: {i.WearPattern} • Odometer: {i.OdometerReading} {i.Unit}");
                }
            }

            // ---- Tires ----
            var tireReplacements = await _db.TireReplacements
                .Where(r => r.VehicleId == SelectedVehicle.Id && !r.IsDeleted)
                .ToListAsync();
            foreach (var r in tireReplacements)
            {
                AddEvent("Tires", r.ReplacementDate, "Replacement", 100,
                    $"{r.Brand} ({r.Season}) • {r.Dimensions} • {r.InitialTreadDepth}mm • Odometer: {r.OdometerReading} {r.Unit}");
            }

            var tireInspections = await _db.TireInspections
                .Where(i => i.VehicleId == SelectedVehicle.Id && !i.IsDeleted)
                .ToListAsync();
            foreach (var i in tireInspections)
            {
                var rep = tireReplacements.LastOrDefault(r => r.ReplacementDate <= i.InspectionDate);
                if (rep != null)
                {
                    var health = _tireService.CalculateTireHealth(rep, i);
                    AddEvent("Tires", i.InspectionDate, "Inspection", health.HealthPercentage,
                        $"Avg Depth: {(i.FrontLeftDepth + i.FrontRightDepth + i.RearLeftDepth + i.RearRightDepth) / 4:F1}mm • Wear: {i.WearPattern} • Odometer: {i.OdometerReading} {i.Unit}");
                }
            }

            // ---- Gearbox Oil ----
            var gbReplacements = await _db.GearboxOilReplacements
                .Where(r => r.VehicleId == SelectedVehicle.Id && !r.IsDeleted)
                .ToListAsync();
            foreach (var r in gbReplacements)
            {
                AddEvent("Gearbox Oil", r.ReplacementDate, "Replacement", 100,
                    $"{r.Brand} ({r.OilType}) • {r.Viscosity} • {r.CapacityLiters}L • Odometer: {r.OdometerReading} {r.Unit}");
            }

            var gbInspections = await _db.GearboxOilInspections
                .Where(i => i.VehicleId == SelectedVehicle.Id && !i.IsDeleted)
                .ToListAsync();
            foreach (var i in gbInspections)
            {
                var rep = gbReplacements.LastOrDefault(r => r.ReplacementDate <= i.InspectionDate);
                if (rep != null)
                {
                    var health = _gearboxService.CalculateGearboxOilHealth(rep, i);
                    AddEvent("Gearbox Oil", i.InspectionDate, "Inspection", health.HealthPercentage,
                        $"Level: {i.OilLevel} • Smell: {i.OilSmell} • Condition: {i.OilCondition} • Odometer: {i.OdometerReading} {i.Unit}");
                }
            }

            // ---- Clutch ----
            var clutchReplacements = await _db.ClutchReplacements
                .Where(r => r.VehicleId == SelectedVehicle.Id && !r.IsDeleted)
                .ToListAsync();
            foreach (var r in clutchReplacements)
            {
                AddEvent("Clutch", r.ReplacementDate, "Replacement", 100,
                    $"{r.Brand} ({r.ClutchType}) • Bite: {r.BitePoint}% • Odometer: {r.OdometerReading} {r.Unit}");
            }

            var clutchInspections = await _db.ClutchInspections
                .Where(i => i.VehicleId == SelectedVehicle.Id && !i.IsDeleted)
                .ToListAsync();
            foreach (var i in clutchInspections)
            {
                var rep = clutchReplacements.LastOrDefault(r => r.ReplacementDate <= i.InspectionDate);
                if (rep != null)
                {
                    var health = _gearboxService.CalculateClutchHealth(rep, i);
                    AddEvent("Clutch", i.InspectionDate, "Inspection", health.HealthPercentage,
                        $"Bite: {i.BitePoint}% • Pedal: {i.PedalFeel} • Slipping: {(i.IsSlipping ? "Yes" : "No")} • Odometer: {i.OdometerReading} {i.Unit}");
                }
            }

            // ---- Battery ----
            var batteryReplacements = await _db.BatteryReplacements
                .Where(r => r.VehicleId == SelectedVehicle.Id && !r.IsDeleted)
                .ToListAsync();
            foreach (var r in batteryReplacements)
            {
                AddEvent("Battery", r.ReplacementDate, "Replacement", 100,
                    $"{r.Brand} ({r.Type}) • {r.CapacityAh}Ah • {r.RatedCCA}CCA • Odometer: {r.OdometerReading} {r.Unit}");
            }

            var batteryChecks = await _db.BatteryChecks
                .Where(c => c.VehicleId == SelectedVehicle.Id && !c.IsDeleted)
                .ToListAsync();
            foreach (var c in batteryChecks)
            {
                var rep = batteryReplacements.LastOrDefault(r => r.ReplacementDate <= c.CheckDate);
                if (rep != null)
                {
                    var health = _batteryService.CalculateBatteryHealth(rep, c);
                    AddEvent("Battery", c.CheckDate, "Inspection", health.HealthPercentage,
                        $"Voltage: {c.Voltage}V • CCA: {(c.MeasuredCCA.HasValue ? c.MeasuredCCA.Value.ToString() : "N/A")} • Corrosion: {(c.HasCorrosion ? "Yes" : "No")} • Odometer: {c.OdometerReading} {c.Unit}");
                }
            }

            // ---- Coolant ----
            var coolantReplacements = await _db.CoolantReplacements
                .Where(r => r.VehicleId == SelectedVehicle.Id && !r.IsDeleted)
                .ToListAsync();
            foreach (var r in coolantReplacements)
            {
                AddEvent("Coolant", r.ReplacementDate, "Replacement", 100,
                    $"{r.Brand} ({r.Color}) • {r.Type} • {r.Dilution} • {r.CapacityLiters}L • Odometer: {r.OdometerReading} {r.Unit}");
            }

            var coolantInspections = await _db.CoolantInspections
                .Where(i => i.VehicleId == SelectedVehicle.Id && !i.IsDeleted)
                .ToListAsync();
            foreach (var i in coolantInspections)
            {
                var rep = coolantReplacements.LastOrDefault(r => r.ReplacementDate <= i.InspectionDate);
                if (rep != null)
                {
                    var health = _coolantService.CalculateCoolantHealth(rep, i);
                    AddEvent("Coolant", i.InspectionDate, "Inspection", health.HealthPercentage,
                        $"Level: {i.Level} • Color: {i.ColorCondition} • pH: {i.PhCondition} • Freeze: {(i.FreezePoint.HasValue ? i.FreezePoint.Value.ToString() + "°C" : "N/A")} • Odometer: {i.OdometerReading} {i.Unit}");
                }
            }

            // ---- Sort events per component by date ----
            foreach (var key in componentEvents.Keys.ToList())
            {
                componentEvents[key] = componentEvents[key].OrderBy(e => e.Date).ToList();
            }

            // ---- Serialize to JSON ----
            ChartDataJson = JsonConvert.SerializeObject(componentEvents, new JsonSerializerSettings
            {
                Formatting = Formatting.Indented,
                DateTimeZoneHandling = DateTimeZoneHandling.Utc
            });

            return Page();
        }
    }

    public class TimelineEvent
    {
        public DateTime Date { get; set; }
        public string Component { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public int Health { get; set; }
        public string Details { get; set; } = string.Empty;
    }
}