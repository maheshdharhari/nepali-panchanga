using NepaliPanchanga.Models;

namespace NepaliPanchanga.Interfaces;

/// <summary>
/// Abstraction over Bikram Sambat calendar lookup datasets so the engine
/// works cleanly with embedded, cached, or updated calendar tables.
/// </summary>
public interface INepaliCalendarDataProvider
{
    /// <summary>Gets the earliest Bikram Sambat year supported by this provider.</summary>
    int MinBsYear { get; }
    /// <summary>Gets the latest Bikram Sambat year supported by this provider.</summary>
    int MaxBsYear { get; }
    /// <summary>Gets the earliest Gregorian date supported by this provider.</summary>
    DateOnly MinGregorianDate { get; }
    /// <summary>Gets the latest Gregorian date supported by this provider.</summary>
    DateOnly MaxGregorianDate { get; }
    /// <summary>Gets provenance and coverage metadata for the calendar dataset.</summary>
    CalendarDatasetMetadata Metadata { get; }

    /// <summary>Attempts to retrieve month-length and start-date data for <paramref name="bsYear"/>.</summary>
    bool TryGetYearData(int bsYear, out BsYearData yearData);
    /// <summary>Returns the number of days in the specified Bikram Sambat year and month.</summary>
    int GetDaysInMonth(int bsYear, int bsMonth);
    /// <summary>Returns all Bikram Sambat year records in ascending chronological order.</summary>
    IReadOnlyList<BsYearData> GetAllYears();
}

/// <summary>
/// Provides exact, validated Bikram Sambat (BS) ↔ Gregorian (AD) date conversion.
/// </summary>
public interface IDateConverterService
{
    /// <summary>Returns the supported Bikram Sambat and Gregorian date bounds.</summary>
    SupportedDateRange GetSupportedRange();
    /// <summary>Determines whether the specified BS year, month, and day form a valid date.</summary>
    bool IsValidBsDate(int year, int month, int day);
    /// <summary>Determines whether <paramref name="date"/> is a valid BS date.</summary>
    bool IsValidBsDate(NepaliDate date);
    /// <summary>Determines whether <paramref name="date"/> falls within the supported AD range.</summary>
    bool IsValidAdDate(DateOnly date);
    /// <summary>Returns the number of days in the specified BS year and month.</summary>
    int GetDaysInBsMonth(int year, int month);
    /// <summary>Returns the total number of days in the specified BS year.</summary>
    int GetDaysInBsYear(int year);

    /// <summary>Converts a Bikram Sambat date to Gregorian (AD).</summary>
    DateOnly ConvertBsToAd(NepaliDate nepaliDate);
    /// <summary>Converts a Gregorian (AD) date to Bikram Sambat (BS).</summary>
    NepaliDate ConvertAdToBs(DateOnly gregorianDate);

    /// <summary>Attempts to convert a Bikram Sambat date to Gregorian (AD) without throwing.</summary>
    bool TryConvertBsToAd(NepaliDate nepaliDate, out DateOnly gregorianDate, out string? errorMessage);
    /// <summary>Attempts to convert a Gregorian (AD) date to Bikram Sambat (BS) without throwing.</summary>
    bool TryConvertAdToBs(DateOnly gregorianDate, out NepaliDate nepaliDate, out string? errorMessage);
}

/// <summary>
/// Computes Panchanga astronomical elements for a given calendar date.
/// </summary>
public interface IPanchangaService
{
    /// <summary>Computes daily Panchanga elements for <paramref name="gregorianDate"/>.</summary>
    PanchangaInfo GetPanchanga(DateOnly gregorianDate, NepaliDate? knownNepaliDate = null);
    /// <summary>Computes the full solar-day Panchanga breakdown for <paramref name="gregorianDate"/>.</summary>
    DetailedPanchangaInfo GetDetailedPanchanga(DateOnly gregorianDate, NepaliDate? knownNepaliDate = null);
}

/// <summary>
/// Queries Nepali public holidays, festivals, and cultural observances.
/// </summary>
public interface IHolidayService
{
    /// <summary>Returns all holidays and observances occurring on <paramref name="gregorianDate"/>.</summary>
    IReadOnlyList<HolidayInfo> GetHolidaysForDate(DateOnly gregorianDate);
    /// <summary>Returns all holidays and observances in the specified BS year and month.</summary>
    IReadOnlyList<HolidayInfo> GetHolidaysForBsMonth(int bsYear, int bsMonth);
    /// <summary>Returns all holidays and observances in the specified BS year.</summary>
    IReadOnlyList<HolidayInfo> GetHolidaysForBsYear(int bsYear);
    /// <summary>Returns the next public holiday on or after <paramref name="fromDate"/>.</summary>
    HolidayInfo? GetNextPublicHoliday(DateOnly fromDate);
    /// <summary>Returns the next festival on or after <paramref name="fromDate"/>.</summary>
    HolidayInfo? GetUpcomingFestival(DateOnly fromDate);
}

