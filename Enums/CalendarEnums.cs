namespace NepaliPanchanga.Enums;

/// <summary>Supported application UI languages.</summary>
public enum AppLanguage
{
    English,
    Nepali
}

/// <summary>Supported application visual themes.</summary>
public enum AppTheme
{
    Light,
    Dark,
    System
}

/// <summary>Display format for calendar numerals and labels.</summary>
public enum CalendarNumeralMode
{
    English,
    Nepali,
    Both
}

/// <summary>Ephemeris model used for Panchanga positions.</summary>
public enum PanchangaCalculationSystem
{
    NepaliOfficialSuryaSiddhanta,
    ModernDrikLahiri
}

/// <summary>Classification for calendar holidays and festivals.</summary>
public enum HolidayCategory
{
    Public,
    Festival,
    Cultural,
    International,
    Observance
}

/// <summary>Primary navigation sections in the application sidebar.</summary>
public enum SidebarSection
{
    Dashboard,
    NepaliCalendar,
    EnglishCalendar,
    DateConverter,
    TithiPanchanga,
    HolidaysFestivals,
    EventsReminders,
    Forex,
    DesktopWidget,
    ActiveWidgetSettings,
    Settings,
    About
}

/// <summary>Date conversion direction.</summary>
public enum ConversionDirection
{
    AdToBs,
    BsToAd
}

/// <summary>Recurrence pattern for user calendar events.</summary>
public enum EventRecurrenceType
{
    None,
    Daily,
    Weekly,
    MonthlyBs,
    YearlyBs,
    YearlyAd,
    YearlyLunarTithi,
    MonthlyPurnima,
    MonthlyEkadashi,
    MonthlySankranti
}
