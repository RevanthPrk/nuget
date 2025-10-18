using System;
using System.Globalization;

namespace RevaAni;

public static class DateFormatter
{
    public static string FormatDate(
        string dateInput,
        string targetTimeZone = "UTC",
        string formatType = "ISO",
        string culture = "en-US")
    {
        // 1️⃣ Parse input
        var inputDate = DateTime.ParseExact(dateInput, "dd,MM,yyyy - HH:mm:ss", null);

        // 2️⃣ Convert timezone
        var targetZone = TimeZoneInfo.FindSystemTimeZoneById(GetTimeZoneId(targetTimeZone));
        var converted = TimeZoneInfo.ConvertTime(inputDate, targetZone);

        // 3️⃣ Return formatted output
        return formatType.ToLower() switch
        {
            "short" => converted.ToString("dd/MM/yyyy", new CultureInfo(culture)),
            "long" => converted.ToString("dddd, dd MMMM yyyy hh:mm tt", new CultureInfo(culture)),
            _ => converted.ToString("yyyy-MM-ddTHH:mm:ssK") // ISO default
        };
    }

    private static string GetTimeZoneId(string key) => key.ToUpper() switch
    {
        "IST" => "India Standard Time",
        "UTC" => "UTC",
        "EST" => "Eastern Standard Time",
        "CST" => "Central Standard Time",
        "PST" => "Pacific Standard Time",
        _ => "UTC"
    };
}
