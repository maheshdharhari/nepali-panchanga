using NepaliPanchanga.Models;

namespace NepaliPanchanga.Interfaces;

/// <summary>
/// Client and exporter for the official Nepal Rastra Bank (NRB) Foreign Exchange API v1.
/// </summary>
public interface INrbForexService
{
    Task<ForexQueryResult> GetRatesAsync(
        DateOnly from,
        DateOnly to,
        int page = 1,
        int perPage = 100,
        bool forceRefresh = false,
        CancellationToken cancellationToken = default);

    Task<ForexQueryResult> GetAllRatesInRangeAsync(
        DateOnly from,
        DateOnly to,
        bool forceRefresh = false,
        CancellationToken cancellationToken = default);

    ForexQueryResult? TryGetLastCachedResult(
        DateOnly from,
        DateOnly to,
        int page = 1,
        int perPage = 100);

    Task ExportRatesAsync(
        IReadOnlyList<ForexRateRecord> records,
        ForexExportFormat format,
        string filePath,
        CancellationToken cancellationToken = default);
}
