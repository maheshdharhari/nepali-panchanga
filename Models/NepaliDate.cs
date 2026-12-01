using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using NepaliPanchanga.Constants;

namespace NepaliPanchanga.Models;

/// <summary>
/// Immutable value type representing a Bikram Sambat (BS) calendar date.
/// Supports <see cref="IComparable{T}"/>, <see cref="IFormattable"/>, <see cref="ISpanFormattable"/>,
/// <see cref="IParsable{TSelf}"/>, <see cref="ISpanParsable{TSelf}"/>, and <see cref="System.Text.Json"/>.
/// </summary>
[JsonConverter(typeof(NepaliDateJsonConverter))]
public readonly record struct NepaliDate(int Year, int Month, int Day)
    : IComparable<NepaliDate>,
      IFormattable,
      ISpanFormattable,
      IParsable<NepaliDate>,
      ISpanParsable<NepaliDate>
{
    private static readonly Dictionary<string, int> MonthNameLookup = BuildMonthNameLookup();

    public int CompareTo(NepaliDate other)
    {
        int y = Year.CompareTo(other.Year);
        if (y != 0) return y;
        int m = Month.CompareTo(other.Month);
        return m != 0 ? m : Day.CompareTo(other.Day);
    }

    public static bool operator <(NepaliDate left, NepaliDate right) => left.CompareTo(right) < 0;
    public static bool operator >(NepaliDate left, NepaliDate right) => left.CompareTo(right) > 0;
    public static bool operator <=(NepaliDate left, NepaliDate right) => left.CompareTo(right) <= 0;
    public static bool operator >=(NepaliDate left, NepaliDate right) => left.CompareTo(right) >= 0;

    public string MonthNameEn => Month is >= 1 and <= 12 ? CalendarConstants.NepaliMonthsEn[Month - 1] : string.Empty;
    public string MonthNameNp => Month is >= 1 and <= 12 ? CalendarConstants.NepaliMonthsNp[Month - 1] : string.Empty;

    public string ToIsoString() => $"{Year:D4}-{Month:D2}-{Day:D2}";
    public string ToDevanagariIsoString() => CalendarConstants.ToDevanagariDigits(ToIsoString());

    public string ToDisplayString(bool nepaliScript = false) =>
        nepaliScript
            ? $"{CalendarConstants.ToDevanagariDigits(Day)} {MonthNameNp} {CalendarConstants.ToDevanagariDigits(Year)}"
            : $"{Day} {MonthNameEn} {Year}";

    public override string ToString() => ToIsoString();

    public string ToString(string? format, IFormatProvider? formatProvider = null)
    {
        if (string.IsNullOrEmpty(format) || format is "O" or "o" or "yyyy-MM-dd")
        {
            return ToIsoString();
        }

        if (format is "D" or "d MMMM yyyy")
        {
            return ToDisplayString(nepaliScript: false);
        }

        if (format is "N" or "np")
        {
            return ToDisplayString(nepaliScript: true);
        }

        if (format is "NI")
        {
            return ToDevanagariIsoString();
        }

        string mEn = MonthNameEn;
        string mShort = mEn.Length >= 3 ? mEn[..3] : mEn;

        return format
            .Replace("yyyy", Year.ToString("D4", CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace("yy", (Year % 100).ToString("D2", CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace("MMMM", mEn, StringComparison.Ordinal)
            .Replace("MMM", mShort, StringComparison.Ordinal)
            .Replace("MM", Month.ToString("D2", CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace("M", Month.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace("dd", Day.ToString("D2", CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace("d", Day.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal);
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format = default,
        IFormatProvider? provider = null)
    {
        string formatted = ToString(format.IsEmpty ? null : format.ToString(), provider);
        if (formatted.Length > destination.Length)
        {
            charsWritten = 0;
            return false;
        }

        formatted.AsSpan().CopyTo(destination);
        charsWritten = formatted.Length;
        return true;
    }

    public static NepaliDate Parse(string s, IFormatProvider? provider = null)
    {
        ArgumentNullException.ThrowIfNull(s);
        if (!TryParse(s, provider, out NepaliDate result))
        {
            throw new FormatException($"String '{s}' was not recognized as a valid Bikram Sambat date.");
        }
        return result;
    }

    public static bool TryParse(string? s, IFormatProvider? provider, out NepaliDate result) =>
        TryParse(s, out result);

    public static NepaliDate Parse(ReadOnlySpan<char> s, IFormatProvider? provider = null)
    {
        if (!TryParse(s, provider, out NepaliDate result))
        {
            throw new FormatException($"String '{s.ToString()}' was not recognized as a valid Bikram Sambat date.");
        }
        return result;
    }

    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out NepaliDate result) =>
        TryParse(s.ToString(), out result);

    public static bool TryParse(string? input, out NepaliDate result)
    {
        result = default;
        if (string.IsNullOrWhiteSpace(input)) return false;

        string normalized = CalendarConstants.ToEnglishDigits(input.Trim());
        string[] parts = normalized.Split(['-', '/', '.', ' ', ','], StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 3) return false;

        // 1. Standard numeric: YYYY-MM-DD (or YY-MM-DD)
        if (int.TryParse(parts[0], out int y0) &&
            TryParseMonthToken(parts[1], out int m1) &&
            int.TryParse(parts[2], out int d2))
        {
            int year = y0 is >= 0 and <= 99 ? 2000 + y0 : y0;
            if (year > 0 && m1 is >= 1 and <= 12 && d2 is >= 1 and <= 32)
            {
                result = new NepaliDate(year, m1, d2);
                return true;
            }
        }

        // 2. Day-first with month name: "15 Mangsir 2083" or "१५ मंसिर २०८३"
        if (int.TryParse(parts[0], out int d0) &&
            TryParseMonthName(parts[1], out int mName) &&
            int.TryParse(parts[2], out int y2))
        {
            int year = y2 is >= 0 and <= 99 ? 2000 + y2 : y2;
            if (year > 0 && mName is >= 1 and <= 12 && d0 is >= 1 and <= 32)
            {
                result = new NepaliDate(year, mName, d0);
                return true;
            }
        }

        // 3. Month-first with day & year: "Mangsir 15, 2083"
        if (TryParseMonthName(parts[0], out int mFirst) &&
            int.TryParse(parts[1], out int d1) &&
            int.TryParse(parts[2], out int yLast))
        {
            int year = yLast is >= 0 and <= 99 ? 2000 + yLast : yLast;
            if (year > 0 && mFirst is >= 1 and <= 12 && d1 is >= 1 and <= 32)
            {
                result = new NepaliDate(year, mFirst, d1);
                return true;
            }
        }

        return false;
    }

    private static bool TryParseMonthToken(string token, out int month) =>
        int.TryParse(token, out month) && month is >= 1 and <= 12 || TryParseMonthName(token, out month);

    private static bool TryParseMonthName(string token, out int month) =>
        MonthNameLookup.TryGetValue(token.Trim(), out month);

    private static Dictionary<string, int> BuildMonthNameLookup()
    {
        var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        void Add(int month, params string[] names)
        {
            foreach (string name in names)
            {
                map[name] = month;
            }
        }

        Add(1, "Baisakh", "Baishakh", "Vaisakh", "Vaishakh", "Baisak", "Bai", "बैशाख", "वैशाख");
        Add(2, "Jestha", "Jeth", "Jyeshtha", "Jyestha", "Jesth", "Jes", "जेठ", "जेष्ठ", "ज्येष्ठ");
        Add(3, "Ashadh", "Asar", "Ashad", "Asadh", "Aashadh", "Ash", "असार", "आषाढ");
        Add(4, "Shrawan", "Sawan", "Shravan", "Shrawon", "Srawan", "Shr", "साउन", "श्रावण");
        Add(5, "Bhadra", "Bhadau", "Bhadon", "Bha", "भदौ", "भाद्र");
        Add(6, "Ashwin", "Asoj", "Ashoj", "Aswin", "Ashvin", "Asw", "असोज", "आश्विन");
        Add(7, "Kartik", "Kattik", "Karttik", "Kar", "कार्तिक", "कात्तिक");
        Add(8, "Mangsir", "Mangshir", "Margashirsha", "Marga", "Man", "मंसिर", "मार्गशीर्ष", "मङ्सिर");
        Add(9, "Poush", "Push", "Paush", "Poosh", "Pou", "पुष", "पुस", "पौष");
        Add(10, "Magh", "Maagh", "Mag", "माघ");
        Add(11, "Falgun", "Phalgun", "Fagun", "Phagun", "Fal", "फागुन", "फाल्गुन");
        Add(12, "Chaitra", "Chait", "Chaitr", "Cha", "चैत", "चैत्र");

        return map;
    }
}

/// <summary>
/// Serializes <see cref="NepaliDate"/> as an ISO string (<c>yyyy-MM-dd</c>) and supports
/// deserializing from either string or <c>{ Year, Month, Day }</c> JSON objects.
/// </summary>
public sealed class NepaliDateJsonConverter : JsonConverter<NepaliDate>
{
    public override NepaliDate Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            string? str = reader.GetString();
            if (NepaliDate.TryParse(str, out NepaliDate parsed))
            {
                return parsed;
            }
            throw new JsonException($"Invalid NepaliDate string: '{str}'.");
        }

        if (reader.TokenType == JsonTokenType.StartObject)
        {
            int year = 0, month = 0, day = 0;
            while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
            {
                if (reader.TokenType != JsonTokenType.PropertyName) continue;
                string? prop = reader.GetString();
                reader.Read();
                if (string.Equals(prop, "Year", StringComparison.OrdinalIgnoreCase)) year = reader.GetInt32();
                else if (string.Equals(prop, "Month", StringComparison.OrdinalIgnoreCase)) month = reader.GetInt32();
                else if (string.Equals(prop, "Day", StringComparison.OrdinalIgnoreCase)) day = reader.GetInt32();
            }
            return new NepaliDate(year, month, day);
        }

        throw new JsonException($"Unexpected token {reader.TokenType} when reading NepaliDate.");
    }

    public override void Write(Utf8JsonWriter writer, NepaliDate value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.ToIsoString());
}
