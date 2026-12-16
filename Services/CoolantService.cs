using CarCareApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CarCareApp.Services
{
    public class CoolantService
    {
        public int GetMaxMileageByType(string type)
        {
            return type switch
            {
                "IAT" => 50000,
                "OAT" => 80000,
                "HOAT" => 100000,
                _ => 60000
            };
        }

        public CoolantHealthResult CalculateCoolantHealth(
            CoolantReplacement? latestReplacement,
            CoolantInspection? latestInspection)
        {
            var result = new CoolantHealthResult();
            if (latestReplacement == null)
            {
                result.HealthPercentage = 0;
                result.OverallHealth = "No Data";
                return result;
            }

            int maxKm = GetMaxMileageByType(latestReplacement.Type);

            double kmDriven = latestInspection?.OdometerReading - latestReplacement.OdometerReading ?? 0;
            if (kmDriven < 0) kmDriven = 0;
            double mileageScore = Math.Min(100, (kmDriven / maxKm) * 100);

            double conditionPenalty = 0;
            if (latestInspection != null)
            {
                if (latestInspection.ColorCondition == "Milky") conditionPenalty = 60;
                else if (latestInspection.ColorCondition == "Oily") conditionPenalty = 40;
                else if (latestInspection.ColorCondition == "Rusty") conditionPenalty = 20;
                else conditionPenalty = 0;

                if (latestInspection.PhCondition == "Acidic") conditionPenalty += 20;
                else if (latestInspection.PhCondition == "Contaminated") conditionPenalty += 30;

                if (latestInspection.Level == "Low") conditionPenalty += 15;
            }

            double health = Math.Max(0, 100 - Math.Max(mileageScore, conditionPenalty));
            result.HealthPercentage = (int)health;

            if (conditionPenalty > 50) result.OverallHealth = "Critical";
            else if (conditionPenalty > 20) result.OverallHealth = "Inspect";
            else if (mileageScore > 80) result.OverallHealth = "Replace Soon";
            else if (health > 70) result.OverallHealth = "Good";
            else result.OverallHealth = "Inspect";

            return result;
        }

        // ---- NOTIFICATIONS ----
        public List<Notification> GenerateCoolantNotifications(
            CoolantReplacement? latestReplacement,
            CoolantInspection? latestInspection,
            CoolantHealthResult health,
            int vehicleId,
            string vehicleName,
            List<Notification> existing)
        {
            var list = new List<Notification>();
            if (latestReplacement == null) return list;

            //if ((DateTime.UtcNow - latestReplacement.ReplacementDate).TotalDays < 7) return list;

            double remainingKm = health.HealthPercentage > 0 ? (health.HealthPercentage / 100) * GetMaxMileageByType(latestReplacement.Type) : 0;
            string component = "Coolant";

            if (remainingKm <= 0 || health.OverallHealth == "Critical")
            {
                if (!HasRecentNotification(existing, $"🔴 {component} OVERDUE!", vehicleId, 7))
                    list.Add(CreateNotif($"🔴 {component} OVERDUE!", $"Coolant is severely degraded. Replace immediately!", "Critical", "Replacement", vehicleId, vehicleName));
            }
            else if (remainingKm < 5000)
            {
                if (!HasRecentNotification(existing, $"⚠️ {component} Due Soon", vehicleId, 7))
                    list.Add(CreateNotif($"⚠️ {component} Due Soon", $"Only {Math.Round(remainingKm)} km left. Schedule replacement.", "Warning", "Replacement", vehicleId, vehicleName));
            }
            else if (remainingKm < 10000)
            {
                if (!HasRecentNotification(existing, $"🔍 {component} Inspection Due", vehicleId, 14))
                    list.Add(CreateNotif($"🔍 {component} Inspection Due", $"Check coolant level, color, and pH condition.", "Info", "Inspection", vehicleId, vehicleName));
            }

            if (latestInspection == null || (DateTime.UtcNow - latestInspection.InspectionDate).TotalDays > 180)
            {
                if (!HasRecentNotification(existing, $"🔍 {component} Inspection Reminder", vehicleId, 30))
                    list.Add(CreateNotif($"🔍 {component} Inspection Reminder", "It's been over 6 months since your last coolant inspection.", "Info", "Inspection", vehicleId, vehicleName));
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

    public class CoolantHealthResult
    {
        public string OverallHealth { get; set; } = "Unknown";
        public int HealthPercentage { get; set; }
    }
}