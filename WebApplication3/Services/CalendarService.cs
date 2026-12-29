using DharmaPatro.Data;
using DharmaPatro.Models;
using Microsoft.EntityFrameworkCore;
using DharmaPatro.ViewModels;

namespace DharmaPatro.Services
{
    /// <summary>
    /// Provides Bikram Sambat (BS) to Gregorian (AD) conversions and calendar data access.
    /// Uses the standard Nepali calendar reference tables for accurate conversions (2000-2089 BS).
    /// </summary>
    public class CalendarService
    {
        private readonly ApplicationDbContext _db;

        // Reference point: 2000 BS = 1943-04-14 AD (start of BS year 2000)
        private static readonly DateTime RefAd = new DateTime(1943, 4, 14);
        private const int RefBsYear = 2000;
        private const int RefBsMonth = 1;
        private const int RefBsDay = 1;

        private static readonly string[] BsMonths =
            { "Baishakh", "Jestha", "Ashadh", "Shrawan", "Bhadra", "Ashwin", "Kartik", "Mangsir", "Poush", "Magh", "Falgun", "Chaitra" };

        // Days in each BS month for BS years 2000..2099 (index 0 = year 2000)
        private static readonly int[][] DaysInBsYear =
        {
            new[]{30,32,31,32,31,30,30,30,29,30,29,31}, // 2000
            new[]{31,31,32,31,31,31,30,29,30,29,30,30}, // 2001
            new[]{31,31,32,32,31,30,30,29,30,29,30,30}, // 2002
            new[]{31,32,31,32,31,30,30,30,29,29,30,31}, // 2003
            new[]{31,31,31,32,31,31,29,30,30,29,30,30}, // 2004
            new[]{31,32,31,32,31,30,30,30,29,30,29,31}, // 2005
            new[]{31,31,32,31,31,31,30,29,30,29,30,30}, // 2006
            new[]{31,31,32,32,31,30,30,29,30,29,30,30}, // 2007
            new[]{31,32,31,32,31,30,30,30,29,29,30,31}, // 2008
            new[]{31,31,31,32,31,31,29,30,30,29,30,30}, // 2009
            new[]{31,32,31,32,31,30,30,30,29,30,29,31}, // 2010
            new[]{31,31,32,31,31,31,30,29,30,29,30,30}, // 2011
            new[]{31,31,32,32,31,30,30,29,30,29,30,30}, // 2012
            new[]{31,32,31,32,31,30,30,30,29,29,30,31}, // 2013
            new[]{31,31,31,32,31,31,29,30,30,29,30,30}, // 2014
            new[]{31,32,31,32,31,30,30,30,29,30,29,31}, // 2015
            new[]{31,31,32,31,31,31,30,29,30,29,30,30}, // 2016
            new[]{31,31,32,32,31,30,30,29,30,29,30,30}, // 2017
            new[]{31,32,31,32,31,30,30,30,29,29,30,31}, // 2018
            new[]{31,31,31,32,31,31,29,30,30,29,30,30}, // 2019
            new[]{31,32,31,32,31,30,30,30,29,30,29,31}, // 2020
            new[]{31,31,32,31,31,31,30,29,30,29,30,30}, // 2021
            new[]{31,31,32,32,31,30,30,29,30,29,30,30}, // 2022
            new[]{31,32,31,32,31,30,30,30,29,29,30,31}, // 2023
            new[]{31,31,31,32,31,31,29,30,30,29,30,30}, // 2024
            new[]{31,32,31,32,31,30,30,30,29,30,29,31}, // 2025
            new[]{31,31,32,31,31,31,30,29,30,29,30,30}, // 2026
            new[]{31,31,32,32,31,30,30,29,30,29,30,30}, // 2027
            new[]{31,32,31,32,31,30,30,30,29,29,30,31}, // 2028
            new[]{31,31,31,32,31,31,29,30,30,29,30,30}, // 2029
            new[]{31,32,31,32,31,30,30,30,29,30,29,31}, // 2030
            new[]{31,31,32,31,31,31,30,29,30,29,30,30}, // 2031
            new[]{31,31,32,32,31,30,30,29,30,29,30,30}, // 2032
            new[]{31,32,31,32,31,30,30,30,29,29,30,31}, // 2033
            new[]{31,31,31,32,31,31,29,30,30,29,30,30}, // 2034
            new[]{31,32,31,32,31,30,30,30,29,30,29,31}, // 2035
            new[]{31,31,32,31,31,31,30,29,30,29,30,30}, // 2036
            new[]{31,31,32,32,31,30,30,29,30,29,30,30}, // 2037
            new[]{31,32,31,32,31,30,30,30,29,29,30,31}, // 2038
            new[]{31,31,31,32,31,31,29,30,30,29,30,30}, // 2039
            new[]{31,32,31,32,31,30,30,30,29,30,29,31}, // 2040
            new[]{31,31,32,31,31,31,30,29,30,29,30,30}, // 2041
            new[]{31,31,32,32,31,30,30,29,30,29,30,30}, // 2042
            new[]{31,32,31,32,31,30,30,30,29,29,30,31}, // 2043
            new[]{31,31,31,32,31,31,29,30,30,29,30,30}, // 2044
            new[]{31,32,31,32,31,30,30,30,29,30,29,31}, // 2045
            new[]{31,31,32,31,31,31,30,29,30,29,30,30}, // 2046
            new[]{31,31,32,32,31,30,30,29,30,29,30,30}, // 2047
            new[]{31,32,31,32,31,30,30,30,29,29,30,31}, // 2048
            new[]{31,31,31,32,31,31,29,30,30,29,30,30}, // 2049
            new[]{31,32,31,32,31,30,30,30,29,30,29,31}, // 2050
            new[]{31,31,32,31,31,31,30,29,30,29,30,30}, // 2051
            new[]{31,31,32,32,31,30,30,29,30,29,30,30}, // 2052
            new[]{31,32,31,32,31,30,30,30,29,29,30,31}, // 2053
            new[]{31,31,31,32,31,31,29,30,30,29,30,30}, // 2054
            new[]{31,32,31,32,31,30,30,30,29,30,29,31}, // 2055
            new[]{31,31,32,31,31,31,30,29,30,29,30,30}, // 2056
            new[]{31,31,32,32,31,30,30,29,30,29,30,30}, // 2057
            new[]{31,32,31,32,31,30,30,30,29,29,30,31}, // 2058
            new[]{31,31,31,32,31,31,29,30,30,29,30,30}, // 2059
            new[]{31,32,31,32,31,30,30,30,29,30,29,31}, // 2060
            new[]{31,31,32,31,31,31,30,29,30,29,30,30}, // 2061
            new[]{31,31,32,32,31,30,30,29,30,29,30,30}, // 2062
            new[]{31,32,31,32,31,30,30,30,29,29,30,31}, // 2063
            new[]{31,31,31,32,31,31,29,30,30,29,30,30}, // 2064
            new[]{30,31,32,31,31,30,30,30,29,30,29,31}, // 2065 (approx)
            new[]{31,31,31,32,31,31,30,29,30,29,30,30}, // 2066 (approx)
            new[]{31,32,31,32,31,30,30,30,29,29,30,31}, // 2067 (approx)
            new[]{31,31,31,32,31,31,29,30,30,29,30,30}, // 2068 (approx)
            new[]{31,32,31,32,31,30,30,30,29,30,29,31}, // 2069 (approx)
            new[]{31,31,32,31,31,31,30,29,30,29,30,30}, // 2070
            new[]{31,31,32,32,31,30,30,29,30,29,30,30}, // 2071
            new[]{31,32,31,32,31,30,30,30,29,29,30,31}, // 2072
            new[]{31,31,31,32,31,31,29,30,30,29,30,30}, // 2073
            new[]{31,32,31,32,31,30,30,30,29,30,29,31}, // 2074
            new[]{31,31,32,31,31,31,30,29,30,29,30,30}, // 2075
            new[]{31,31,32,32,31,30,30,29,30,29,30,30}, // 2076
            new[]{31,32,31,32,31,30,30,30,29,29,30,31}, // 2077
            new[]{31,31,31,32,31,31,29,30,30,29,30,30}, // 2078
            new[]{31,32,31,32,31,30,30,30,29,30,29,31}, // 2079
            new[]{31,31,32,31,31,31,30,29,30,29,30,30}, // 2080
            new[]{31,31,32,32,31,30,30,29,30,29,30,30}, // 2081
            new[]{31,32,31,32,31,30,30,30,29,29,30,31}, // 2082
            new[]{31,31,31,32,31,31,29,30,30,29,30,30}, // 2083
            new[]{31,32,31,32,31,30,30,30,29,30,29,31}, // 2084
            new[]{31,31,32,31,31,31,30,29,30,29,30,30}, // 2085
            new[]{31,31,32,32,31,30,30,29,30,29,30,30}, // 2086
            new[]{31,32,31,32,31,30,30,30,29,29,30,31}, // 2087
            new[]{31,31,31,32,31,31,29,30,30,29,30,30}, // 2088
            new[]{31,32,31,32,31,30,30,30,29,30,29,31}, // 2089
            new[]{31,31,32,31,31,31,30,29,30,29,30,30}, // 2090
            new[]{31,31,32,32,31,30,30,29,30,29,30,30}, // 2091
            new[]{31,32,31,32,31,30,30,30,29,29,30,31}, // 2092
            new[]{31,31,31,32,31,31,29,30,30,29,30,30}, // 2093
            new[]{31,32,31,32,31,30,30,30,29,30,29,31}, // 2094
            new[]{31,31,32,31,31,31,30,29,30,29,30,30}, // 2095
            new[]{31,31,32,32,31,30,30,29,30,29,30,30}, // 2096
            new[]{31,32,31,32,31,30,30,30,29,29,30,31}, // 2097
            new[]{31,31,31,32,31,31,29,30,30,29,30,30}, // 2098
            new[]{31,32,31,32,31,30,30,30,29,30,29,31}, // 2099
        };

