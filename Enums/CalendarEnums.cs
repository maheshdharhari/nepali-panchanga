namespace NepaliPanchanga.Enums;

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
