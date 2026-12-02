using NepaliPanchanga;
using NepaliPanchanga.Calendar;
using NepaliPanchanga.Constants;
using NepaliPanchanga.Enums;
using NepaliPanchanga.Models;

var engine = NepaliCalendarEngine.Default;

// 1. BS <-> AD Conversion
NepaliDate bs = engine.ToNepaliDate(new DateOnly(2026, 12, 1));
DateOnly ad = engine.ToGregorianDate(2083, 8, 15);
Console.WriteLine($"AD 2026-12-01 -> BS {bs}");
Console.WriteLine($"BS 2083-08-15 -> AD {ad:yyyy-MM-dd}");

// 2. Date Formatting
Console.WriteLine($"English: {engine.FormatBsDate(bs, CalendarNumeralMode.English)}");
Console.WriteLine($"Nepali:  {engine.FormatBsDate(bs, CalendarNumeralMode.Nepali)}");
Console.WriteLine($"Both:    {engine.FormatBsDate(bs, CalendarNumeralMode.Both)}");

// 3. Date Validation
Console.WriteLine($"Is 2083-08-15 valid? {engine.IsValidBsDate(2083, 8, 15)}");
Console.WriteLine($"Is 2083-08-32 valid? {engine.IsValidBsDate(2083, 8, 32)}");
Console.WriteLine($"Days in Mangsir 2083: {engine.GetDaysInBsMonth(2083, 8)}");
Console.WriteLine($"Days in 2083 BS:      {engine.GetDaysInBsYear(2083)}");

// 4. Daily Panchanga
PanchangaInfo daily = engine.GetPanchanga(new DateOnly(2026, 12, 1));
Console.WriteLine($"Tithi: {daily.FullTithiEn} | Nakshatra: {daily.NakshatraEn} | Sunrise: {daily.Sunrise}");

// 5. Observer Locations & Detailed Panchanga
ObserverLocationPreset pokhara = NepaliCalendarEngine.SearchLocations("Pokhara")[0];
var pokharaEngine = new NepaliCalendarEngine(pokhara, PanchangaCalculationSystem.ModernDrikLahiri);
DetailedPanchangaInfo detailed = pokharaEngine.GetDetailedPanchanga(new DateOnly(2026, 12, 1));
Console.WriteLine($"Pokhara Horas: {detailed.HoraSlots.Count}, Lagna transits: {detailed.LagnaSlots.Count}");

// 6. Error Handling
try
{
    _ = engine.ToGregorianDate(1800, 1, 1);
}
catch (DateConversionException ex)
{
    Console.WriteLine($"Expected range error: {ex.Message}");
}