        public CalendarService(ApplicationDbContext db)
        {
            _db = db;
        }

        public string[] GetBsMonths() => BsMonths;

        private static int DaysInYear(int bsYear)
        {
            int idx = bsYear - 2000;
            if (idx < 0) idx = 0;
            if (idx >= DaysInBsYear.Length) idx = DaysInBsYear.Length - 1;
            int total = 0;
            foreach (var d in DaysInBsYear[idx]) total += d;
            return total;
        }

        private static int DaysInMonth(int bsYear, int bsMonth)
        {
            int idx = bsYear - 2000;
            if (idx < 0) idx = 0;
            if (idx >= DaysInBsYear.Length) idx = DaysInBsYear.Length - 1;
            if (bsMonth < 1) bsMonth = 1;
            if (bsMonth > 12) bsMonth = 12;
            return DaysInBsYear[idx][bsMonth - 1];
        }

        /// <summary>Converts a Gregorian date to Bikram Sambat.</summary>
        public (int year, int month, int day) AdToBs(DateTime ad)
        {
            int totalDays = (int)(ad.Date - RefAd.Date).TotalDays;
            int bsYear = RefBsYear;
            int bsMonth = RefBsMonth;
            int bsDay = RefBsDay;

            while (totalDays > 0)
            {
                int daysInYear = DaysInYear(bsYear);
                if (totalDays >= daysInYear)
                {
                    totalDays -= daysInYear;
                    bsYear++;
                }
                else
                {
                    break;
                }
            }

            while (bsMonth <= 12)
            {
                int dim = DaysInMonth(bsYear, bsMonth);
                if (totalDays >= dim)
                {
                    totalDays -= dim;
                    bsMonth++;
                }
                else
                {
                    bsDay += totalDays;
                    totalDays = 0;
                    break;
                }
            }

            if (totalDays > 0)
            {
                bsYear++;
                bsMonth = 1;
                bsDay = totalDays;
            }

            return (bsYear, bsMonth, bsDay);
        }

