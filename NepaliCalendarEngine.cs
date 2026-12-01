using NepaliPanchanga.Calendar;
using NepaliPanchanga.Constants;
using NepaliPanchanga.Enums;
using NepaliPanchanga.Interfaces;
using NepaliPanchanga.Models;
using NepaliPanchanga.Providers;

namespace NepaliPanchanga;

/// <summary>
/// Zero-configuration entry point for offline Bikram Sambat (BS) ↔ Gregorian (AD) conversion
/// and astronomical Nepali Panchanga calculations.
/// </summary>
public sealed class NepaliCalendarEngine
{
    private static readonly Lazy<NepaliCalendarEngine> LazyDefault =
        new(() => new NepaliCalendarEngine());

    /// <summary>Shared default instance backed by the embedded 1975–2100 BS dataset (Kathmandu, Surya Siddhanta).</summary>
    public static NepaliCalendarEngine Default => LazyDefault.Value;

    public INepaliCalendarDataProvider DataProvider { get; }
    public IDateConverterService DateConverter { get; }
    public IPanchangaService Panchanga { get; }

    public NepaliCalendarEngine(
        ObserverLocationPreset? location = null,
        PanchangaCalculationSystem calculationSystem = PanchangaCalculationSystem.NepaliOfficialSuryaSiddhanta,
        INepaliCalendarDataProvider? dataProvider = null)
    {
        DataProvider = dataProvider ?? new EmbeddedBsDataProvider();
        DateConverter = new NepaliDateConverterService(DataProvider);
        ObserverLocationPreset loc = location ?? ObserverLocations.Presets[0];
        var settings = new AppSettings
        {
            LocationName = loc.Name,
            ObserverLatitude = loc.Latitude,
            ObserverLongitude = loc.Longitude,
            ObserverElevationMeters = loc.ElevationMeters,
            ObserverTimeZoneId = loc.TimeZoneId,
            CalculationSystem = calculationSystem
        };
        Panchanga = new AstronomicalPanchangaService(DateConverter, new StaticSettingsService(settings));
    }

    /// <summary>Supported Bikram Sambat and Gregorian date bounds.</summary>
    public SupportedDateRange SupportedRange => DateConverter.GetSupportedRange();

    /// <summary>Converts a Gregorian date to Bikram Sambat (BS).</summary>
    public NepaliDate ToNepaliDate(DateOnly gregorianDate) => DateConverter.ConvertAdToBs(gregorianDate);

    /// <summary>Converts a <see cref="DateTime"/> to Bikram Sambat (BS).</summary>
    public NepaliDate ToNepaliDate(DateTime dateTime) => DateConverter.ConvertAdToBs(DateOnly.FromDateTime(dateTime));

    /// <summary>Converts a Bikram Sambat (BS) date to Gregorian (AD).</summary>
    public DateOnly ToGregorianDate(NepaliDate nepaliDate) => DateConverter.ConvertBsToAd(nepaliDate);

    /// <summary>Converts Bikram Sambat (BS) year, month, and day to Gregorian (AD).</summary>
    public DateOnly ToGregorianDate(int bsYear, int bsMonth, int bsDay) =>
        DateConverter.ConvertBsToAd(new NepaliDate(bsYear, bsMonth, bsDay));

    public bool TryToNepaliDate(DateOnly gregorianDate, out NepaliDate nepaliDate) =>
        DateConverter.TryConvertAdToBs(gregorianDate, out nepaliDate, out _);

    public bool TryToGregorianDate(NepaliDate nepaliDate, out DateOnly gregorianDate) =>
        DateConverter.TryConvertBsToAd(nepaliDate, out gregorianDate, out _);

    public bool IsValidBsDate(int bsYear, int bsMonth, int bsDay) =>
        DateConverter.IsValidBsDate(bsYear, bsMonth, bsDay);

    public int GetDaysInBsMonth(int bsYear, int bsMonth) =>
        DateConverter.GetDaysInBsMonth(bsYear, bsMonth);

    public int GetDaysInBsYear(int bsYear) =>
        DateConverter.GetDaysInBsYear(bsYear);

    /// <summary>Computes daily Panchanga (Tithi, Nakshatra, Yoga, Karana, Sunrise/Sunset, Rahu Kaal, Muhurta).</summary>
    public PanchangaInfo GetPanchanga(DateOnly gregorianDate)
    {
        NepaliDate bsDate = ToNepaliDate(gregorianDate);
        return Panchanga.GetPanchanga(gregorianDate, bsDate);
    }

    /// <summary>Computes full solar-day Panchanga including transition times, Choghadiya, 24 Horas, and Lagna transits.</summary>
    public DetailedPanchangaInfo GetDetailedPanchanga(DateOnly gregorianDate)
    {
        NepaliDate bsDate = ToNepaliDate(gregorianDate);
        return Panchanga.GetDetailedPanchanga(gregorianDate, bsDate);
    }

    /// <summary>All built-in Nepal district and diaspora observer locations.</summary>
    public static IReadOnlyList<ObserverLocationPreset> GetAllLocations() => ObserverLocations.Presets;

    /// <summary>Searches built-in Nepal districts and diaspora cities by name, district, or province.</summary>
    public static IReadOnlyList<ObserverLocationPreset> SearchLocations(string? query) => ObserverLocations.Filter(query);

    /// <summary>Formats a Bikram Sambat date in English or Nepali Devanagari script.</summary>
    public string FormatBsDate(NepaliDate date, CalendarNumeralMode numeralMode = CalendarNumeralMode.English)
    {
        string enMonth = CalendarConstants.NepaliMonthsEn[date.Month - 1];
        string npMonth = CalendarConstants.NepaliMonthsNp[date.Month - 1];
        return numeralMode switch
        {
            CalendarNumeralMode.Nepali => $"{CalendarConstants.ToDevanagariDigits(date.Day)} {npMonth} {CalendarConstants.ToDevanagariDigits(date.Year)}",
            CalendarNumeralMode.Both => $"{date.Day} {enMonth} {date.Year} ({CalendarConstants.ToDevanagariDigits(date.Day)} {npMonth} {CalendarConstants.ToDevanagariDigits(date.Year)})",
            _ => $"{date.Day} {enMonth} {date.Year}"
        };
    }

    public string ToDevanagariDigits(string input) => CalendarConstants.ToDevanagariDigits(input);

    private sealed class StaticSettingsService(AppSettings current) : ISettingsService
    {
        public AppSettings Current { get; private set; } = current;
        public string SettingsFilePath => string.Empty;
        public string SettingsFolderPath => string.Empty;
        public event EventHandler<AppSettings>? SettingsChanged;

        public Task<AppSettings> LoadAsync(CancellationToken cancellationToken = default) => Task.FromResult(Current);

        public Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default)
        {
            Current = settings;
            SettingsChanged?.Invoke(this, settings);
            return Task.CompletedTask;
        }
    }
}
