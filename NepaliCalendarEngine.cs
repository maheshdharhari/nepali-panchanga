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
/// <remarks>
/// Thread-safe for concurrent read/calculation calls when using the default embedded provider.
/// All date conversions and Panchanga calculations run completely offline without external network requests.
/// </remarks>
public sealed class NepaliCalendarEngine
{
    private static readonly Lazy<NepaliCalendarEngine> LazyDefault =
        new(() => new NepaliCalendarEngine());

    /// <summary>
    /// Gets the shared default engine instance backed by the embedded 1901–2199 BS dataset,
    /// configured for Kathmandu, Nepal using <see cref="PanchangaCalculationSystem.NepaliOfficialSuryaSiddhanta"/>.
    /// </summary>
    public static NepaliCalendarEngine Default => LazyDefault.Value;

    /// <summary>Gets the underlying Bikram Sambat calendar data provider.</summary>
    public INepaliCalendarDataProvider DataProvider { get; }

    /// <summary>Gets the date conversion service used for BS ↔ AD conversions and validation.</summary>
    public IDateConverterService DateConverter { get; }

    /// <summary>Gets the astronomical Panchanga calculation service.</summary>
    public IPanchangaService Panchanga { get; }

    /// <summary>
    /// Initializes a new <see cref="NepaliCalendarEngine"/> with an optional observer location,
    /// calculation system, and custom calendar data provider.
    /// </summary>
    /// <param name="location">
    /// Observer coordinates, elevation, and time zone. When <see langword="null"/>, defaults to
    /// <c>Kathmandu, Nepal</c> (<see cref="ObserverLocations.Presets"/>[0]).
    /// </param>
    /// <param name="calculationSystem">
    /// The astronomical ephemeris model to use for Panchanga calculations.
    /// Defaults to <see cref="PanchangaCalculationSystem.NepaliOfficialSuryaSiddhanta"/>.
    /// </param>
    /// <param name="dataProvider">
    /// Optional custom Bikram Sambat calendar data provider. When <see langword="null"/>,
    /// uses <see cref="EmbeddedBsDataProvider"/>.
    /// </param>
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

    /// <summary>Gets the supported Bikram Sambat and Gregorian date bounds from the active data provider.</summary>
    public SupportedDateRange SupportedRange => DateConverter.GetSupportedRange();

    /// <summary>
    /// Converts a Gregorian (<see cref="DateOnly"/>) date to its corresponding Bikram Sambat (BS) date.
    /// </summary>
    /// <param name="gregorianDate">The Gregorian date to convert.</param>
    /// <returns>The corresponding <see cref="NepaliDate"/>.</returns>
    /// <exception cref="DateConversionException">
    /// Thrown when <paramref name="gregorianDate"/> is outside <see cref="SupportedRange"/>.
    /// </exception>
    public NepaliDate ToNepaliDate(DateOnly gregorianDate) => DateConverter.ConvertAdToBs(gregorianDate);

    /// <summary>
    /// Converts a <see cref="DateTime"/> (using its date component) to its corresponding Bikram Sambat (BS) date.
    /// </summary>
    /// <param name="dateTime">The <see cref="DateTime"/> whose date portion will be converted.</param>
    /// <returns>The corresponding <see cref="NepaliDate"/>.</returns>
    /// <exception cref="DateConversionException">
    /// Thrown when the date portion of <paramref name="dateTime"/> is outside <see cref="SupportedRange"/>.
    /// </exception>
    public NepaliDate ToNepaliDate(DateTime dateTime) => DateConverter.ConvertAdToBs(DateOnly.FromDateTime(dateTime));

    /// <summary>
    /// Converts a Bikram Sambat (BS) date to its corresponding Gregorian (AD) date.
    /// </summary>
    /// <param name="nepaliDate">The Bikram Sambat date to convert.</param>
    /// <returns>The corresponding Gregorian <see cref="DateOnly"/>.</returns>
    /// <exception cref="DateConversionException">
    /// Thrown when <paramref name="nepaliDate"/> is invalid or outside <see cref="SupportedRange"/>.
    /// </exception>
    public DateOnly ToGregorianDate(NepaliDate nepaliDate) => DateConverter.ConvertBsToAd(nepaliDate);

    /// <summary>
    /// Converts a Bikram Sambat (BS) year, month, and day to its corresponding Gregorian (AD) date.
    /// </summary>
    /// <param name="bsYear">Bikram Sambat year (e.g., 2083).</param>
    /// <param name="bsMonth">Bikram Sambat month (1 = Baisakh through 12 = Chaitra).</param>
    /// <param name="bsDay">Day of the Bikram Sambat month (1-based).</param>
    /// <returns>The corresponding Gregorian <see cref="DateOnly"/>.</returns>
    /// <exception cref="DateConversionException">
    /// Thrown when the supplied BS date is invalid or outside <see cref="SupportedRange"/>.
    /// </exception>
    public DateOnly ToGregorianDate(int bsYear, int bsMonth, int bsDay) =>
        DateConverter.ConvertBsToAd(new NepaliDate(bsYear, bsMonth, bsDay));

    /// <summary>
    /// Attempts to convert a Gregorian date to Bikram Sambat (BS) without throwing on out-of-range input.
    /// </summary>
    /// <param name="gregorianDate">The Gregorian date to convert.</param>
    /// <param name="nepaliDate">When this method returns <see langword="true"/>, contains the converted BS date; otherwise <see langword="default"/>.</param>
    /// <returns><see langword="true"/> if conversion succeeded; otherwise <see langword="false"/>.</returns>
    public bool TryToNepaliDate(DateOnly gregorianDate, out NepaliDate nepaliDate) =>
        DateConverter.TryConvertAdToBs(gregorianDate, out nepaliDate, out _);

