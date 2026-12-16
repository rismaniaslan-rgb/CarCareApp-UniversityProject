using CarCareApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CarCareApp.Services
{
    public class GearboxService
    {
        // ---- Gearbox Oil ----
        public int GetMaxMileageByOilType(string oilType)
        {
            return oilType switch
            {
                "Manual" => 60000,
                "Automatic" => 50000,
                "CVT" => 40000,
                "DCT" => 45000,
                _ => 50000
            };
        }

        public GearboxOilHealthResult CalculateGearboxOilHealth(
            GearboxOilReplacement? latestReplacement,
            GearboxOilInspection? latestInspection)
        {
            var result = new GearboxOilHealthResult();
            if (latestReplacement == null)
            {
                result.HealthPercentage = 0;
                result.OverallHealth = "No Data";
                result.RemainingKm = 0;
                result.MaxKm = 0;
                return result;
            }

            result.MaxKm = GetMaxMileageByOilType(latestReplacement.OilType);

            if (latestInspection == null)
            {
                double daysSince = (DateTime.UtcNow - latestReplacement.ReplacementDate).TotalDays;
                double estimatedKm = daysSince * 40;
                double remaining = result.MaxKm - estimatedKm;
                if (remaining < 0) remaining = 0;
                result.RemainingKm = remaining;
                result.HealthPercentage = (int)(remaining / result.MaxKm * 100);
                if (result.HealthPercentage < 0) result.HealthPercentage = 0;
                if (result.HealthPercentage > 100) result.HealthPercentage = 100;
                result.OverallHealth = result.HealthPercentage > 70 ? "Good" : (result.HealthPercentage > 40 ? "Inspect" : "Critical");
                return result;
            }

            double kmDriven = latestInspection.OdometerReading - latestReplacement.OdometerReading;
            if (kmDriven < 0) kmDriven = 0;

            double usedPercent = (kmDriven / result.MaxKm) * 100;
            result.HealthPercentage = 100 - (int)usedPercent;
            if (result.HealthPercentage < 0) result.HealthPercentage = 0;
            if (result.HealthPercentage > 100) result.HealthPercentage = 100;

            result.RemainingKm = result.MaxKm - kmDriven;
            if (result.RemainingKm < 0) result.RemainingKm = 0;

            string physicalHealth = "Good";
            if (latestInspection.OilCondition == "Contaminated" || latestInspection.OilCondition == "Milky")
                physicalHealth = "Critical";
            else if (latestInspection.OilSmell == "Burnt" || latestInspection.OilLevel == "Low")
                physicalHealth = "Inspect";

            if (physicalHealth == "Critical")
            {
                result.OverallHealth = "Critical";
                result.HealthPercentage = 10;
            }
            else if (physicalHealth == "Inspect")
            {
                result.OverallHealth = "Inspect";
            }
            else if (result.RemainingKm <= 0)
            {
                result.OverallHealth = "Overdue";
                result.HealthPercentage = 0;
            }
            else if (result.RemainingKm < 5000)
            {
                result.OverallHealth = "Replace Soon";
            }
            else
            {
                result.OverallHealth = "Good";
            }

            return result;
        }

        // ---- Clutch ----
        public int GetMaxMileageByClutchType(string clutchType)
        {
            return clutchType switch
            {
                "Organic" => 80000,
                "Ceramic" => 100000,
                "Kevlar" => 120000,
                _ => 80000
            };
        }

        public ClutchHealthResult CalculateClutchHealth(
            ClutchReplacement? latestReplacement,
            ClutchInspection? latestInspection)
        {
            var result = new ClutchHealthResult();
            if (latestReplacement == null)
            {
                result.HealthPercentage = 0;
                result.OverallHealth = "No Data";
                result.RemainingKm = 0;
                result.MaxKm = 0;
                return result;
            }

            result.MaxKm = GetMaxMileageByClutchType(latestReplacement.ClutchType);

            if (latestInspection == null)
            {
                double daysSince = (DateTime.UtcNow - latestReplacement.ReplacementDate).TotalDays;
                double estimatedKm = daysSince * 40;
                double remaining = result.MaxKm - estimatedKm;
                if (remaining < 0) remaining = 0;
                result.RemainingKm = remaining;
                result.HealthPercentage = (int)(remaining / result.MaxKm * 100);
                if (result.HealthPercentage < 0) result.HealthPercentage = 0;
                if (result.HealthPercentage > 100) result.HealthPercentage = 100;
                result.OverallHealth = result.HealthPercentage > 70 ? "Good" : (result.HealthPercentage > 40 ? "Inspect" : "Critical");
                return result;
            }

            double kmDriven = latestInspection.OdometerReading - latestReplacement.OdometerReading;
            if (kmDriven < 0) kmDriven = 0;

            double usedPercent = (kmDriven / result.MaxKm) * 100;
            result.HealthPercentage = 100 - (int)usedPercent;
            if (result.HealthPercentage < 0) result.HealthPercentage = 0;
            if (result.HealthPercentage > 100) result.HealthPercentage = 100;

            result.RemainingKm = result.MaxKm - kmDriven;
            if (result.RemainingKm < 0) result.RemainingKm = 0;

            string physicalHealth = "Good";
            if (latestInspection.IsSlipping) physicalHealth = "Critical";
            else if (latestInspection.PedalFeel == "Spongy" || latestInspection.PedalFeel == "Hard" || latestInspection.PedalFeel == "Noisy")
                physicalHealth = "Inspect";

            if (physicalHealth == "Critical")
            {
                result.OverallHealth = "Critical";
                result.HealthPercentage = 10;
            }
            else if (physicalHealth == "Inspect")
            {
                result.OverallHealth = "Inspect";
            }
            else if (result.RemainingKm <= 0)
            {
                result.OverallHealth = "Overdue";
                result.HealthPercentage = 0;
            }
            else if (result.RemainingKm < 5000)
            {
                result.OverallHealth = "Replace Soon";
            }
            else
            {
                result.OverallHealth = "Good";
            }

            return result;
        }

        public int GetCombinedGearboxHealth(GearboxOilHealthResult oilHealth, ClutchHealthResult clutchHealth)
        {
            int oil = oilHealth?.HealthPercentage ?? 0;
            int clutch = clutchHealth?.HealthPercentage ?? 0;
            if (oil == 0 && clutch == 0) return 0;
            if (oil == 0) return clutch;
            if (clutch == 0) return oil;
            return Math.Min(oil, clutch);
        }

        // ---- NOTIFICATIONS ----

        // Gearbox Oil Notifications
        public List<Notification> GenerateGearboxOilNotifications(
            GearboxOilReplacement? latestReplacement,
            GearboxOilInspection? latestInspection,
            GearboxOilHealthResult health,
            int vehicleId,
            string vehicleName,
            List<Notification> existing)
        {
            var list = new List<Notification>();
            if (latestReplacement == null) return list;

            //if ((DateTime.UtcNow - latestReplacement.ReplacementDate).TotalDays < 7) return list;

            double remainingKm = health.RemainingKm;
            string component = "Gearbox Oil";

            if (remainingKm <= 0)
            {
                if (!HasRecentNotification(existing, $"🔴 {component} OVERDUE!", vehicleId, 7))
                    list.Add(CreateNotif($"🔴 {component} OVERDUE!", $"Gearbox oil change is overdue! Replace immediately.", "Critical", "Replacement", vehicleId, vehicleName));
            }
            else if (remainingKm < 1000)
            {
                if (!HasRecentNotification(existing, $"🚨 {component} Critical", vehicleId, 3))
                    list.Add(CreateNotif($"🚨 {component} Critical", $"Only {Math.Round(remainingKm)} km left. Replace urgently!", "Critical", "Replacement", vehicleId, vehicleName));
            }
            else if (remainingKm < 2000)
            {
                if (!HasRecentNotification(existing, $"⚠️ {component} Due Soon", vehicleId, 7))
                    list.Add(CreateNotif($"⚠️ {component} Due Soon", $"Only {Math.Round(remainingKm)} km remaining. Schedule replacement.", "Warning", "Replacement", vehicleId, vehicleName));
            }
            else if (remainingKm < 5000)
            {
                if (!HasRecentNotification(existing, $"🔍 {component} Inspection Due", vehicleId, 14))
                    list.Add(CreateNotif($"🔍 {component} Inspection Due", $"Check gearbox oil level and condition soon.", "Info", "Inspection", vehicleId, vehicleName));
            }

            if (latestInspection == null || (DateTime.UtcNow - latestInspection.InspectionDate).TotalDays > 180)
            {
                if (!HasRecentNotification(existing, $"🔍 {component} Inspection Reminder", vehicleId, 30))
                    list.Add(CreateNotif($"🔍 {component} Inspection Reminder", "It's been over 6 months since your last gearbox oil inspection.", "Info", "Inspection", vehicleId, vehicleName));
            }

            return list;
        }

        // Clutch Notifications
        public List<Notification> GenerateClutchNotifications(
            ClutchReplacement? latestReplacement,
            ClutchInspection? latestInspection,
            ClutchHealthResult health,
            int vehicleId,
            string vehicleName,
            List<Notification> existing)
        {
            var list = new List<Notification>();
            if (latestReplacement == null) return list;

            if ((DateTime.UtcNow - latestReplacement.ReplacementDate).TotalDays < 7) return list;

            double remainingKm = health.RemainingKm;
            string component = "Clutch";

            if (remainingKm <= 0)
            {
                if (!HasRecentNotification(existing, $"🔴 {component} OVERDUE!", vehicleId, 7))
                    list.Add(CreateNotif($"🔴 {component} OVERDUE!", $"Clutch is past its service limit. Replace immediately!", "Critical", "Replacement", vehicleId, vehicleName));
            }
            else if (remainingKm < 1000)
            {
                if (!HasRecentNotification(existing, $"🚨 {component} Critical", vehicleId, 3))
                    list.Add(CreateNotif($"🚨 {component} Critical", $"Only {Math.Round(remainingKm)} km left. Replace urgently!", "Critical", "Replacement", vehicleId, vehicleName));
            }
            else if (remainingKm < 2000)
            {
                if (!HasRecentNotification(existing, $"⚠️ {component} Due Soon", vehicleId, 7))
                    list.Add(CreateNotif($"⚠️ {component} Due Soon", $"Only {Math.Round(remainingKm)} km remaining. Schedule replacement.", "Warning", "Replacement", vehicleId, vehicleName));
            }
            else if (remainingKm < 5000)
            {
                if (!HasRecentNotification(existing, $"🔍 {component} Inspection Due", vehicleId, 14))
                    list.Add(CreateNotif($"🔍 {component} Inspection Due", $"Check clutch bite point and pedal feel soon.", "Info", "Inspection", vehicleId, vehicleName));
            }

            if (latestInspection == null || (DateTime.UtcNow - latestInspection.InspectionDate).TotalDays > 180)
            {
                if (!HasRecentNotification(existing, $"🔍 {component} Inspection Reminder", vehicleId, 30))
                    list.Add(CreateNotif($"🔍 {component} Inspection Reminder", "It's been over 6 months since your last clutch inspection.", "Info", "Inspection", vehicleId, vehicleName));
            }

            return list;
        }

        private Notification CreateNotif(string title, string message, string severity, string type, int vehicleId, string vehicleName)
        {
            return new Notification
            {
                VehicleId = vehicleId,
                VehicleName = vehicleName,
                Title = title,
                Message = message,
                Severity = severity,
                Type = type,
                CreatedDate = DateTime.UtcNow,
                IsRead = false
            };
        }

        private bool HasRecentNotification(List<Notification> existing, string title, int vehicleId, int daysThreshold)
        {
            return existing.Any(n => n.Title == title && n.VehicleId == vehicleId && (DateTime.UtcNow - n.CreatedDate).TotalDays < daysThreshold);
        }
    }

    public class GearboxOilHealthResult
    {
        public string OverallHealth { get; set; } = "Unknown";
        public int HealthPercentage { get; set; }
        public double RemainingKm { get; set; }
        public double MaxKm { get; set; }
    }

    public class ClutchHealthResult
    {
        public string OverallHealth { get; set; } = "Unknown";
        public int HealthPercentage { get; set; }
        public double RemainingKm { get; set; }
        public double MaxKm { get; set; }
    }
}