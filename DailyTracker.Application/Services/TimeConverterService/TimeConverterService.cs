using System.Diagnostics;
using System.Text.RegularExpressions;

namespace DailyTracker.Application.Services;

public sealed class TimeConverterService : ITimeConverterService
{
    public const string DateTimeRegexFormat = @"(((?<yearInt>\d*)\s*(?<yearText>عام|عامان|أعوام))((?<monthInt>\d*)\s*(?<monthText>شهر|شهران|شهور))((?<dayInt>\d*)\s*(?<dayText>يوم|أيام|يومان)))";
    public string GetString(double minutes)
    {
        try
        {
            var tSpan = TimeSpan.FromMinutes(minutes);
            var strDuration = new StringBuilder();
            if (tSpan.Days > 365)
            {
                var years = tSpan.Days / 365;
                if (years == 2)
                {
                    strDuration.Append("عامان");
                }
                else if (years <= 10 && years != 1)
                {
                    strDuration.Append($"{years} أعوام");
                }
                else
                {
                    strDuration.Append($"{years} عام");
                }

                tSpan = new TimeSpan(tSpan.Days % 365, tSpan.Hours, tSpan.Minutes, tSpan.Seconds);
            }
            if (tSpan.Days > 30)
            {
                if (strDuration.Length > 0)
                {
                    strDuration.Append(" و ");
                }

                var months = tSpan.Days / 30;
                if (months == 2)
                {
                    strDuration.Append("شهران");
                }
                else if (months <= 10 && months != 1)
                {
                    strDuration.Append($"{months} شهور");
                }
                else
                {
                    strDuration.Append($"{months} شهر");
                }

                tSpan = new TimeSpan(tSpan.Days % 30, tSpan.Hours, tSpan.Minutes, tSpan.Seconds);
            }
            if (tSpan.Days > 0)
            {
                if (strDuration.Length > 0)
                {
                    strDuration.Append(" و ");
                }

                var days = tSpan.Days;
                if (days == 2)
                {
                    strDuration.Append("يومان");
                }
                else if (days <= 10 && days != 1)
                {
                    strDuration.Append($"{days} أيام");
                }
                else
                {
                    strDuration.Append($"{days} يوم");
                }

                tSpan = new TimeSpan(tSpan.Hours, tSpan.Minutes, tSpan.Seconds);
            }
            if (tSpan.Hours > 0)
            {
                if (strDuration.Length > 0)
                {
                    strDuration.Append(" و ");
                }

                if (tSpan.Hours == 2)
                {
                    strDuration.Append("ساعتان");
                }
                else if (tSpan.Hours <= 10 && tSpan.Hours != 1)
                {
                    strDuration.Append($"{tSpan.Hours} ساعات");
                }
                else
                {
                    strDuration.Append($"{tSpan.Hours} ساعة");
                }

                tSpan = new TimeSpan(0, tSpan.Minutes, tSpan.Seconds);
            }
            if (tSpan.Minutes > 0)
            {
                if (strDuration.Length > 0)
                {
                    strDuration.Append(" و ");
                }

                if (tSpan.Minutes == 2)
                {
                    strDuration.Append("دقيقتان");
                }
                else if (tSpan.Minutes <= 10 && tSpan.Minutes != 1)
                {
                    strDuration.Append($"{tSpan.Minutes} دقائق");
                }
                else
                {
                    strDuration.Append($"{tSpan.Minutes} دقيقة");
                }

                tSpan = new TimeSpan(0, 0, tSpan.Seconds);
            }
            if (tSpan.Seconds > 0)
            {
                if (strDuration.Length > 0)
                {
                    strDuration.Append(" و ");
                }

                if (tSpan.Seconds == 2)
                {
                    strDuration.Append("ثانيتان");
                }
                else if (tSpan.Seconds <= 10 && tSpan.Seconds != 1)
                {
                    strDuration.Append($"{tSpan.Seconds} ثوانٍ");
                }
                else
                {
                    strDuration.Append($"{tSpan.Seconds} ثانية");
                }
            }

            if (strDuration.Length > 0)
            {
                strDuration.Append(" تقريبًا");
            }

            return strDuration.ToString();
        }
        catch (Exception) { return ""; }
    }

    public double GetMinutes(string StringDateTime)
    {
        try
        {
            double result = 0;
            var yearInt = 0;
            var monthInt = 0;
            var dayInt = 0;
            var hourInt = 0;
            var minuteInt = 0;
            var secondInt = 0;

            var Match = Regex.Match(StringDateTime, @$"(((?<yearInt>\d*)\s*(?<yearText>عام|عامان|أعوام) و )?((?<monthInt>\d*)\s*(?<monthText>شهر|شهران|شهور) و )?((?<dayInt>\d*)\s*(?<dayText>يوم|أيام|يومان) و )?)((?<hourInt>\d*)\s*(?<hourText>ساعة|ساعات|ساعتان) و )?((?<minuteInt>\d*)\s*(?<minuteText>دقيقة|دقائق|دقيقتان) و )?((?<secondInt>\d*)\s*(?<secondText>ثانية|ثوانٍ|ثانيتان))?");

            if (Match.Groups["yearInt"].Success)
            {
                yearInt = int.Parse(Match.Groups["yearInt"].Value);
            }
            else if (Match.Groups["yearText"].Success && Match.Groups["yearText"].Value == "عامان")
            {
                yearInt = 2;
            }

            if (Match.Groups["monthInt"].Success)
            {
                monthInt = int.Parse(Match.Groups["monthInt"].Value);
            }
            else if (Match.Groups["monthText"].Success && Match.Groups["monthText"].Value == "شهران")
            {
                monthInt = 2;
            }

            if (Match.Groups["dayInt"].Success)
            {
                dayInt = int.Parse(Match.Groups["dayInt"].Value);
            }
            else if (Match.Groups["dayText"].Success && Match.Groups["dayText"].Value == "يومان")
            {
                dayInt = 2;
            }

            if (Match.Groups["hourInt"].Success)
            {
                hourInt = int.Parse(Match.Groups["hourInt"].Value);
            }
            else if (Match.Groups["hourText"].Success && Match.Groups["hourText"].Value == "ساعتان")
            {
                hourInt = 2;
            }

            if (Match.Groups["minuteInt"].Success)
            {
                minuteInt = int.Parse(Match.Groups["minuteInt"].Value);
            }
            else if (Match.Groups["minuteText"].Success && Match.Groups["minuteText"].Value == "دقيقتان")
            {
                minuteInt = 2;
            }

            if (Match.Groups["secondInt"].Success)
            {
                secondInt = int.Parse(Match.Groups["secondInt"].Value);
            }
            else if (Match.Groups["secondText"].Success && Match.Groups["secondText"].Value == "ثانيتان")
            {
                secondInt = 2;
            }

            result = yearInt * 365 * 60 * 60 +
                monthInt * 30 * 60 * 60 +
                dayInt * 60 * 60 +
                hourInt * 60 +
                minuteInt +
                secondInt / 60;

            return result;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.GetExceptionDescription());
            return 0;
        }
    }
}