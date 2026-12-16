using System;
using System.Globalization;

namespace CarCareApp.Services
{
    public class PersianCalendarService
    {
        private readonly PersianCalendar _pc = new PersianCalendar();

        public string ToPersianDate(DateTime date)
        {
            int year = _pc.GetYear(date);
            int month = _pc.GetMonth(date);
            int day = _pc.GetDayOfMonth(date);
            // Format: ۱۴۰۲/۰۵/۱۲
            return $"{year}/{month:00}/{day:00}";
        }

        public string ToPersianDateWithTime(DateTime date)
        {
            return $"{ToPersianDate(date)} {date.Hour:00}:{date.Minute:00}";
        }

        // Optional: get day of week in Persian
        public string GetPersianDayOfWeek(DateTime date)
        {
            var days = new[] { "یکشنبه", "دوشنبه", "سه‌شنبه", "چهارشنبه", "پنجشنبه", "جمعه", "شنبه" };
            return days[(int)_pc.GetDayOfWeek(date)];
        }
    }
}