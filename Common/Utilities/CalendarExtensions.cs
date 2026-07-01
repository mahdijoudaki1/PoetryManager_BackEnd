using System;
using System.Globalization;

namespace Common.Utilities
{
    public static class CalendarExtensions
    {
        public static DateTime ConvertShmasiToMiladiDateTime(this string shamsiDate)
        {
            PersianCalendar p = new PersianCalendar();
            string PersianDate1 = shamsiDate;
            string[] parts = PersianDate1.Split('/', '-');
            DateTime dta = p.ToDateTime(Convert.ToInt32(parts[0].Fa2En()), Convert.ToInt32(parts[1].Fa2En()), Convert.ToInt32(parts[2].Fa2En()), 0, 0, 0, 0);

            return dta;
        }

        public static string ConvertShmasiToMiladiString(this string shamsiDate)
        {
            try
            {

                string[] parts = shamsiDate.Split('/', '-');

                PersianCalendar pc = new PersianCalendar();
                DateTime dt = pc.ToDateTime(Convert.ToInt32(parts[0].Fa2En()), Convert.ToInt32(parts[1].Fa2En()), Convert.ToInt32(parts[2].Fa2En()), 0, 0, 0, 0);

                return dt.Year.ToString().ConvertToTwoDigit() + "-" + dt.Month.ToString().ConvertToTwoDigit() + "-" + dt.Day.ToString().ConvertToTwoDigit() + "T00:00:00";
            }
            catch
            {
                return "-";
            }

        }

        public static string ConvertMiladiToShamsiString(this DateTime miladiDate)
        {
            try
            {
                PersianCalendar pc = new PersianCalendar();
                return string.Format("{0}/{1}/{2}", pc.GetYear(miladiDate), pc.GetMonth(miladiDate), pc.GetDayOfMonth(miladiDate));
            }
            catch
            {
                return "-";
            }

        }


    }
}
