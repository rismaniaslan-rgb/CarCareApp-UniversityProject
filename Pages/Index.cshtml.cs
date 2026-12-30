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

namespace CarCareApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly OilService _oilService;
        private readonly BrakeService _brakeService;
        private readonly TireService _tireService;
        private readonly GearboxService _gearboxService;
        private readonly BatteryService _batteryService;
        private readonly CoolantService _coolantService;

        public IndexModel(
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

        // ---- User & Vehicle ----
        public User? CurrentUser { get; set; }
        public Vehicle? DefaultVehicle { get; set; }
        public List<Vehicle> Vehicles { get; set; } = new();

        // ---- Dashboard Stats ----
        public int TotalDriven { get; set; }
        public int OverallHealth { get; set; }
        public int AttentionItems { get; set; }
        public int OverdueItems { get; set; }

        // ---- Component Percentages ----
        public int EngineOilPercent { get; set; }
        public int BrakePadsPercent { get; set; }
        public int TiresPercent { get; set; }
        public int GearboxPercent { get; set; }
        public int BatteryPercent { get; set; }
        public int CoolantPercent { get; set; }
        // Keep dummy for old charts if needed
        public int TimingBeltPercent { get; set; } = 80;
        public int ECUPercent { get; set; } = 90;

        public List<UpcomingService> UpcomingServices { get; set; } = new();
        public List<RecentDiagnostic> RecentDiagnostics { get; set; } = new();

        // ---- Oil Details ----
        public string EngineOilStatus { get; set; } = "No Data";
        public string LastOilChangeDate { get; set; } = "N/A";
        public string LastOilBrand { get; set; } = "N/A";
        public string LastOilApi { get; set; } = "N/A";
        public string LastOilViscosity { get; set; } = "N/A";
        public string LastOilColor { get; set; } = "N/A";
        public string LastOilStickiness { get; set; } = "N/A";
        public string LastOilMileage { get; set; } = "N/A";
        public string LastOilMaxInterval { get; set; } = "N/A";
        public OilHealthResult? OilHealth { get; set; }

        // ---- Brake Details ----
        public string BrakePadsUsed { get; set; } = "N/A";
        public string BrakePadsRemaining { get; set; } = "N/A";
        public string BrakePadsStatus { get; set; } = "N/A";
        public string BrakeBrand { get; set; } = "N/A";
        public string BrakeType { get; set; } = "N/A";
        public double? BrakeInitialThickness { get; set; }
        public double? BrakeCurrentThickness { get; set; }
        public string BrakeWearPattern { get; set; } = "N/A";

        // ---- Tire Details ----
        public string TiresUsed { get; set; } = "N/A";
        public string TiresRemaining { get; set; } = "N/A";
        public string TiresStatus { get; set; } = "N/A";
        public string TireBrand { get; set; } = "N/A";
        public string TireSeason { get; set; } = "N/A";
        public string TireDimensions { get; set; } = "N/A";
        public double? TireInitialDepth { get; set; }
        public double? TireAvgDepth { get; set; }
        public string TireWearPattern { get; set; } = "N/A";

        // ---- Gearbox Details ----
        public string GearboxUsed { get; set; } = "N/A";
        public string GearboxRemaining { get; set; } = "N/A";
        public string GearboxStatus { get; set; } = "N/A";
        public string GearboxOilBrand { get; set; } = "N/A";
        public string GearboxOilType { get; set; } = "N/A";
        public string GearboxOilViscosity { get; set; } = "N/A";
        public double? GearboxOilCapacity { get; set; }
        public string GearboxOilLevel { get; set; } = "N/A";
        public string GearboxOilColor { get; set; } = "N/A";
        public string GearboxOilSmell { get; set; } = "N/A";
        public string GearboxOilCondition { get; set; } = "N/A";
        public string ClutchBrand { get; set; } = "N/A";
        public string ClutchType { get; set; } = "N/A";
        public double? ClutchBitePoint { get; set; }
        public string ClutchPedalFeel { get; set; } = "N/A";
        public bool? ClutchIsSlipping { get; set; }
        public string ClutchNoise { get; set; } = "N/A";

        // ---- Battery Details ----
        public string BatteryStatus { get; set; } = "No Data";
        public string BatteryBrand { get; set; } = "N/A";
        public string BatteryType { get; set; } = "N/A";
        public int? BatteryCapacity { get; set; }
        public int? BatteryRatedCCA { get; set; }
        public double? BatteryVoltage { get; set; }
        public int? BatteryMeasuredCCA { get; set; }
        public bool BatteryHasCorrosion { get; set; }

        // ---- Coolant Details ----
        public string CoolantStatus { get; set; } = "No Data";
        public string CoolantBrand { get; set; } = "N/A";
        public string CoolantColor { get; set; } = "N/A";
        public string CoolantType { get; set; } = "N/A";
        public string CoolantLevel { get; set; } = "N/A";
        public string CoolantColorCondition { get; set; } = "N/A";
        public string CoolantPhCondition { get; set; } = "N/A";

        // ---- Dummy for Timing Belt & ECU (kept for compatibility) ----
        public string TimingBeltUsed { get; set; } = "N/A";
        public string TimingBeltRemaining { get; set; } = "N/A";
        public string TimingBeltStatus { get; set; } = "N/A";
        public int ECUFaultCount { get; set; } = 0;
        public string ECUStatus { get; set; } = "N/A";
        public string ECULastScan { get; set; } = "N/A";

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

            if (vehicleId.HasValue && vehicleId.Value > 0)
                DefaultVehicle = Vehicles.FirstOrDefault(v => v.Id == vehicleId.Value);
            if (DefaultVehicle == null)
                DefaultVehicle = Vehicles.FirstOrDefault(v => v.IsDefault) ?? Vehicles.FirstOrDefault();

            if (DefaultVehicle == null)
            {
                ViewData["UserFullName"] = CurrentUser.FullName;
                ViewData["UserFirstName"] = CurrentUser.FirstName;
                ViewData["IsLoggedIn"] = true;
                ViewData["UnreadCount"] = await _db.Notifications.CountAsync(n => !n.IsRead);
                return Page();
            }

            // ---- Load all component data ----
            await LoadOilData();
            await LoadBrakeData();
            await LoadTireData();
            await LoadGearboxData();
            await LoadBatteryData();
            await LoadCoolantData();

            // ---- Overall Health (average) ----
            var percentages = new List<int>
            {
                EngineOilPercent,
                BrakePadsPercent,
                TiresPercent,
                GearboxPercent,
                BatteryPercent,
                CoolantPercent
            };
            var valid = percentages.Where(p => p > 0).ToList();
            OverallHealth = valid.Any() ? (int)Math.Round(valid.Average()) : 0;

            // ---- Generate Notifications ----
            await GenerateAndSaveNotifications();

            // ---- Load Unread Notifications ----
            var unread = await _db.Notifications
                .Where(n => !n.IsRead)
                .OrderByDescending(n => n.CreatedDate)
                .Take(5)
                .ToListAsync();
            ViewData["UnreadNotifications"] = unread;
            ViewData["UnreadCount"] = await _db.Notifications.CountAsync(n => !n.IsRead);

            // ---- ViewData for layout ----
            ViewData["UserFullName"] = CurrentUser.FullName;
            ViewData["UserFirstName"] = CurrentUser.FirstName;
            ViewData["IsLoggedIn"] = true;

            return Page();
        }

        private async Task LoadOilData()
        {
            if (DefaultVehicle is null) return;

            var replacements = await _db.OilReplacements
                .Where(r => r.VehicleId == DefaultVehicle.Id && !r.IsDeleted)
                .OrderBy(r => r.ReplacementDate)
                .ToListAsync();
            var latestReplacement = replacements.LastOrDefault();
            var latestInspection = await _db.OilInspections
                .Where(i => i.VehicleId == DefaultVehicle.Id && !i.IsDeleted)
                .OrderByDescending(i => i.InspectionDate)
                .FirstOrDefaultAsync();

            OilHealth = _oilService.CalculateOilHealth(latestReplacement, latestInspection);
            if (latestReplacement != null)
            {
                LastOilChangeDate = latestReplacement.ReplacementDate.ToString("dd MMM yyyy HH:mm");
                LastOilBrand = latestReplacement.OilName;
                LastOilApi = latestReplacement.ApiGrade;
                LastOilViscosity = latestReplacement.Viscosity;
                LastOilMileage = $"{latestReplacement.OdometerReading} {latestReplacement.Unit}";
                LastOilMaxInterval = $"{_oilService.GetMaxMileageByApi(latestReplacement.ApiGrade)} KM";
                EngineOilStatus = OilHealth.OverallHealth;
                if (latestInspection != null)
                {
                    LastOilColor = latestInspection.OilColorHex;
                    LastOilStickiness = latestInspection.Stickiness;
                }
                EngineOilPercent = OilHealth.HealthPercentage;
                UpcomingServices.Add(new UpcomingService { Name = "Engine Oil", DueText = OilHealth.RemainingKm > 0 ? $"Due in {Math.Round(OilHealth.RemainingKm, 0)} km" : "OVERDUE!" });
                if (OilHealth.OverallHealth == "Critical" || OilHealth.OverallHealth == "Overdue") OverdueItems++;
                else if (OilHealth.RemainingKm < 1500) AttentionItems++;
            }
            else
            {
                EngineOilPercent = 0;
                EngineOilStatus = "No Data";
                UpcomingServices.Add(new UpcomingService { Name = "Engine Oil", DueText = "No data" });
            }
        }

        private async Task LoadBrakeData()
        {
            if (DefaultVehicle is null) return;

            var replacement = await _db.BrakeReplacements
                .Where(r => r.VehicleId == DefaultVehicle.Id && !r.IsDeleted)
                .OrderByDescending(r => r.ReplacementDate)
                .FirstOrDefaultAsync();
            var inspection = await _db.BrakeInspections
                .Where(i => i.VehicleId == DefaultVehicle.Id && !i.IsDeleted)
                .OrderByDescending(i => i.InspectionDate)
                .FirstOrDefaultAsync();
            var health = _brakeService.CalculateBrakeHealth(replacement, inspection);
            BrakePadsPercent = health.HealthPercentage;
            if (replacement != null)
            {
                BrakeBrand = replacement.Brand;
                BrakeType = replacement.Type;
                BrakeInitialThickness = replacement.InitialThickness;
                BrakePadsUsed = $"{replacement.OdometerReading} {replacement.Unit}";
                BrakePadsRemaining = health.RemainingKm > 0 ? $"{Math.Round(health.RemainingKm, 0)} km" : "OVERDUE!";
                BrakePadsStatus = health.OverallHealth;
                if (inspection != null)
                {
                    BrakeCurrentThickness = inspection.CurrentThickness;
                    BrakeWearPattern = inspection.WearPattern;
                }
                UpcomingServices.Add(new UpcomingService { Name = "Brake Pads", DueText = health.RemainingKm > 0 ? $"Due in {Math.Round(health.RemainingKm, 0)} km" : "OVERDUE!" });
                if (health.OverallHealth == "Critical" || health.OverallHealth == "Overdue") OverdueItems++;
                else if (health.RemainingKm < 5000) AttentionItems++;
            }
            else
            {
                UpcomingServices.Add(new UpcomingService { Name = "Brake Pads", DueText = "No data" });
            }
        }

        private async Task LoadTireData()
        {
            if (DefaultVehicle is null) return;

            var replacement = await _db.TireReplacements
                .Where(r => r.VehicleId == DefaultVehicle.Id && !r.IsDeleted)
                .OrderByDescending(r => r.ReplacementDate)
                .FirstOrDefaultAsync();
            var inspection = await _db.TireInspections
                .Where(i => i.VehicleId == DefaultVehicle.Id && !i.IsDeleted)
                .OrderByDescending(i => i.InspectionDate)
                .FirstOrDefaultAsync();
            var health = _tireService.CalculateTireHealth(replacement, inspection);
            TiresPercent = health.HealthPercentage;
            if (replacement != null)
            {
                TireBrand = replacement.Brand;
                TireSeason = replacement.Season;
                TireDimensions = replacement.Dimensions;
                TireInitialDepth = replacement.InitialTreadDepth;
                TiresUsed = $"{replacement.OdometerReading} {replacement.Unit}";
                TiresRemaining = health.RemainingKm > 0 ? $"{Math.Round(health.RemainingKm, 0)} km" : "OVERDUE!";
                TiresStatus = health.OverallHealth;
                if (inspection != null)
                {
                    double avgDepth = (inspection.FrontLeftDepth + inspection.FrontRightDepth +
                                      inspection.RearLeftDepth + inspection.RearRightDepth) / 4.0;
                    TireAvgDepth = Math.Round(avgDepth, 1);
                    TireWearPattern = inspection.WearPattern;
                }
                UpcomingServices.Add(new UpcomingService { Name = "Tires", DueText = health.RemainingKm > 0 ? $"Due in {Math.Round(health.RemainingKm, 0)} km" : "OVERDUE!" });
                if (health.OverallHealth == "Critical" || health.OverallHealth == "Overdue") OverdueItems++;
                else if (health.RemainingKm < 5000) AttentionItems++;
            }
            else
            {
                UpcomingServices.Add(new UpcomingService { Name = "Tires", DueText = "No data" });
            }
        }

        private async Task LoadGearboxData()
        {
            if (DefaultVehicle is null) return;

            // Gearbox Oil
            var oilReplacement = await _db.GearboxOilReplacements
                .Where(r => r.VehicleId == DefaultVehicle.Id && !r.IsDeleted)
                .OrderByDescending(r => r.ReplacementDate)
                .FirstOrDefaultAsync();
            var oilInspection = await _db.GearboxOilInspections
                .Where(i => i.VehicleId == DefaultVehicle.Id && !i.IsDeleted)
                .OrderByDescending(i => i.InspectionDate)
                .FirstOrDefaultAsync();
            var oilHealth = _gearboxService.CalculateGearboxOilHealth(oilReplacement, oilInspection);

            // Clutch
            var clutchReplacement = await _db.ClutchReplacements
                .Where(r => r.VehicleId == DefaultVehicle.Id && !r.IsDeleted)
                .OrderByDescending(r => r.ReplacementDate)
                .FirstOrDefaultAsync();
            var clutchInspection = await _db.ClutchInspections
                .Where(i => i.VehicleId == DefaultVehicle.Id && !i.IsDeleted)
                .OrderByDescending(i => i.InspectionDate)
                .FirstOrDefaultAsync();
            var clutchHealth = _gearboxService.CalculateClutchHealth(clutchReplacement, clutchInspection);

            GearboxPercent = _gearboxService.GetCombinedGearboxHealth(oilHealth, clutchHealth);

            if (oilReplacement != null)
            {
                GearboxOilBrand = oilReplacement.Brand;
                GearboxOilType = oilReplacement.OilType;
                GearboxOilViscosity = oilReplacement.Viscosity;
                GearboxOilCapacity = oilReplacement.CapacityLiters;
                GearboxUsed = $"{oilReplacement.OdometerReading} {oilReplacement.Unit}";
                GearboxRemaining = oilHealth.RemainingKm > 0 ? $"{Math.Round(oilHealth.RemainingKm, 0)} km" : "OVERDUE!";
                GearboxStatus = oilHealth.OverallHealth;
                if (oilInspection != null)
                {
                    GearboxOilLevel = oilInspection.OilLevel;
                    GearboxOilColor = oilInspection.OilColorHex;
                    GearboxOilSmell = oilInspection.OilSmell;
                    GearboxOilCondition = oilInspection.OilCondition;
                }
                UpcomingServices.Add(new UpcomingService { Name = "Gearbox Oil", DueText = oilHealth.RemainingKm > 0 ? $"Due in {Math.Round(oilHealth.RemainingKm, 0)} km" : "OVERDUE!" });
                if (oilHealth.OverallHealth == "Critical" || oilHealth.OverallHealth == "Overdue") OverdueItems++;
                else if (oilHealth.RemainingKm < 5000) AttentionItems++;
            }
            else
            {
                UpcomingServices.Add(new UpcomingService { Name = "Gearbox Oil", DueText = "No data" });
            }

            if (clutchReplacement != null)
            {
                ClutchBrand = clutchReplacement.Brand;
                ClutchType = clutchReplacement.ClutchType;
                ClutchBitePoint = clutchReplacement.BitePoint;
                if (clutchInspection != null)
                {
                    ClutchPedalFeel = clutchInspection.PedalFeel;
                    ClutchIsSlipping = clutchInspection.IsSlipping;
                    ClutchNoise = clutchInspection.Noise;
                    ClutchBitePoint = clutchInspection.BitePoint;
                }
                UpcomingServices.Add(new UpcomingService { Name = "Clutch", DueText = clutchHealth.RemainingKm > 0 ? $"Due in {Math.Round(clutchHealth.RemainingKm, 0)} km" : "OVERDUE!" });
                if (clutchHealth.OverallHealth == "Critical" || clutchHealth.OverallHealth == "Overdue") OverdueItems++;
                else if (clutchHealth.RemainingKm < 5000) AttentionItems++;
            }
            else
            {
                UpcomingServices.Add(new UpcomingService { Name = "Clutch", DueText = "No data" });
            }
        }

        private async Task LoadBatteryData()
        {
            if (DefaultVehicle is null) return;

            var replacement = await _db.BatteryReplacements
                .Where(r => r.VehicleId == DefaultVehicle.Id && !r.IsDeleted)
                .OrderByDescending(r => r.ReplacementDate)
                .FirstOrDefaultAsync();
            var check = await _db.BatteryChecks
                .Where(c => c.VehicleId == DefaultVehicle.Id && !c.IsDeleted)
                .OrderByDescending(c => c.CheckDate)
                .FirstOrDefaultAsync();
            var health = _batteryService.CalculateBatteryHealth(replacement, check);
            BatteryPercent = health.HealthPercentage;
            BatteryStatus = health.OverallHealth;
            if (replacement != null)
            {
                BatteryBrand = replacement.Brand;
                BatteryType = replacement.Type;
                BatteryCapacity = replacement.CapacityAh;
                BatteryRatedCCA = replacement.RatedCCA;
                if (check != null)
                {
                    BatteryVoltage = check.Voltage;
                    BatteryMeasuredCCA = check.MeasuredCCA;
                    BatteryHasCorrosion = check.HasCorrosion;
                }
                UpcomingServices.Add(new UpcomingService { Name = "Battery", DueText = health.HealthPercentage > 70 ? "Good" : "Check soon" });
                if (health.OverallHealth == "Critical") OverdueItems++;
                else if (health.OverallHealth == "Inspect") AttentionItems++;
            }
            else
            {
                UpcomingServices.Add(new UpcomingService { Name = "Battery", DueText = "No data" });
            }
        }

        private async Task LoadCoolantData()
        {
            if (DefaultVehicle is null) return;

            var replacement = await _db.CoolantReplacements
                .Where(r => r.VehicleId == DefaultVehicle.Id && !r.IsDeleted)
                .OrderByDescending(r => r.ReplacementDate)
                .FirstOrDefaultAsync();
            var inspection = await _db.CoolantInspections
                .Where(i => i.VehicleId == DefaultVehicle.Id && !i.IsDeleted)
                .OrderByDescending(i => i.InspectionDate)
                .FirstOrDefaultAsync();
            var health = _coolantService.CalculateCoolantHealth(replacement, inspection);
            CoolantPercent = health.HealthPercentage;
            CoolantStatus = health.OverallHealth;
            if (replacement != null)
            {
                CoolantBrand = replacement.Brand;
                CoolantColor = replacement.Color;
                CoolantType = replacement.Type;
                if (inspection != null)
                {
                    CoolantLevel = inspection.Level;
                    CoolantColorCondition = inspection.ColorCondition;
                    CoolantPhCondition = inspection.PhCondition;
                }
                UpcomingServices.Add(new UpcomingService { Name = "Coolant", DueText = health.HealthPercentage > 70 ? "Good" : "Check soon" });
                if (health.OverallHealth == "Critical") OverdueItems++;
                else if (health.OverallHealth == "Inspect") AttentionItems++;
            }
            else
            {
                UpcomingServices.Add(new UpcomingService { Name = "Coolant", DueText = "No data" });
            }
        }

        private async Task GenerateAndSaveNotifications()
        {
            if (DefaultVehicle is null) return;

            var existing = await _db.Notifications.ToListAsync();
            int vid = DefaultVehicle.Id;
            string vname = DefaultVehicle.FullName;

            // ---- Oil ----
            var oilReplacement = await _db.OilReplacements
                .Where(r => r.VehicleId == vid && !r.IsDeleted)
                .OrderByDescending(r => r.ReplacementDate)
                .FirstOrDefaultAsync();
            var oilInspection = await _db.OilInspections
                .Where(i => i.VehicleId == vid && !i.IsDeleted)
                .OrderByDescending(i => i.InspectionDate)
                .FirstOrDefaultAsync();
            var oilHealth = _oilService.CalculateOilHealth(oilReplacement, oilInspection);
            var oilNotifs = _oilService.GenerateOilNotifications(oilReplacement, oilInspection, oilHealth, vid, vname, existing);
            foreach (var n in oilNotifs) _db.Notifications.Add(n);

            // ---- Brakes ----
            var brakeReplacement = await _db.BrakeReplacements
                .Where(r => r.VehicleId == vid && !r.IsDeleted)
                .OrderByDescending(r => r.ReplacementDate)
                .FirstOrDefaultAsync();
            var brakeInspection = await _db.BrakeInspections
                .Where(i => i.VehicleId == vid && !i.IsDeleted)
                .OrderByDescending(i => i.InspectionDate)
                .FirstOrDefaultAsync();
            var brakeHealth = _brakeService.CalculateBrakeHealth(brakeReplacement, brakeInspection);
            var brakeNotifs = _brakeService.GenerateBrakeNotifications(brakeReplacement, brakeInspection, brakeHealth, vid, vname, existing);
            foreach (var n in brakeNotifs) _db.Notifications.Add(n);

            // ---- Tires ----
            var tireReplacement = await _db.TireReplacements
                .Where(r => r.VehicleId == vid && !r.IsDeleted)
                .OrderByDescending(r => r.ReplacementDate)
                .FirstOrDefaultAsync();
            var tireInspection = await _db.TireInspections
                .Where(i => i.VehicleId == vid && !i.IsDeleted)
                .OrderByDescending(i => i.InspectionDate)
                .FirstOrDefaultAsync();
            var tireHealth = _tireService.CalculateTireHealth(tireReplacement, tireInspection);
            var tireNotifs = _tireService.GenerateTireNotifications(tireReplacement, tireInspection, tireHealth, vid, vname, existing);
            foreach (var n in tireNotifs) _db.Notifications.Add(n);

            // ---- Gearbox Oil ----
            var gbOilReplacement = await _db.GearboxOilReplacements
                .Where(r => r.VehicleId == vid && !r.IsDeleted)
                .OrderByDescending(r => r.ReplacementDate)
                .FirstOrDefaultAsync();
            var gbOilInspection = await _db.GearboxOilInspections
                .Where(i => i.VehicleId == vid && !i.IsDeleted)
                .OrderByDescending(i => i.InspectionDate)
                .FirstOrDefaultAsync();
            var gbOilHealth = _gearboxService.CalculateGearboxOilHealth(gbOilReplacement, gbOilInspection);
            var gbOilNotifs = _gearboxService.GenerateGearboxOilNotifications(gbOilReplacement, gbOilInspection, gbOilHealth, vid, vname, existing);
            foreach (var n in gbOilNotifs) _db.Notifications.Add(n);

            // ---- Clutch ----
            var clutchReplacement = await _db.ClutchReplacements
                .Where(r => r.VehicleId == vid && !r.IsDeleted)
                .OrderByDescending(r => r.ReplacementDate)
                .FirstOrDefaultAsync();
            var clutchInspection = await _db.ClutchInspections
                .Where(i => i.VehicleId == vid && !i.IsDeleted)
                .OrderByDescending(i => i.InspectionDate)
                .FirstOrDefaultAsync();
            var clutchHealth = _gearboxService.CalculateClutchHealth(clutchReplacement, clutchInspection);
            var clutchNotifs = _gearboxService.GenerateClutchNotifications(clutchReplacement, clutchInspection, clutchHealth, vid, vname, existing);
            foreach (var n in clutchNotifs) _db.Notifications.Add(n);

            // ---- Battery ----
            var batteryReplacement = await _db.BatteryReplacements
                .Where(r => r.VehicleId == vid && !r.IsDeleted)
                .OrderByDescending(r => r.ReplacementDate)
                .FirstOrDefaultAsync();
            var batteryCheck = await _db.BatteryChecks
                .Where(c => c.VehicleId == vid && !c.IsDeleted)
                .OrderByDescending(c => c.CheckDate)
                .FirstOrDefaultAsync();
            var batteryHealth = _batteryService.CalculateBatteryHealth(batteryReplacement, batteryCheck);
            var batteryNotifs = _batteryService.GenerateBatteryNotifications(batteryReplacement, batteryCheck, batteryHealth, vid, vname, existing);
            foreach (var n in batteryNotifs) _db.Notifications.Add(n);

            // ---- Coolant ----
            var coolantReplacement = await _db.CoolantReplacements
                .Where(r => r.VehicleId == vid && !r.IsDeleted)
                .OrderByDescending(r => r.ReplacementDate)
                .FirstOrDefaultAsync();
            var coolantInspection = await _db.CoolantInspections
                .Where(i => i.VehicleId == vid && !i.IsDeleted)
                .OrderByDescending(i => i.InspectionDate)
                .FirstOrDefaultAsync();
            var coolantHealth = _coolantService.CalculateCoolantHealth(coolantReplacement, coolantInspection);
            var coolantNotifs = _coolantService.GenerateCoolantNotifications(coolantReplacement, coolantInspection, coolantHealth, vid, vname, existing);
            foreach (var n in coolantNotifs) _db.Notifications.Add(n);

            await _db.SaveChangesAsync();
        }

        public async Task<IActionResult> OnPostMarkReadAsync(int notifId)
        {
            var notif = await _db.Notifications.FindAsync(notifId);
            if (notif != null)
            {
                notif.IsRead = true;
                await _db.SaveChangesAsync();
            }
            return RedirectToPage("/Index");
        }
    }

    public class UpcomingService
    {
        public string Name { get; set; } = string.Empty;
        public string DueText { get; set; } = string.Empty;
    }

    public class RecentDiagnostic
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool IsWarning { get; set; }
    }
}