/// <summary>
/// Persists user-created events and reminders.
/// </summary>
public interface IEventRepository
{
    /// <summary>Retrieves all stored calendar events.</summary>
    Task<IReadOnlyList<CalendarEvent>> GetAllAsync(CancellationToken cancellationToken = default);
    /// <summary>Retrieves all events scheduled for <paramref name="date"/>.</summary>
    Task<IReadOnlyList<CalendarEvent>> GetForDateAsync(DateOnly date, CancellationToken cancellationToken = default);
    /// <summary>Retrieves all events within the inclusive date range [<paramref name="start"/>, <paramref name="end"/>].</summary>
    Task<IReadOnlyList<CalendarEvent>> GetForRangeAsync(DateOnly start, DateOnly end, CancellationToken cancellationToken = default);
    /// <summary>Creates or updates a calendar event.</summary>
    Task SaveAsync(CalendarEvent calendarEvent, CancellationToken cancellationToken = default);
    /// <summary>Deletes a calendar event by its identifier.</summary>
    Task DeleteAsync(Guid eventId, CancellationToken cancellationToken = default);
    /// <summary>Replaces all stored events with the supplied collection.</summary>
    Task ReplaceAllAsync(IEnumerable<CalendarEvent> events, CancellationToken cancellationToken = default);
}

/// <summary>
/// Expands recurring Bikram Sambat, Gregorian, and lunar-Tithi calendar events.
/// </summary>
public interface IEventRecurrenceService
{
    /// <summary>Determines whether <paramref name="ev"/> occurs on <paramref name="gregorianDate"/>.</summary>
    bool OccursOnDate(CalendarEvent ev, DateOnly gregorianDate, NepaliDate? knownNepaliDate = null);
    /// <summary>Returns all events from <paramref name="events"/> occurring on <paramref name="gregorianDate"/>.</summary>
    IReadOnlyList<CalendarEvent> ExpandForDate(IEnumerable<CalendarEvent> events, DateOnly gregorianDate);
    /// <summary>Expands all events occurring within [<paramref name="start"/>, <paramref name="end"/>].</summary>
    IReadOnlyList<CalendarEvent> ExpandForRange(IEnumerable<CalendarEvent> events, DateOnly start, DateOnly end);
    /// <summary>Finds the next occurrence of <paramref name="ev"/> on or after <paramref name="fromDate"/>.</summary>
    DateOnly? GetNextOccurrence(CalendarEvent ev, DateOnly fromDate);
}

/// <summary>
/// Persists recent date conversion history records.
/// </summary>
public interface IConversionHistoryRepository
{
    /// <summary>Retrieves the most recent conversion records up to <paramref name="maxCount"/>.</summary>
    Task<IReadOnlyList<ConversionRecord>> GetRecentAsync(int maxCount = 25, CancellationToken cancellationToken = default);
    /// <summary>Appends a conversion record to the history store.</summary>
    Task AddAsync(ConversionRecord record, CancellationToken cancellationToken = default);
    /// <summary>Clears all stored conversion history records.</summary>
    Task ClearAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Loads and saves user settings.
/// </summary>
public interface ISettingsService
{
    /// <summary>Gets the currently loaded settings instance.</summary>
    AppSettings Current { get; }
    /// <summary>Gets the directory path where settings are stored.</summary>
    string SettingsFolderPath { get; }
    /// <summary>Gets the full file path of the persisted settings file.</summary>
    string SettingsFilePath { get; }
    /// <summary>Raised when settings are saved and updated.</summary>
    event EventHandler<AppSettings>? SettingsChanged;
    /// <summary>Loads settings from persistent storage.</summary>
    Task<AppSettings> LoadAsync(CancellationToken cancellationToken = default);
    /// <summary>Saves <paramref name="settings"/> to persistent storage.</summary>
    Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default);
}

/// <summary>
/// Provides runtime bilingual English/Nepali localization helpers.
/// </summary>
public interface ILocalizationService
{
    /// <summary>Gets the active UI language.</summary>
    Enums.AppLanguage CurrentLanguage { get; }
    /// <summary>Raised when the active language changes.</summary>
    event EventHandler? LanguageChanged;
    /// <summary>Sets the active UI language.</summary>
    void SetLanguage(Enums.AppLanguage language);
    /// <summary>Resolves a localized string by resource <paramref name="key"/>.</summary>
    string GetString(string key);
    /// <summary>Formats an integer according to <paramref name="mode"/>.</summary>
    string FormatNumber(int number, Enums.CalendarNumeralMode mode);
    /// <summary>Formats digits within <paramref name="text"/> according to <paramref name="mode"/>.</summary>
    string FormatDigits(string text, Enums.CalendarNumeralMode mode);
    /// <summary>Formats a <see cref="NepaliDate"/> according to <paramref name="mode"/>.</summary>
    string FormatNepaliDate(NepaliDate date, Enums.CalendarNumeralMode mode);
}
