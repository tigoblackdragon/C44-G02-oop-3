using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop3
{
    public struct HireDate : IComparable<HireDate>
    {
        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

        public HireDate(int day, int month, int year)
        {
            if (day <= 0 || day > 31 || month <= 0 || month > 12 || year <= 1900)
                throw new ArgumentException("Invalid date input");

            Day = day;
            Month = month;
            Year = year;
        }

        public int CompareTo(HireDate other)
        {
            if (Year != other.Year) return Year.CompareTo(other.Year);
            if (Month != other.Month) return Month.CompareTo(other.Month);
            return Day.CompareTo(other.Day);
        }

        public override string ToString() => $"{Day:00}/{Month:00}/{Year}";
    }
}
