using NepaliPanchanga.Models;

namespace NepaliPanchanga.Interfaces;

/// <summary>
/// Abstraction over Bikram Sambat calendar lookup datasets so the engine
/// works cleanly with embedded, cached, or updated calendar tables.
/// </summary>
public interface INepaliCalendarDataProvider
{
    int MinBsYear { get; }
    int MaxBsYear { get; }
    DateOnly MinGregorianDate { get; }
    DateOnly MaxGregorianDate { get; }
    CalendarDatasetMetadata Metadata { get; }

    bool TryGetYearData(int bsYear, out BsYearData yearData);
    int GetDaysInMonth(int bsYear, int bsMonth);
    IReadOnlyList<BsYearData> GetAllYears();
}

/// <summary>
/// Provides exact, validated Bikram Sambat (BS) <-> Gregorian (AD) date conversion.
/// </summary>
public interface IDateConverterService
{
    SupportedDateRange GetSupportedRange();
    bool IsValidBsDate(int year, int month, int day);
    bool IsValidBsDate(NepaliDate date);
    bool IsValidAdDate(DateOnly date);
    int GetDaysInBsMonth(int year, int month);
    int GetDaysInBsYear(int year);

    DateOnly ConvertBsToAd(NepaliDate nepaliDate);
    NepaliDate ConvertAdToBs(DateOnly gregorianDate);

    bool TryConvertBsToAd(NepaliDate nepaliDate, out DateOnly gregorianDate, out string? errorMessage);
    bool TryConvertAdToBs(DateOnly gregorianDate, out NepaliDate nepaliDate, out string? errorMessage);
}

/// <summary>
/// Computes Panchanga astronomical elements for a given calendar date.
/// </summary>
public interface IPanchangaService
{
    PanchangaInfo GetPanchanga(DateOnly gregorianDate, NepaliDate? knownNepaliDate = null);
    DetailedPanchangaInfo GetDetailedPanchanga(DateOnly gregorianDate, NepaliDate? knownNepaliDate = null);
}

/// <summary>
/// Queries Nepali public holidays, festivals, and cultural observances.
/// </summary>
public interface IHolidayService
{
    IReadOnlyList<HolidayInfo> GetHolidaysForDate(DateOnly gregorianDate);
    IReadOnlyList<HolidayInfo> GetHolidaysForBsMonth(int bsYear, int bsMonth);
    IReadOnlyList<HolidayInfo> GetHolidaysForBsYear(int bsYear);
    HolidayInfo? GetNextPublicHoliday(DateOnly fromDate);
    HolidayInfo? GetUpcomingFestival(DateOnly fromDate);
}

/// <summary>
/// Persists user-created events and reminders.
/// </summary>
public interface IEventRepository
{
    Task<IReadOnlyList<CalendarEvent>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CalendarEvent>> GetForDateAsync(DateOnly date, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CalendarEvent>> GetForRangeAsync(DateOnly start, DateOnly end, CancellationToken cancellationToken = default);
    Task SaveAsync(CalendarEvent calendarEvent, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task ReplaceAllAsync(IEnumerable<CalendarEvent> events, CancellationToken cancellationToken = default);
}

/// <summary>
/// Expands recurring Bikram Sambat, Gregorian, and lunar-Tithi calendar events.
/// </summary>
public interface IEventRecurrenceService
{
    bool OccursOnDate(CalendarEvent ev, DateOnly gregorianDate, NepaliDate? knownNepaliDate = null);
    IReadOnlyList<CalendarEvent> ExpandForDate(IEnumerable<CalendarEvent> events, DateOnly gregorianDate);
    IReadOnlyList<CalendarEvent> ExpandForRange(IEnumerable<CalendarEvent> events, DateOnly start, DateOnly end);
    DateOnly? GetNextOccurrence(CalendarEvent ev, DateOnly fromDate);
}

/// <summary>
/// Persists recent date conversion history records.
/// </summary>
public interface IConversionHistoryRepository
{
    Task<IReadOnlyList<ConversionRecord>> GetRecentAsync(int maxCount = 25, CancellationToken cancellationToken = default);
    Task AddAsync(ConversionRecord record, CancellationToken cancellationToken = default);
    Task ClearAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Loads and saves user settings.
/// </summary>
public interface ISettingsService
{
    AppSettings Current { get; }
    string SettingsFolderPath { get; }
    string SettingsFilePath { get; }
    event EventHandler<AppSettings>? SettingsChanged;
    Task<AppSettings> LoadAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default);
}

/// <summary>
/// Provides runtime bilingual English/Nepali localization helpers.
/// </summary>
public interface ILocalizationService
{
    Enums.AppLanguage CurrentLanguage { get; }
    event EventHandler? LanguageChanged;
    void SetLanguage(Enums.AppLanguage language);
    string GetString(string key);
    string FormatNumber(int number, Enums.CalendarNumeralMode mode);
    string FormatDigits(string text, Enums.CalendarNumeralMode mode);
    string FormatNepaliDate(NepaliDate date, Enums.CalendarNumeralMode mode);
}
