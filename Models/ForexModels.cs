using System.Globalization;
using System.Text.Json.Serialization;

namespace NepaliPanchanga.Models;

public sealed class ForexApiResponse
{
    [JsonPropertyName("status")]
    public ForexStatus? Status { get; set; }

    [JsonPropertyName("errors")]
    public ForexErrors? Errors { get; set; }

    [JsonPropertyName("params")]
    public ForexParameters? Params { get; set; }

    [JsonPropertyName("data")]
    public ForexData? Data { get; set; }

    [JsonPropertyName("pagination")]
    public ForexPagination? Pagination { get; set; }
}

public sealed class ForexStatus
{
    [JsonPropertyName("code")]
    public int Code { get; set; }
}

public sealed class ForexErrors
{
    [JsonPropertyName("validation")]
    public Dictionary<string, string[]>? Validation { get; set; }
}

public sealed class ForexParameters
{
    [JsonPropertyName("date")]
    public string? Date { get; set; }

    [JsonPropertyName("from")]
    public string? From { get; set; }

    [JsonPropertyName("to")]
    public string? To { get; set; }

    [JsonPropertyName("post_type")]
    public string? PostType { get; set; }

    [JsonPropertyName("per_page")]
    public string? PerPage { get; set; }

    [JsonPropertyName("page")]
    public string? Page { get; set; }

    [JsonPropertyName("slug")]
    public string? Slug { get; set; }

    [JsonPropertyName("q")]
    public string? Q { get; set; }
}

public sealed class ForexData
{
    [JsonPropertyName("payload")]
    public List<ForexRateRecord>? Payload { get; set; }
}

public sealed class ForexRateRecord
{
    [JsonPropertyName("date")]
    public string Date { get; set; } = string.Empty;

    [JsonPropertyName("published_on")]
    public string? PublishedOn { get; set; }

    [JsonPropertyName("modified_on")]
    public string? ModifiedOn { get; set; }

    [JsonPropertyName("rates")]
    public List<ForexRateItem>? Rates { get; set; }
}

public sealed class ForexRateItem
{
    [JsonPropertyName("currency")]
    public ForexCurrency? Currency { get; set; }

    [JsonPropertyName("buy")]
    public string? Buy { get; set; }

    [JsonPropertyName("sell")]
    public string? Sell { get; set; }

    [JsonIgnore]
    public decimal? BuyValue => TryParseRate(Buy);

    [JsonIgnore]
    public decimal? SellValue => TryParseRate(Sell);

    public static decimal? TryParseRate(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return null;
        }

        return decimal.TryParse(raw.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value)
            ? value
            : null;
    }
}

public sealed class ForexCurrency
{
    [JsonPropertyName("unit")]
    public int Unit { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("iso3")]
    public string Iso3 { get; set; } = string.Empty;
}

public sealed class ForexPagination
{
    [JsonPropertyName("page")]
    public int? Page { get; set; }

    [JsonPropertyName("pages")]
    public int? Pages { get; set; }

    [JsonPropertyName("per_page")]
    public int? PerPage { get; set; }

    [JsonPropertyName("total")]
    public int? Total { get; set; }

    [JsonPropertyName("links")]
    public ForexPaginationLinks? Links { get; set; }
}

public sealed class ForexPaginationLinks
{
    [JsonPropertyName("prev")]
    public string? Prev { get; set; }

    [JsonPropertyName("next")]
    public string? Next { get; set; }
}

public enum ForexExportFormat
{
    Csv,
    Json,
    Xml
}

public sealed class ForexQueryResult
{
    public bool IsSuccess { get; init; }
    public bool IsFromCache { get; init; }
    public bool IsStale { get; init; }
    public string? ErrorMessage { get; init; }
    public IReadOnlyList<string> ValidationErrors { get; init; } = [];
    public IReadOnlyList<ForexRateRecord> Records { get; init; } = [];
    public ForexPagination? Pagination { get; init; }
    public DateTimeOffset? RetrievedAtUtc { get; init; }

    public static ForexQueryResult Failure(string errorMessage, IReadOnlyList<string>? validationErrors = null) =>
        new()
        {
            IsSuccess = false,
            ErrorMessage = errorMessage,
            ValidationErrors = validationErrors ?? []
        };
}
