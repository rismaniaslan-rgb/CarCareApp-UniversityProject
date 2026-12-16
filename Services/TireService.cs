using CarCareApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CarCareApp.Services
{
    public class TireService
    {
        private const double WEAR_LIMIT = 1.6;

        public int GetMaxMileageBySeason(string season)
        {
            return season switch
            {
                "Summer" => 60000,
                "All-Season" => 70000,
                "Winter" => 40000,
                _ => 50000
            };
        }

        public TireHealthResult CalculateTireHealth(
            TireReplacement? latestReplacement,
            TireInspection? latestInspection)
        {
            var result = new TireHealthResult();
            if (latestReplacement == null)
            {
                result.HealthPercentage = 0;
                result.OverallHealth = "No Data";
                result.RemainingKm = 0;
                result.MaxKm = 0;
                return result;
            }

            result.MaxKm = GetMaxMileageBySeason(latestReplacement.Season);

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
            double avgDepth = (latestInspection.FrontLeftDepth + latestInspection.FrontRightDepth +
                               latestInspection.RearLeftDepth + latestInspection.RearRightDepth) / 4.0;
            if (avgDepth <= WEAR_LIMIT + 0.5) physicalHealth = "Critical";
            else if (latestInspection.WearPattern == "Cupping" || latestInspection.WearPattern == "Feathering")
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

        // ---- NOTIFICATIONS ----
        public List<Notification> GenerateTireNotifications(
            TireReplacement? latestReplacement,
            TireInspection? latestInspection,
            TireHealthResult health,
            int vehicleId,
            string vehicleName,
            List<Notification> existing)
        {
            var list = new List<Notification>();
            if (latestReplacement == null) return list;

            //if ((DateTime.UtcNow - latestReplacement.ReplacementDate).TotalDays < 7) return list;

            double remainingKm = health.RemainingKm;
            string component = "Tires";

            if (remainingKm <= 0)
            {
                if (!HasRecentNotification(existing, $"🔴 {component} OVERDUE!", vehicleId, 7))
                    list.Add(CreateNotif($"🔴 {component} OVERDUE!", $"Tires are past their service limit. Replace immediately!", "Critical", "Replacement", vehicleId, vehicleName));
            }
            else if (remainingKm < 500)
            {
                if (!HasRecentNotification(existing, $"🚨 {component} Critical", vehicleId, 3))
                    list.Add(CreateNotif($"🚨 {component} Critical", $"Only {Math.Round(remainingKm)} km left. Replace urgently!", "Critical", "Replacement", vehicleId, vehicleName));
            }
            else if (remainingKm < 1000)
            {
                if (!HasRecentNotification(existing, $"⚠️ {component} Due Soon", vehicleId, 7))
                    list.Add(CreateNotif($"⚠️ {component} Due Soon", $"Only {Math.Round(remainingKm)} km remaining. Schedule replacement.", "Warning", "Replacement", vehicleId, vehicleName));
            }
            else if (remainingKm < 2000)
            {
                if (!HasRecentNotification(existing, $"🔍 {component} Inspection Due", vehicleId, 14))
                    list.Add(CreateNotif($"🔍 {component} Inspection Due", $"Check tire tread depth and wear pattern soon.", "Info", "Inspection", vehicleId, vehicleName));
            }

            if (latestInspection == null || (DateTime.UtcNow - latestInspection.InspectionDate).TotalDays > 60)
            {
                if (!HasRecentNotification(existing, $"🔍 {component} Inspection Reminder", vehicleId, 30))
                    list.Add(CreateNotif($"🔍 {component} Inspection Reminder", "It's been over 2 months since your last tire inspection.", "Info", "Inspection", vehicleId, vehicleName));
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

    public class TireHealthResult
    {
        public string OverallHealth { get; set; } = "Unknown";
        public int HealthPercentage { get; set; }
        public double RemainingKm { get; set; }
        public double MaxKm { get; set; }
    }
}