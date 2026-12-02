namespace NepaliPanchanga.Enums;

/// <summary>Supported application UI languages.</summary>
public enum AppLanguage
{
    /// <summary>English language.</summary>
    English,
    /// <summary>Nepali (Devanagari) language.</summary>
    Nepali
}

/// <summary>Supported application visual themes.</summary>
public enum AppTheme
{
    /// <summary>Light color theme.</summary>
    Light,
    /// <summary>Dark color theme.</summary>
    Dark,
    /// <summary>Follow the operating system theme.</summary>
    System
}

/// <summary>Display format for calendar numerals and labels.</summary>
public enum CalendarNumeralMode
{
    /// <summary>ASCII digits and English month names (e.g., <c>15 Mangsir 2083</c>).</summary>
    English,
    /// <summary>Devanagari digits and Nepali month names (e.g., <c>१५ मंसिर २०८३</c>).</summary>
    Nepali,
    /// <summary>Both English and Nepali representations.</summary>
    Both
}

/// <summary>Ephemeris model used for Panchanga astronomical positions.</summary>
public enum PanchangaCalculationSystem
{
    /// <summary>
    /// Traditional Surya Siddhanta mean/true-motion model aligned with Nepali official Panchanga conventions.
    /// </summary>
    NepaliOfficialSuryaSiddhanta,
    /// <summary>
    /// Modern Drik Ganita astronomical model using the Lahiri (Chitrapaksha) Ayanamsa.
    /// </summary>
    ModernDrikLahiri
}

/// <summary>Classification for calendar holidays and festivals.</summary>
public enum HolidayCategory
{
    /// <summary>Official public holiday.</summary>
    Public,
    /// <summary>Religious or traditional festival.</summary>
    Festival,
    /// <summary>Cultural observance.</summary>
    Cultural,
    /// <summary>International observance.</summary>
    International,
    /// <summary>General observance day.</summary>
    Observance
}

/// <summary>Primary navigation sections in the application sidebar.</summary>
public enum SidebarSection
{
    /// <summary>Main dashboard overview.</summary>
    Dashboard,
    /// <summary>Bikram Sambat calendar view.</summary>
    NepaliCalendar,
    /// <summary>Gregorian calendar view.</summary>
    EnglishCalendar,
    /// <summary>BS ↔ AD date converter.</summary>
    DateConverter,
    /// <summary>Daily Tithi and Panchanga view.</summary>
    TithiPanchanga,
    /// <summary>Holidays and festivals browser.</summary>
    HolidaysFestivals,
    /// <summary>User events and reminders.</summary>
    EventsReminders,
    /// <summary>Foreign exchange rates view.</summary>
    Forex,
    /// <summary>Desktop widget configuration.</summary>
    DesktopWidget,
    /// <summary>Active widget settings.</summary>
    ActiveWidgetSettings,
    /// <summary>Application settings.</summary>
    Settings,
    /// <summary>About and version information.</summary>
    About
}

/// <summary>Date conversion direction.</summary>
public enum ConversionDirection
{
    /// <summary>Gregorian (AD) to Bikram Sambat (BS).</summary>
    AdToBs,
    /// <summary>Bikram Sambat (BS) to Gregorian (AD).</summary>
    BsToAd
}

/// <summary>Recurrence pattern for user calendar events.</summary>
public enum EventRecurrenceType
{
    /// <summary>One-time non-recurring event.</summary>
    None,
    /// <summary>Repeats every day.</summary>
    Daily,
    /// <summary>Repeats every 7 days.</summary>
    Weekly,
    /// <summary>Repeats on the same Bikram Sambat day each BS month.</summary>
    MonthlyBs,
    /// <summary>Repeats on the same Bikram Sambat month and day each BS year.</summary>
    YearlyBs,
    /// <summary>Repeats on the same Gregorian month and day each AD year.</summary>
    YearlyAd,
    /// <summary>Repeats on the same lunar Tithi in the same BS month each year.</summary>
    YearlyLunarTithi,
    /// <summary>Repeats on every Purnima (full moon, Tithi 15).</summary>
    MonthlyPurnima,
    /// <summary>Repeats on every Ekadashi (Tithi 11 or 26).</summary>
    MonthlyEkadashi,
    /// <summary>Repeats on every Sankranti (day 1 of each BS month).</summary>
    MonthlySankranti
}
