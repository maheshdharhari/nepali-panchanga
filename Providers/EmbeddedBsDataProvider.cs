using System.Reflection;
using System.Text.Json;
using NepaliPanchanga.Interfaces;
using NepaliPanchanga.Models;

namespace NepaliPanchanga.Providers;

/// <summary>
/// Loads the verified Bikram Sambat month-length lookup table (1901–2199 BS)
/// directly from embedded JSON resources with zero external dependencies.
/// </summary>
public sealed class EmbeddedBsDataProvider : INepaliCalendarDataProvider
{
    private const string EmbeddedResourceName = "NepaliPanchanga.Data.nepali-bs-data.json";
    private static readonly JsonSerializerOptions ReadOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly Dictionary<int, BsYearData> _yearsByNumber;
    private readonly IReadOnlyList<BsYearData> _orderedYears;

    /// <summary>Gets the earliest Bikram Sambat year in the embedded dataset.</summary>
    public int MinBsYear { get; }

    /// <summary>Gets the latest Bikram Sambat year in the embedded dataset.</summary>
    public int MaxBsYear { get; }

    /// <summary>Gets the earliest Gregorian date covered by the embedded dataset.</summary>
    public DateOnly MinGregorianDate { get; }

    /// <summary>Gets the latest Gregorian date covered by the embedded dataset.</summary>
    public DateOnly MaxGregorianDate { get; }

    /// <summary>Gets provenance, version, and coverage metadata for the embedded dataset.</summary>
    public CalendarDatasetMetadata Metadata { get; }

    /// <summary>
    /// Initializes a new <see cref="EmbeddedBsDataProvider"/> by loading and indexing the embedded JSON dataset.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Thrown if the embedded resource cannot be found or deserialized.
    /// </exception>
    public EmbeddedBsDataProvider()
    {
        Assembly asm = typeof(EmbeddedBsDataProvider).Assembly;
        using Stream stream = asm.GetManifestResourceStream(EmbeddedResourceName)
            ?? throw new InvalidOperationException($"Embedded resource '{EmbeddedResourceName}' was not found.");

        DatasetDocument? doc = JsonSerializer.Deserialize<DatasetDocument>(stream, ReadOptions);
        if (doc is null || doc.Years.Count == 0)
        {
            throw new InvalidOperationException("Failed to deserialize Bikram Sambat calendar dataset.");
        }

        _orderedYears = doc.Years
            .OrderBy(y => y.Year)
            .Select(y => new BsYearData(
                y.Year,
                DateOnly.ParseExact(y.StartGregorianDate, "yyyy-MM-dd"),
                y.MonthDays.AsReadOnly()))
            .ToArray();

        _yearsByNumber = _orderedYears.ToDictionary(y => y.Year);

        BsYearData first = _orderedYears[0];
        BsYearData last = _orderedYears[^1];

        MinBsYear = first.Year;
        MaxBsYear = last.Year;
        MinGregorianDate = first.StartGregorianDate;
        MaxGregorianDate = last.StartGregorianDate.AddDays(last.TotalDays - 1);

        Metadata = new CalendarDatasetMetadata(
            doc.Metadata.Source,
            doc.Metadata.Version,
            doc.Metadata.License,
            MinBsYear,
            MaxBsYear,
            MinGregorianDate,
            MaxGregorianDate,
            doc.Metadata.Notes);
    }

    /// <summary>
    /// Attempts to retrieve month-length and start-date metadata for the specified Bikram Sambat year.
    /// </summary>
    /// <param name="bsYear">The Bikram Sambat year to look up.</param>
    /// <param name="yearData">When this method returns <see langword="true"/>, contains the year's <see cref="BsYearData"/>.</param>
    /// <returns><see langword="true"/> if the year exists in the dataset; otherwise <see langword="false"/>.</returns>
    public bool TryGetYearData(int bsYear, out BsYearData yearData) =>
        _yearsByNumber.TryGetValue(bsYear, out yearData!);

    /// <summary>
    /// Returns the number of days in the specified Bikram Sambat year and month.
    /// </summary>
    /// <param name="bsYear">Bikram Sambat year.</param>
    /// <param name="bsMonth">Bikram Sambat month (1–12).</param>
    /// <returns>The number of days in the month.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="bsMonth"/> is not between 1 and 12, or <paramref name="bsYear"/> is outside the dataset range.
    /// </exception>
    public int GetDaysInMonth(int bsYear, int bsMonth)
    {
        if (bsMonth is < 1 or > 12)
            throw new ArgumentOutOfRangeException(nameof(bsMonth), "BS month must be between 1 and 12.");
        if (!_yearsByNumber.TryGetValue(bsYear, out BsYearData? data))
            throw new ArgumentOutOfRangeException(nameof(bsYear), $"BS year {bsYear} is outside supported range {MinBsYear}–{MaxBsYear}.");
        return data.MonthDays[bsMonth - 1];
    }

    /// <summary>Returns all Bikram Sambat year records in ascending chronological order.</summary>
    public IReadOnlyList<BsYearData> GetAllYears() => _orderedYears;

    private sealed class DatasetDocument
    {
        public MetadataDto Metadata { get; set; } = new();
        public List<YearDto> Years { get; set; } = [];
    }

    private sealed class MetadataDto
    {
        public string Source { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public string License { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }

    private sealed class YearDto
    {
        public int Year { get; set; }
        public string StartGregorianDate { get; set; } = string.Empty;
        public int[] MonthDays { get; set; } = [];
    }
}
