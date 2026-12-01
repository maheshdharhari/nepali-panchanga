namespace NepaliPanchanga.Models;

/// <summary>
/// Month-length definition and AD start date for a single Bikram Sambat year.
/// </summary>
public sealed record BsYearData(
    int Year,
    DateOnly StartGregorianDate,
    IReadOnlyList<int> MonthDays)
{
    public int TotalDays { get; } = MonthDays.Sum();
}

/// <summary>
/// Provenance and coverage metadata for the BS calendar dataset.
/// </summary>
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
public sealed record SupportedDateRange(
    NepaliDate MinNepaliDate,
    NepaliDate MaxNepaliDate,
    DateOnly MinGregorianDate,
    DateOnly MaxGregorianDate,
    CalendarDatasetMetadata Metadata);