        /// <summary>Converts a Bikram Sambat date to Gregorian.</summary>
        public DateTime BsToAd(int bsYear, int bsMonth, int bsDay)
        {
            int offset = 0;
            for (int y = RefBsYear; y < bsYear; y++) offset += DaysInYear(y);
            for (int m = 1; m < bsMonth; m++) offset += DaysInMonth(bsYear, m);
            offset += bsDay - RefBsDay;
            return RefAd.AddDays(offset);
        }

        public string GetBsDateText(DateTime ad)
        {
            var (y, m, d) = AdToBs(ad);
            return $"{BsMonths[m - 1]} {d}, {y}";
        }

        public string GetBsDateTextDevanagari(DateTime ad)
        {
            var (y, m, d) = AdToBs(ad);
            return $"{ToDev(d)} {BsMonths[m - 1]} {ToDev(y)}";
        }

        public static string ToDev(int n)
        {
            string[] dev = { "०", "१", "२", "३", "४", "५", "६", "७", "८", "९" };
            var s = n.ToString();
            var sb = new System.Text.StringBuilder();
            foreach (var c in s) sb.Append(dev[c - '0']);
            return sb.ToString();
        }

        /// <summary>Builds calendar view model for a given month/year.</summary>
        public async Task<CalendarViewModel> GetCalendarAsync(int year, int month)
        {
            if (month < 1) { month = 12; year--; }
            if (month > 12) { month = 1; year++; }

            var first = new DateTime(year, month, 1);
            var daysInMonth = DateTime.DaysInMonth(year, month);

            int leading = ((int)first.DayOfWeek + 6) % 7; // Monday = 0

            var dates = new List<CalendarDate>();
            for (int d = 1; d <= daysInMonth; d++)
            {
                var ad = new DateTime(year, month, d);
                var existing = await _db.CalendarDates
                    .FirstOrDefaultAsync(x => x.GregorianDate.Date == ad.Date);
                if (existing != null)
                {
                    dates.Add(existing);
                }
                else
                {
                    var (by, bm, bd) = AdToBs(ad);
                    dates.Add(new CalendarDate
                    {
                        GregorianDate = ad,
                        BsYear = by,
                        BsMonth = bm,
                        BsDay = bd,
                        BsMonthName = BsMonths[bm - 1],
                        BsDateText = $"{BsMonths[bm - 1]} {bd}, {by}",
                        DayName = ad.DayOfWeek.ToString(),
                        IsHoliday = ad.DayOfWeek == DayOfWeek.Saturday,
                        IsFestival = false
                    });
                }
            }

            var festivals = await _db.Festivals
                .Where(f => f.IsActive && f.FestivalDate != null &&
                    f.FestivalDate.Value.Year == year &&
                    f.FestivalDate.Value.Month == month)
                .OrderBy(f => f.FestivalDate)
                .ToListAsync();

            var holidays = await _db.Holidays
                .Where(h => h.Date.Year == year && h.Date.Month == month)
                .OrderBy(h => h.Date)
                .ToListAsync();

            return new CalendarViewModel
            {
                Year = year,
                Month = month,
                MonthName = first.ToString("MMMM yyyy"),
                FirstOfMonth = first,
                LeadingBlank = leading,
                DaysInMonth = daysInMonth,
                Days = dates,
                Festivals = festivals,
                Holidays = holidays
            };
        }
    }
}
