namespace Ecommerce.Application.Extensions;

public static class DateTimeExtensions
{
    public static string ToRelativeTime(this DateTime dateTime)
    {
        var span = DateTime.UtcNow - dateTime;

        if (span.TotalMinutes < 1) return "just now";
        if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes} minutes ago";
        if (span.TotalHours < 24) return $"{(int)span.TotalHours} hours ago";
        if (span.TotalDays < 7) return $"{(int)span.TotalDays} days ago";
        if (span.TotalDays < 30) return $"{(int)(span.TotalDays / 7)} weeks ago";
        if (span.TotalDays < 365) return $"{(int)(span.TotalDays / 30)} months ago";
        return $"{(int)(span.TotalDays / 365)} years ago";
    }

    public static string ToShortDateString(this DateTime dateTime)
    {
        return dateTime.ToString("MMM dd, yyyy");
    }

    public static string ToFullDateString(this DateTime dateTime)
    {
        return dateTime.ToString("MMMM dd, yyyy");
    }

    public static string ToDateTimeString(this DateTime dateTime)
    {
        return dateTime.ToString("MMM dd, yyyy HH:mm");
    }

    public static string ToFullDateTimeString(this DateTime dateTime)
    {
        return dateTime.ToString("MMMM dd, yyyy HH:mm:ss");
    }

    public static bool IsBusinessDay(this DateTime dateTime)
    {
        return dateTime.DayOfWeek is not DayOfWeek.Saturday and not DayOfWeek.Sunday;
    }

    public static int BusinessDaysUntil(this DateTime start, DateTime end)
    {
        var businessDays = 0;
        for (var date = start.Date; date < end.Date; date = date.AddDays(1))
        {
            if (date.IsBusinessDay()) businessDays++;
        }

        return businessDays;
    }

    public static bool IsToday(this DateTime dateTime)
    {
        return dateTime.Date == DateTime.UtcNow.Date;
    }

    public static bool IsYesterday(this DateTime dateTime)
    {
        return dateTime.Date == DateTime.UtcNow.Date.AddDays(-1);
    }

    public static bool IsThisWeek(this DateTime dateTime)
    {
        var now = DateTime.UtcNow;
        var startOfWeek = now.AddDays(-(int)now.DayOfWeek);
        return dateTime >= startOfWeek && dateTime <= now;
    }

    public static bool IsThisMonth(this DateTime dateTime)
    {
        var now = DateTime.UtcNow;
        return dateTime.Year == now.Year && dateTime.Month == now.Month;
    }

    public static DateTime StartOfDay(this DateTime dateTime)
    {
        return dateTime.Date;
    }

    public static DateTime EndOfDay(this DateTime dateTime)
    {
        return dateTime.Date.AddDays(1).AddTicks(-1);
    }

    public static DateTime StartOfWeek(this DateTime dateTime)
    {
        var diff = (7 + (dateTime.DayOfWeek - System.DayOfWeek.Monday)) % 7;
        return dateTime.AddDays(-1 * diff).Date;
    }

    public static DateTime StartOfMonth(this DateTime dateTime)
    {
        return new DateTime(dateTime.Year, dateTime.Month, 1);
    }

    public static DateTime EndOfMonth(this DateTime dateTime)
    {
        return dateTime.AddDays(1 - dateTime.Day).AddMonths(1).AddDays(-1);
    }

    public static int DaysInMonth(this DateTime dateTime)
    {
        return DateTime.DaysInMonth(dateTime.Year, dateTime.Month);
    }
}

public static class DecimalExtensions
{
    public static string ToCurrencyString(this decimal value, string currencyCode = "USD")
    {
        var cultureName = currencyCode.ToUpperInvariant() switch
        {
            "USD" => "en-US",
            "EUR" => "de-DE",
            "GBP" => "en-GB",
            "JPY" => "ja-JP",
            _ => null
        };

        return cultureName is null
            ? $"{value:F2} {currencyCode}"
            : value.ToString(currencyCode == "JPY" ? "C0" : "C", new System.Globalization.CultureInfo(cultureName));
    }

    public static string ToPercentageString(this decimal value)
    {
        return $"{value:P1}";
    }

    public static decimal RoundTo2Decimal(this decimal value)
    {
        return Math.Round(value, 2);
    }

    public static decimal RoundToTwoDecimals(this decimal value) => Math.Round(value, 2);

    public static decimal ToPercentage(this decimal value, decimal total) =>
        total == 0 ? 0 : Math.Round(value / total * 100, 2);

    public static decimal CeilingToNearest(this decimal value, decimal nearest)
    {
        return Math.Ceiling(value / nearest) * nearest;
    }

    public static decimal FloorToNearest(this decimal value, decimal nearest)
    {
        return Math.Floor(value / nearest) * nearest;
    }

    public static bool IsBetween(this decimal value, decimal min, decimal max)
    {
        return value >= min && value <= max;
    }
}

public static class GuidExtensions
{
    public static string ToShortString(this Guid guid)
    {
        return guid.ToString("N")[..8];
    }

    public static bool IsEmpty(this Guid? guid)
    {
        return guid is null || guid == Guid.Empty;
    }

    public static bool IsValid(this Guid guid)
    {
        return guid != Guid.Empty;
    }
}
