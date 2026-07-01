using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace Common.Utilities
{
    public static class EnumExtensions
    {
        public static IEnumerable<T> GetEnumValues<T>(this T input) where T : struct
        {
            if (!typeof(T).IsEnum)
                throw new NotSupportedException();

            return Enum.GetValues(input.GetType()).Cast<T>();
        }

        public static List<EnumValue> EnumValuesToList<T>()
        {
            List<EnumValue> values = new List<EnumValue>();
            foreach (var itemType in Enum.GetValues(typeof(T)))
            {
                //For each value of this enumeration, add a new EnumValue instance
                values.Add(new EnumValue()
                {
                    Name = Enum.GetName(typeof(T), itemType),
                    Value = (int)itemType
                });
            }
            return values;
        }
        public class EnumValue
        {
            public string Name { get; set; }
            public int Value { get; set; }
        }
        public static IEnumerable<T> GetEnumFlags<T>(this T input) where T : struct
        {
            if (!typeof(T).IsEnum)
                throw new NotSupportedException();

            foreach (var value in Enum.GetValues(input.GetType()))
                if ((input as Enum).HasFlag(value as Enum))
                    yield return (T)value;
        }
    }

    public class Enum<T> where T : Enum
    {
        public static IEnumerable<T> GetAllValuesAsIEnumerable()
        {
            return Enum.GetValues(typeof(T)).Cast<T>();
        }
    }

    public class EnumDTO
    {
        public int Key { get { return Convert.ToInt32(_enum); } }
        public string Name { get { return _enum.ToString(); } }
        private Enum _enum;
        public EnumDTO(Enum inputEnum)
        {
            _enum = inputEnum;
        }
    }



    //public enum MonitoringPeriod
    //{
    //    Weekly = 1,
    //    ByWeekly = 2,
    //    Monthly = 3,
    //    Quartery = 4,
    //}

}
