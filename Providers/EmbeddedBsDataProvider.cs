using System.Reflection;
using System.Text.Json;
using NepaliPanchanga.Interfaces;
using NepaliPanchanga.Models;

namespace NepaliPanchanga.Providers;

/// <summary>
/// Loads the verified Bikram Sambat month-length lookup table (1975–2100 BS)
/// directly from embedded JSON resources with zero external dependencies.
/// </summary>
public sealed class EmbeddedBsDataProvider : INepaliCalendarDataProvider
{
    private const string EmbeddedResourceName = "NepaliPanchanga.Data.nepali-bs-data.json";
    private static readonly JsonSerializerOptions ReadOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly Dictionary<int, BsYearData> _yearsByNumber;
    private readonly IReadOnlyList<BsYearData> _orderedYears;

    public int MinBsYear { get; }
    public int MaxBsYear { get; }
    public DateOnly MinGregorianDate { get; }
    public DateOnly MaxGregorianDate { get; }
    public CalendarDatasetMetadata Metadata { get; }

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

    public bool TryGetYearData(int bsYear, out BsYearData yearData) =>
        _yearsByNumber.TryGetValue(bsYear, out yearData!);

    public int GetDaysInMonth(int bsYear, int bsMonth)
    {
        if (bsMonth is < 1 or > 12)
            throw new ArgumentOutOfRangeException(nameof(bsMonth), "BS month must be between 1 and 12.");
        if (!_yearsByNumber.TryGetValue(bsYear, out BsYearData? data))
            throw new ArgumentOutOfRangeException(nameof(bsYear), $"BS year {bsYear} is outside supported range {MinBsYear}–{MaxBsYear}.");
        return data.MonthDays[bsMonth - 1];
    }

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
