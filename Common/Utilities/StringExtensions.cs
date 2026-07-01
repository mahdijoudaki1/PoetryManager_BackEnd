using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Collections.Generic;
using Serilog;

namespace Common.Utilities
{
    public static class StringExtensions
    {
        public static bool HasValue(this string value, bool ignoreWhiteSpace = true)
        {
            return ignoreWhiteSpace ? !string.IsNullOrWhiteSpace(value) : !string.IsNullOrEmpty(value);
        }

        public static int ToInt(this string value)
        {
            return Convert.ToInt32(value);
        }

        public static decimal ToDecimal(this string value)
        {
            return Convert.ToDecimal(value);
        }

        public static string ToNumeric(this int value)
        {
            return value.ToString("N0"); //"123,456"
        }

        public static string ToNumeric(this decimal value)
        {
            return value.ToString("N0");
        }

        public static string ToCurrency(this int value)
        {
            //fa-IR => current culture currency symbol => ریال
            //123456 => "123,123ریال"
            return value.ToString("C0");
        }

        public static string ToCurrency(this decimal value)
        {
            return value.ToString("C0");
        }

        public static string En2Fa(this string str)
        {
            return str.Replace("0", "۰")
                .Replace("1", "۱")
                .Replace("2", "۲")
                .Replace("3", "۳")
                .Replace("4", "۴")
                .Replace("5", "۵")
                .Replace("6", "۶")
                .Replace("7", "۷")
                .Replace("8", "۸")
                .Replace("9", "۹");
        }

        public static string Fa2En(this string str)
        {
            return str.Replace("۰", "0")
                .Replace("۱", "1")
                .Replace("۲", "2")
                .Replace("۳", "3")
                .Replace("۴", "4")
                .Replace("۵", "5")
                .Replace("۶", "6")
                .Replace("۷", "7")
                .Replace("۸", "8")
                .Replace("۹", "9")
                //iphone numeric
                .Replace("٠", "0")
                .Replace("١", "1")
                .Replace("٢", "2")
                .Replace("٣", "3")
                .Replace("٤", "4")
                .Replace("٥", "5")
                .Replace("٦", "6")
                .Replace("٧", "7")
                .Replace("٨", "8")
                .Replace("٩", "9");
        }

        public static string FixPersianChars(this string str)
        {
            return str.Replace("ﮎ", "ک")
                .Replace("ﮏ", "ک")
                .Replace("ﮐ", "ک")
                .Replace("ﮑ", "ک")
                .Replace("ك", "ک")
                .Replace("ي", "ی")
                .Replace(" ", " ")
                .Replace("‌", " ")
                .Replace("ھ", "ه");//.Replace("ئ", "ی");
        }

        public static string CleanString(this string str)
        {
            return str.Trim().FixPersianChars().Fa2En().NullIfEmpty();
        }

        public static string NullIfEmpty(this string str)
        {
            return str?.Length == 0 ? null : str;
        }

        public static string ConvertToTwoDigit(this string result)
        {


            if (result.Length == 1)
            {
                result = "0" + result;
            }

            return result;
        }
        public static string ConvertToTwoDigit(this int input)
        {

            string result = string.Empty;
            if (input < 10)
            {
                result = "0" + input.ToString();
            }
            else
            {
                result = input.ToString();
            }

            return result;
        }

        public static string ToJSON(this object obj)
        {            
            return JsonSerializer.Serialize(obj);
        }
        


