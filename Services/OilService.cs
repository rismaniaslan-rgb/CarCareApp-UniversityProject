using CarCareApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CarCareApp.Services
{
    public class OilService
    {
        public List<string> GetAllViscosities()
        {
            return new List<string>
            {
                "0W-16", "0W-20", "0W-30", "0W-40",
                "5W-20", "5W-30", "5W-40", "5W-50",
                "10W-30", "10W-40", "10W-50", "10W-60",
                "15W-40", "15W-50",
                "20W-40", "20W-50",
                "ISO VG 32", "ISO VG 46", "ISO VG 68", "ISO VG 100",
                "SAE 30", "SAE 40", "SAE 50"
            };
        }

        public int GetMaxMileageByApi(string apiGrade)
        {
            return apiGrade switch
            {
                "SJ" or "SL" => 5000,
                "SM" or "SN" => 7500,
                "SP" or "CK-4" or "FA-4" => 10000,
                "GL-4" or "GL-5" => 60000,
                _ => 7000
            };
        }

        public string GetHealthFromColor(string hexColor)
        {
            hexColor = hexColor.ToUpper();
            if (hexColor == "#FFD700" || hexColor == "#DAA520" || hexColor == "#C8A951")
                return "Good";
            if (hexColor == "#8B6508" || hexColor == "#6B4226" || hexColor == "#A0522D")
                return "Inspect";
            if (hexColor == "#2B1B0F" || hexColor == "#0A0A0A" || hexColor == "#1A1A1A")
                return "Critical";
            return "Unknown";
        }

        public string GetHealthFromStickiness(string stickiness)
        {
            return stickiness switch
            {
                "Thin/Watery" => "Inspect",
                "Normal/Smooth" => "Good",
                "Thick/Sludgy" => "Inspect",
                "Gritty/Particles" => "Critical",
                _ => "Unknown"
            };
        }

        public string GetCombinedHealth(string hexColor, string stickiness)
        {
            var colorHealth = GetHealthFromColor(hexColor);
            var stickinessHealth = GetHealthFromStickiness(stickiness);
            if (stickinessHealth == "Critical") return "Critical";
            if (stickinessHealth == "Inspect" && colorHealth == "Good") return "Inspect";
            var levels = new Dictionary<string, int> { { "Critical", 0 }, { "Inspect", 1 }, { "Good", 2 }, { "Unknown", 3 } };
            return levels[colorHealth] < levels[stickinessHealth] ? colorHealth : stickinessHealth;
        }

        public OilHealthResult CalculateOilHealth(
            OilReplacement? latestReplacement,
            OilInspection? latestInspection)
        {
            var result = new OilHealthResult();
            if (latestReplacement == null)
            {
                result.OverallHealth = "No Data";
                result.HealthPercentage = 0;
                result.RemainingKm = 0;
                result.MaxKm = 0;
                result.KmDrivenSinceReplacement = 0;
                result.PhysicalHealth = "No Data";
                return result;
            }

            result.MaxKm = GetMaxMileageByApi(latestReplacement.ApiGrade);

            if (latestInspection == null)
            {
                double daysSince = (DateTime.UtcNow - latestReplacement.ReplacementDate).TotalDays;
                double estimatedKm = daysSince * 40;
                result.RemainingKm = Math.Max(0, result.MaxKm - estimatedKm);
                result.KmDrivenSinceReplacement = estimatedKm;
                result.PhysicalHealth = "Unknown";
                result.OverallHealth = result.RemainingKm < 500 ? "Replace Soon" : "Good";
                result.HealthPercentage = (int)Math.Round((result.RemainingKm / result.MaxKm) * 100);
                result.HealthPercentage = Math.Max(0, Math.Min(100, result.HealthPercentage));
                return result;
            }

            double prevKm = latestReplacement.Unit == "MI" ? latestReplacement.OdometerReading * 1.609 : latestReplacement.OdometerReading;
            double currentKm = latestInspection.Unit == "MI" ? latestInspection.OdometerReading * 1.609 : latestInspection.OdometerReading;
            result.KmDrivenSinceReplacement = Math.Max(0, currentKm - prevKm);
            result.RemainingKm = Math.Max(0, result.MaxKm - result.KmDrivenSinceReplacement);
            result.PhysicalHealth = GetCombinedHealth(latestInspection.OilColorHex, latestInspection.Stickiness);

            if (result.PhysicalHealth == "Critical")
            {
                result.OverallHealth = "Critical";
                result.HealthPercentage = 10;
            }
            else if (result.PhysicalHealth == "Inspect")
            {
                result.OverallHealth = "Inspect";
                result.HealthPercentage = (int)Math.Round((result.RemainingKm / result.MaxKm) * 100);
                result.HealthPercentage = Math.Max(0, Math.Min(100, result.HealthPercentage));
            }
            else if (result.RemainingKm <= 0)
            {
                result.OverallHealth = "Overdue";
                result.HealthPercentage = 0;
            }
            else if (result.RemainingKm < 500)
            {
                result.OverallHealth = "Replace Soon";
                result.HealthPercentage = (int)Math.Round((result.RemainingKm / result.MaxKm) * 100);
                result.HealthPercentage = Math.Max(0, Math.Min(100, result.HealthPercentage));
            }
            else
            {
                result.OverallHealth = "Good";
                result.HealthPercentage = (int)Math.Round((result.RemainingKm / result.MaxKm) * 100);
                result.HealthPercentage = Math.Max(0, Math.Min(100, result.HealthPercentage));
            }

            result.HealthPercentage = Math.Max(0, Math.Min(100, result.HealthPercentage));
            return result;
        }

        // ---- NOTIFICATIONS ----
        public List<Notification> GenerateOilNotifications(
            OilReplacement? latestReplacement,
            OilInspection? latestInspection,
            OilHealthResult health,
            int vehicleId,
            string vehicleName,
            List<Notification> existing)
        {
            var list = new List<Notification>();
            if (latestReplacement == null) return list;

            if ((DateTime.UtcNow - latestReplacement.ReplacementDate).TotalDays < 7) return list;

            double remainingKm = health.RemainingKm;
            string component = "Engine Oil";

            if (remainingKm <= 0)
            {
                if (!HasRecentNotification(existing, $"🔴 {component} OVERDUE!", vehicleId, 7))
                    list.Add(CreateNotif($"🔴 {component} OVERDUE!", $"Oil change is overdue! Replace immediately.", "Critical", "Replacement", vehicleId, vehicleName));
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
                    list.Add(CreateNotif($"🔍 {component} Inspection Due", $"Check oil color and stickiness soon.", "Info", "Inspection", vehicleId, vehicleName));
            }

            if (latestInspection == null || (DateTime.UtcNow - latestInspection.InspectionDate).TotalDays > 60)
            {
                if (!HasRecentNotification(existing, $"🔍 {component} Inspection Reminder", vehicleId, 30))
                    list.Add(CreateNotif($"🔍 {component} Inspection Reminder", "It's been over 2 months since your last oil inspection.", "Info", "Inspection", vehicleId, vehicleName));
            }

            return list;
        }

        public bool HasRecentNotification(List<Notification> existing, int recordId, string type, double hoursThreshold = 24)
        {
            return existing.Any(n => n.OilChangeRecordId == recordId && n.Type == type && (DateTime.UtcNow - n.CreatedDate).TotalHours < hoursThreshold);
        }

        public string GetOverallHealth(string hexColor, string stickiness)
        {
            return GetCombinedHealth(hexColor, stickiness);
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

    public class OilHealthResult
    {
        public string OverallHealth { get; set; } = "Unknown";
        public int HealthPercentage { get; set; }
        public double RemainingKm { get; set; }
        public double MaxKm { get; set; }
        public double KmDrivenSinceReplacement { get; set; }
        public string PhysicalHealth { get; set; } = "Unknown";
    }
}