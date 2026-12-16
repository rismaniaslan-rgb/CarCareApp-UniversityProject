using CarCareApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CarCareApp.Services
{
    public class BatteryService
    {
        public BatteryHealthResult CalculateBatteryHealth(
            BatteryReplacement? latestReplacement,
            BatteryCheck? latestCheck)
        {
            var result = new BatteryHealthResult();
            if (latestReplacement == null)
            {
                result.HealthPercentage = 0;
                result.OverallHealth = "No Data";
                return result;
            }

            double ageYears = (DateTime.UtcNow - latestReplacement.ReplacementDate).TotalDays / 365.25;
            double ageMax = 5.0;
            double ageScore = Math.Min(100, ageYears / ageMax * 100);

            double voltageScore = 0;
            string voltageStatus = "Unknown";
            if (latestCheck != null)
            {
                double v = latestCheck.Voltage;
                if (v >= 12.6) { voltageScore = 0; voltageStatus = "Good"; }
                else if (v >= 12.4) { voltageScore = 30; voltageStatus = "Inspect"; }
                else { voltageScore = 70; voltageStatus = "Critical"; }
            }

            double ccaScore = 0;
            if (latestCheck != null && latestCheck.MeasuredCCA.HasValue && latestReplacement.RatedCCA > 0)
            {
                double ratio = (double)latestCheck.MeasuredCCA.Value / latestReplacement.RatedCCA;
                if (ratio < 0.8) ccaScore = 60;
                else if (ratio < 0.9) ccaScore = 30;
                else ccaScore = 0;
            }

            double corrosionPenalty = (latestCheck != null && latestCheck.HasCorrosion) ? 15 : 0;

            double worst = Math.Max(ageScore, Math.Max(voltageScore, ccaScore));
            double health = Math.Min(100, worst + corrosionPenalty);
            health = Math.Max(0, 100 - health);

            result.HealthPercentage = (int)health;
            if (latestCheck != null && voltageStatus == "Critical") result.OverallHealth = "Critical";
            else if (latestCheck != null && voltageStatus == "Inspect") result.OverallHealth = "Inspect";
            else if (ageScore > 80) result.OverallHealth = "Replace Soon";
            else if (health > 70) result.OverallHealth = "Good";
            else if (health > 40) result.OverallHealth = "Inspect";
            else result.OverallHealth = "Critical";

            return result;
        }

        // ---- NOTIFICATIONS ----
        public List<Notification> GenerateBatteryNotifications(
            BatteryReplacement? latestReplacement,
            BatteryCheck? latestCheck,
            BatteryHealthResult health,
            int vehicleId,
            string vehicleName,
            List<Notification> existing)
        {
            var list = new List<Notification>();
            if (latestReplacement == null) return list;

            //if ((DateTime.UtcNow - latestReplacement.ReplacementDate).TotalDays < 7) return list;

            double ageYears = (DateTime.UtcNow - latestReplacement.ReplacementDate).TotalDays / 365.25;
            double voltage = latestCheck?.Voltage ?? 0;
            string component = "Battery";

            // Age based
            if (ageYears >= 5)
            {
                if (!HasRecentNotification(existing, $"🔴 {component} OVERDUE (Age)", vehicleId, 7))
                    list.Add(CreateNotif($"🔴 {component} OVERDUE!", $"Battery is over 5 years old. Replace immediately!", "Critical", "Replacement", vehicleId, vehicleName));
            }
            else if (ageYears >= 4)
            {
                if (!HasRecentNotification(existing, $"⚠️ {component} Age Due Soon", vehicleId, 14))
                    list.Add(CreateNotif($"⚠️ {component} Age Due Soon", $"Battery is approaching 5 years old. Consider replacement.", "Warning", "Replacement", vehicleId, vehicleName));
            }

            // Voltage based
            if (voltage > 0)
            {
                if (voltage < 12.4)
                {
                    if (!HasRecentNotification(existing, $"🔴 {component} Voltage Low", vehicleId, 3))
                        list.Add(CreateNotif($"🔴 {component} Voltage Low", $"Battery voltage is {voltage}V. Replace soon!", "Critical", "Replacement", vehicleId, vehicleName));
                }
                else if (voltage < 12.6)
                {
                    if (!HasRecentNotification(existing, $"⚠️ {component} Voltage Low", vehicleId, 7))
                        list.Add(CreateNotif($"⚠️ {component} Voltage Low", $"Battery voltage is {voltage}V. Check condition.", "Warning", "Inspection", vehicleId, vehicleName));
                }
            }

            // Corrosion
            if (latestCheck != null && latestCheck.HasCorrosion)
            {
                if (!HasRecentNotification(existing, $"⚠️ {component} Corrosion Detected", vehicleId, 30))
                    list.Add(CreateNotif($"⚠️ {component} Corrosion Detected", "Battery terminals show corrosion. Clean them.", "Warning", "Inspection", vehicleId, vehicleName));
            }

            // General check reminder
            if (latestCheck == null || (DateTime.UtcNow - latestCheck.CheckDate).TotalDays > 90)
            {
                if (!HasRecentNotification(existing, $"🔍 {component} Check Reminder", vehicleId, 30))
                    list.Add(CreateNotif($"🔍 {component} Check Reminder", "It's been a while since your last battery check. Check voltage and terminals.", "Info", "Inspection", vehicleId, vehicleName));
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

    public class BatteryHealthResult
    {
        public string OverallHealth { get; set; } = "Unknown";
        public int HealthPercentage { get; set; }
    }
}