        /// <summary>
        /// تعیین معتبر بودن کد ملی
        /// </summary>
        /// <param name="nationalCode">کد ملی وارد شده</param>
        /// <returns>
        /// در صورتی که کد ملی صحیح باشد خروجی <c>true</c> و در صورتی که کد ملی اشتباه باشد خروجی <c>false</c> خواهد بود
        /// </returns>
        /// <exception cref="System.Exception"></exception>
        public static Boolean IsValidNationalCode(this String nationalCode)
        {
            //در صورتی که کد ملی وارد شده تهی باشد

            if (String.IsNullOrEmpty(nationalCode))
                return false;// throw new Exception("لطفا کد ملی را صحیح وارد نمایید");


            //در صورتی که کد ملی وارد شده طولش کمتر از 10 رقم باشد
            if (nationalCode.Length != 10)
                return false;// throw new Exception("طول کد ملی باید ده کاراکتر باشد");

            //در صورتی که کد ملی ده رقم عددی نباشد
            var regex = new Regex(@"\d{10}");
            if (!regex.IsMatch(nationalCode))
                return false; //throw new Exception("کد ملی تشکیل شده از ده رقم عددی می‌باشد؛ لطفا کد ملی را صحیح وارد نمایید");

            //در صورتی که رقم‌های کد ملی وارد شده یکسان باشد
            var allDigitEqual = new[] { "0000000000", "1111111111", "2222222222", "3333333333", "4444444444", "5555555555", "6666666666", "7777777777", "8888888888", "9999999999" };
            if (allDigitEqual.Contains(nationalCode)) return false;


            //عملیات شرح داده شده در بالا
            var chArray = nationalCode.ToCharArray();
            var num0 = Convert.ToInt32(chArray[0].ToString()) * 10;
            var num2 = Convert.ToInt32(chArray[1].ToString()) * 9;
            var num3 = Convert.ToInt32(chArray[2].ToString()) * 8;
            var num4 = Convert.ToInt32(chArray[3].ToString()) * 7;
            var num5 = Convert.ToInt32(chArray[4].ToString()) * 6;
            var num6 = Convert.ToInt32(chArray[5].ToString()) * 5;
            var num7 = Convert.ToInt32(chArray[6].ToString()) * 4;
            var num8 = Convert.ToInt32(chArray[7].ToString()) * 3;
            var num9 = Convert.ToInt32(chArray[8].ToString()) * 2;
            var a = Convert.ToInt32(chArray[9].ToString());

            var b = (((((((num0 + num2) + num3) + num4) + num5) + num6) + num7) + num8) + num9;
            var c = b % 11;

            return (((c < 2) && (a == c)) || ((c >= 2) && ((11 - c) == a)));
        }


        #region [ Loger ]
        public enum LogType
        {
            Information = 1,
            Debug = 2,
            Error = 3,
        }
        public static void Logger(LogType logType, string projectTitle, string title, string desciption, bool startTransaction = false)
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()                
                .WriteTo.File($"logs/{projectTitle}.txt", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            switch (logType)
            {
                case LogType.Information:
                    if (startTransaction == true)
                    {
                        Log.Information("\n" + " -►-►-►-►-►-►-►-►-►-►-►-►-►-►-►-   START TRANSACTION   -◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄- " + "\n");
                        Log.Information(title + " : " + desciption);
                    }
                    else
                    {
                        Log.Information(title + " : " + desciption);
                    }
                    break;


                case LogType.Debug:
                    if (startTransaction == true)
                    {
                        Log.Information("\n" + " -►-►-►-►-►-►-►-►-►-►-►-►-►-►-►-   START TRANSACTION   -◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄- " + "\n");
                        Log.Debug(title + " : " + desciption);
                    }
                    else
                    {
                        Log.Debug(title + " : " + desciption);
                    }
                    break;


                case LogType.Error:
                    if (startTransaction == true)
                    {
                        Log.Information("\n" + " -►-►-►-►-►-►-►-►-►-►-►-►-►-►-►-   START TRANSACTION   -◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄- " + "\n");
                        Log.Error(title + " : " + desciption);
                    }
                    else
                    {
                        Log.Error(title + " : " + desciption);
                    }

                    break;
                default:
                    break;
            }

            Log.CloseAndFlush();
        }

        public static void Logger(LogType logType, string projectTitle, string title, object desciption, bool startTransaction = false)
        {

            string jsonDescription = Newtonsoft.Json.JsonConvert.SerializeObject(desciption);


            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()                
                .WriteTo.File($"logs/{projectTitle}.txt", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            switch (logType)
            {
                case LogType.Information:
                    if (startTransaction == true)
                    {
                        Log.Information("\n" + " -►-►-►-►-►-►-►-►-►-►-►-►-►-►-►-   START TRANSACTION   -◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄- " + "\n");
                        Log.Information(title + " : " + jsonDescription);
                    }
                    else
                    {
                        Log.Information(title + " : " + jsonDescription);
                    }
                    break;

                case LogType.Debug:
                    if (startTransaction == true)
                    {
                        Log.Information("\n" + " -►-►-►-►-►-►-►-►-►-►-►-►-►-►-►-   START TRANSACTION   -◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄- " + "\n");
                        Log.Debug(title + " : " + jsonDescription);
                    }
                    else
                    {
                        Log.Debug(title + " : " + jsonDescription);
                    }
                    break;

                case LogType.Error:
                    if (startTransaction == true)
                    {
                        Log.Information("\n" + " -►-►-►-►-►-►-►-►-►-►-►-►-►-►-►-   START TRANSACTION   -◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄-◄- " + "\n");
                        Log.Error(title + " : " + jsonDescription);
                    }
                    else
                    {
                        Log.Error(title + " : " + jsonDescription);
                    }
                    break;

                default:
                    break;
            }

            Log.CloseAndFlush();
        }
        #endregion [ Loger ]
    }
}
