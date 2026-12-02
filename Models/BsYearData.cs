namespace NepaliPanchanga.Models;

/// <summary>
/// Month-length definition and AD start date for a single Bikram Sambat year.
/// </summary>
/// <param name="Year">The Bikram Sambat year number (e.g., 2083).</param>
/// <param name="StartGregorianDate">The Gregorian date corresponding to 1 Baisakh of <paramref name="Year"/>.</param>
/// <param name="MonthDays">A 12-element read-only list of day counts for Baisakh (index 0) through Chaitra (index 11).</param>
public sealed record BsYearData(
    int Year,
    DateOnly StartGregorianDate,
    IReadOnlyList<int> MonthDays)
{
    /// <summary>Gets the total number of days in this Bikram Sambat year.</summary>
    public int TotalDays { get; } = MonthDays.Sum();
}

/// <summary>
/// Provenance and coverage metadata for the BS calendar dataset.
/// </summary>
/// <param name="Source">Origin or attribution of the dataset.</param>
/// <param name="Version">Dataset version string.</param>
/// <param name="License">License identifier for the dataset.</param>
/// <param name="MinBsYear">Earliest Bikram Sambat year covered.</param>
/// <param name="MaxBsYear">Latest Bikram Sambat year covered.</param>
/// <param name="MinGregorianDate">Earliest Gregorian date covered.</param>
/// <param name="MaxGregorianDate">Latest Gregorian date covered.</param>
/// <param name="Notes">Additional notes describing the dataset.</param>
public sealed record CalendarDatasetMetadata(
    string Source,
    string Version,
    string License,
    int MinBsYear,
    int MaxBsYear,
    DateOnly MinGregorianDate,
    DateOnly MaxGregorianDate,
    string Notes);

/// <summary>
/// Supported BS and AD range returned by the converter service.
/// </summary>
/// <param name="MinNepaliDate">Earliest supported Bikram Sambat date.</param>
/// <param name="MaxNepaliDate">Latest supported Bikram Sambat date.</param>
/// <param name="MinGregorianDate">Earliest supported Gregorian date.</param>
/// <param name="MaxGregorianDate">Latest supported Gregorian date.</param>
/// <param name="Metadata">Dataset provenance and coverage metadata.</param>
public sealed record SupportedDateRange(
    NepaliDate MinNepaliDate,
    NepaliDate MaxNepaliDate,
    DateOnly MinGregorianDate,
    DateOnly MaxGregorianDate,
    CalendarDatasetMetadata Metadata);
