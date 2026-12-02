using NepaliPanchanga.Models;

namespace NepaliPanchanga.Interfaces;

/// <summary>
/// Client and exporter for the official Nepal Rastra Bank (NRB) Foreign Exchange API v1.
/// </summary>
public interface INrbForexService
{
    /// <summary>
    /// Retrieves a single page of foreign exchange rates for the specified date range.
    /// </summary>
    /// <param name="from">Inclusive start date.</param>
    /// <param name="to">Inclusive end date.</param>
    /// <param name="page">1-based page index.</param>
    /// <param name="perPage">Number of records per page.</param>
    /// <param name="forceRefresh">When <see langword="true"/>, bypasses any local cache.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="ForexQueryResult"/> containing the requested page of rates.</returns>
    Task<ForexQueryResult> GetRatesAsync(
        DateOnly from,
        DateOnly to,
        int page = 1,
        int perPage = 100,
        bool forceRefresh = false,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all pages of foreign exchange rates within the specified date range.
    /// </summary>
    /// <param name="from">Inclusive start date.</param>
    /// <param name="to">Inclusive end date.</param>
    /// <param name="forceRefresh">When <see langword="true"/>, bypasses any local cache.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="ForexQueryResult"/> containing all rates in the range.</returns>
    Task<ForexQueryResult> GetAllRatesInRangeAsync(
        DateOnly from,
        DateOnly to,
        bool forceRefresh = false,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Attempts to return the most recent cached result for the specified query parameters without network I/O.
    /// </summary>
    /// <param name="from">Inclusive start date.</param>
    /// <param name="to">Inclusive end date.</param>
    /// <param name="page">1-based page index.</param>
    /// <param name="perPage">Number of records per page.</param>
    /// <returns>The cached <see cref="ForexQueryResult"/> if available; otherwise <see langword="null"/>.</returns>
    ForexQueryResult? TryGetLastCachedResult(
        DateOnly from,
        DateOnly to,
        int page = 1,
        int perPage = 100);

    /// <summary>
    /// Exports foreign exchange rate records to a file in the specified format.
    /// </summary>
    /// <param name="records">The rate records to export.</param>
    /// <param name="format">The target export format.</param>
    /// <param name="filePath">Destination file path.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    Task ExportRatesAsync(
        IReadOnlyList<ForexRateRecord> records,
        ForexExportFormat format,
        string filePath,
        CancellationToken cancellationToken = default);
}