    /// <summary>
    /// Attempts to convert a Bikram Sambat (BS) date to Gregorian (AD) without throwing on invalid or out-of-range input.
    /// </summary>
    /// <param name="nepaliDate">The Bikram Sambat date to convert.</param>
    /// <param name="gregorianDate">When this method returns <see langword="true"/>, contains the converted AD date; otherwise <see langword="default"/>.</param>
    /// <returns><see langword="true"/> if conversion succeeded; otherwise <see langword="false"/>.</returns>
    public bool TryToGregorianDate(NepaliDate nepaliDate, out DateOnly gregorianDate) =>
        DateConverter.TryConvertBsToAd(nepaliDate, out gregorianDate, out _);

    /// <summary>
    /// Determines whether the specified Bikram Sambat year, month, and day form a valid date within <see cref="SupportedRange"/>.
    /// </summary>
    /// <param name="bsYear">Bikram Sambat year.</param>
    /// <param name="bsMonth">Bikram Sambat month (1–12).</param>
    /// <param name="bsDay">Day of the month.</param>
    /// <returns><see langword="true"/> if the date exists in the dataset; otherwise <see langword="false"/>.</returns>
    public bool IsValidBsDate(int bsYear, int bsMonth, int bsDay) =>
        DateConverter.IsValidBsDate(bsYear, bsMonth, bsDay);

    /// <summary>
    /// Returns the number of days in the specified Bikram Sambat year and month.
    /// </summary>
    /// <param name="bsYear">Bikram Sambat year.</param>
    /// <param name="bsMonth">Bikram Sambat month (1–12).</param>
    /// <returns>The number of days in the month (typically 29–32).</returns>
    /// <exception cref="DateConversionException">
    /// Thrown when <paramref name="bsMonth"/> is not between 1 and 12, or <paramref name="bsYear"/> is outside <see cref="SupportedRange"/>.
    /// </exception>
    public int GetDaysInBsMonth(int bsYear, int bsMonth) =>
        DateConverter.GetDaysInBsMonth(bsYear, bsMonth);

    /// <summary>
    /// Returns the total number of days in the specified Bikram Sambat year.
    /// </summary>
    /// <param name="bsYear">Bikram Sambat year.</param>
    /// <returns>Total days in the year (typically 365 or 366).</returns>
    /// <exception cref="DateConversionException">
    /// Thrown when <paramref name="bsYear"/> is outside <see cref="SupportedRange"/>.
    /// </exception>
    public int GetDaysInBsYear(int bsYear) =>
        DateConverter.GetDaysInBsYear(bsYear);

    /// <summary>
    /// Computes daily Panchanga elements (Tithi, Nakshatra, Yoga, Karana, Sunrise/Sunset, Rahu Kaal, Muhurta)
    /// for the specified Gregorian date using the engine's configured location and calculation system.
    /// </summary>
    /// <param name="gregorianDate">The Gregorian date for which to compute Panchanga.</param>
    /// <returns>A <see cref="PanchangaInfo"/> record containing the daily Panchanga summary.</returns>
    public PanchangaInfo GetPanchanga(DateOnly gregorianDate)
    {
        NepaliDate bsDate = ToNepaliDate(gregorianDate);
        return Panchanga.GetPanchanga(gregorianDate, bsDate);
    }

    /// <summary>
    /// Computes the full solar-day (Sunrise to next Sunrise) Panchanga breakdown including transition times,
    /// Day/Night Choghadiya, 24 Planetary Horas, and Lagna transits.
    /// </summary>
    /// <param name="gregorianDate">The Gregorian date for which to compute detailed Panchanga.</param>
    /// <returns>A <see cref="DetailedPanchangaInfo"/> record containing the complete solar-day breakdown.</returns>
    public DetailedPanchangaInfo GetDetailedPanchanga(DateOnly gregorianDate)
    {
        NepaliDate bsDate = ToNepaliDate(gregorianDate);
        return Panchanga.GetDetailedPanchanga(gregorianDate, bsDate);
    }

    /// <summary>Returns all built-in Nepal district and diaspora observer locations.</summary>
    public static IReadOnlyList<ObserverLocationPreset> GetAllLocations() => ObserverLocations.Presets;

    /// <summary>
    /// Searches built-in Nepal districts and diaspora cities by name or region/province.
    /// </summary>
    /// <param name="query">Case-insensitive search text; when <see langword="null"/> or whitespace, returns all presets.</param>
    /// <returns>A read-only list of matching <see cref="ObserverLocationPreset"/> entries.</returns>
    public static IReadOnlyList<ObserverLocationPreset> SearchLocations(string? query) => ObserverLocations.Filter(query);

    /// <summary>
    /// Formats a Bikram Sambat date in English, Nepali Devanagari script, or both.
    /// </summary>
    /// <param name="date">The Bikram Sambat date to format.</param>
    /// <param name="numeralMode">The numeral and script display mode.</param>
    /// <returns>A formatted date string (e.g., <c>15 Mangsir 2083</c>).</returns>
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

    /// <summary>
    /// Converts ASCII digits (<c>0</c>–<c>9</c>) in <paramref name="input"/> to Nepali Devanagari digits (<c>०</c>–<c>९</c>).
    /// </summary>
    /// <param name="input">The input string containing ASCII digits.</param>
    /// <returns>A string with ASCII digits replaced by Devanagari digits.</returns>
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
