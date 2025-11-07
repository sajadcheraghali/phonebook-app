using System.Globalization;

namespace PhoneBookApp.Utilities
{
    public static class PersianDateConverter
    {
        private static readonly PersianCalendar pc = new PersianCalendar();

        // تبدیل تاریخ میلادی به شمسی
        public static string ToPersianDate(DateTime? date)
        {
            if (!date.HasValue)
                return string.Empty;

            return $"{pc.GetYear(date.Value)}/{pc.GetMonth(date.Value):00}/{pc.GetDayOfMonth(date.Value):00}";
        }

        // تبدیل تاریخ شمسی به میلادی
        public static DateTime? ToGregorianDate(string? persianDate)
        {
            if (string.IsNullOrWhiteSpace(persianDate))
                return null;

            try
            {
                var parts = persianDate.Split('/');
                if (parts.Length != 3) return null;

                int year = int.Parse(parts[0]);
                int month = int.Parse(parts[1]);
                int day = int.Parse(parts[2]);

                return pc.ToDateTime(year, month, day, 0, 0, 0, 0);
            }
            catch
            {
                return null;
            }
        }

        // اعتبارسنجی تاریخ شمسی
        public static bool IsValidPersianDate(string? persianDate)
        {
            return ToGregorianDate(persianDate).HasValue;
        }

        public static bool TryParse(string? persianDate, out DateTime? result)
        {
            result = ToGregorianDate(persianDate);
            return result.HasValue;
        }
    }
}
