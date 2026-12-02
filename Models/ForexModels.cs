using System.Globalization;
using System.Text.Json.Serialization;

namespace NepaliPanchanga.Models;

/// <summary>Represents ForexApiResponse.</summary>
public sealed class ForexApiResponse
{
    /// <summary>Gets or sets Status.</summary>
    [JsonPropertyName("status")]
    public ForexStatus? Status { get; set; }

    /// <summary>Gets or sets Errors.</summary>
    [JsonPropertyName("errors")]
    public ForexErrors? Errors { get; set; }

    /// <summary>Gets or sets Params.</summary>
    [JsonPropertyName("params")]
    public ForexParameters? Params { get; set; }

    /// <summary>Gets or sets Data.</summary>
    [JsonPropertyName("data")]
    public ForexData? Data { get; set; }

    /// <summary>Gets or sets Pagination.</summary>
    [JsonPropertyName("pagination")]
    public ForexPagination? Pagination { get; set; }
}

/// <summary>Represents ForexStatus.</summary>
public sealed class ForexStatus
{
    /// <summary>Gets or sets Code.</summary>
    [JsonPropertyName("code")]
    public int Code { get; set; }
}

/// <summary>Represents ForexErrors.</summary>
public sealed class ForexErrors
{
    /// <summary>Gets or sets property.</summary>
    [JsonPropertyName("validation")]
    public Dictionary<string, string[]>? Validation { get; set; }
}

/// <summary>Represents ForexParameters.</summary>
public sealed class ForexParameters
{
    /// <summary>Gets or sets Date.</summary>
    [JsonPropertyName("date")]
    public string? Date { get; set; }

    /// <summary>Gets or sets From.</summary>
    [JsonPropertyName("from")]
    public string? From { get; set; }

    /// <summary>Gets or sets To.</summary>
    [JsonPropertyName("to")]
    public string? To { get; set; }

    /// <summary>Gets or sets PostType.</summary>
    [JsonPropertyName("post_type")]
    public string? PostType { get; set; }

    /// <summary>Gets or sets PerPage.</summary>
    [JsonPropertyName("per_page")]
    public string? PerPage { get; set; }

    /// <summary>Gets or sets Page.</summary>
    [JsonPropertyName("page")]
    public string? Page { get; set; }

    /// <summary>Gets or sets Slug.</summary>
    [JsonPropertyName("slug")]
    public string? Slug { get; set; }

    /// <summary>Gets or sets Q.</summary>
    [JsonPropertyName("q")]
    public string? Q { get; set; }
}

/// <summary>Represents ForexData.</summary>
public sealed class ForexData
{
    /// <summary>Gets or sets Payload.</summary>
    [JsonPropertyName("payload")]
    public List<ForexRateRecord>? Payload { get; set; }
}

/// <summary>Represents ForexRateRecord.</summary>
public sealed class ForexRateRecord
{
    /// <summary>Gets or sets Date.</summary>
    [JsonPropertyName("date")]
    public string Date { get; set; } = string.Empty;

    /// <summary>Gets or sets PublishedOn.</summary>
    [JsonPropertyName("published_on")]
    public string? PublishedOn { get; set; }

    /// <summary>Gets or sets ModifiedOn.</summary>
    [JsonPropertyName("modified_on")]
    public string? ModifiedOn { get; set; }

    /// <summary>Gets or sets Rates.</summary>
    [JsonPropertyName("rates")]
    public List<ForexRateItem>? Rates { get; set; }
}

/// <summary>Represents ForexRateItem.</summary>
public sealed class ForexRateItem
{
    /// <summary>Gets or sets Currency.</summary>
    [JsonPropertyName("currency")]
    public ForexCurrency? Currency { get; set; }

    /// <summary>Gets or sets Buy.</summary>
    [JsonPropertyName("buy")]
    public string? Buy { get; set; }

    /// <summary>Gets or sets Sell.</summary>
    [JsonPropertyName("sell")]
    public string? Sell { get; set; }

    /// <summary>Gets the parsed buying rate as a decimal, or <see langword="null"/> if unparseable.</summary>
    [JsonIgnore]
    public decimal? BuyValue => TryParseRate(Buy);

    /// <summary>Gets the parsed selling rate as a decimal, or <see langword="null"/> if unparseable.</summary>
    [JsonIgnore]
    public decimal? SellValue => TryParseRate(Sell);

    /// <summary>Represents decimal.</summary>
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

/// <summary>Represents ForexCurrency.</summary>
public sealed class ForexCurrency
{
    /// <summary>Gets or sets Unit.</summary>
    [JsonPropertyName("unit")]
    public int Unit { get; set; }

    /// <summary>Gets or sets Name.</summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets Iso3.</summary>
    [JsonPropertyName("iso3")]
    public string Iso3 { get; set; } = string.Empty;
}

/// <summary>Represents ForexPagination.</summary>
public sealed class ForexPagination
{
    /// <summary>Gets or sets Page.</summary>
    [JsonPropertyName("page")]
    public int? Page { get; set; }

    /// <summary>Gets or sets Pages.</summary>
    [JsonPropertyName("pages")]
    public int? Pages { get; set; }

    /// <summary>Gets or sets PerPage.</summary>
    [JsonPropertyName("per_page")]
    public int? PerPage { get; set; }

    /// <summary>Gets or sets Total.</summary>
    [JsonPropertyName("total")]
    public int? Total { get; set; }

    /// <summary>Gets or sets Links.</summary>
    [JsonPropertyName("links")]
    public ForexPaginationLinks? Links { get; set; }
}

/// <summary>Represents ForexPaginationLinks.</summary>
public sealed class ForexPaginationLinks
{
    /// <summary>Gets or sets Prev.</summary>
    [JsonPropertyName("prev")]
    public string? Prev { get; set; }

    /// <summary>Gets or sets Next.</summary>
    [JsonPropertyName("next")]
    public string? Next { get; set; }
}

/// <summary>Represents ForexExportFormat.</summary>
public enum ForexExportFormat
{
    /// <summary>Comma-separated values (CSV) format.</summary>
    Csv,
    /// <summary>JavaScript Object Notation (JSON) format.</summary>
    Json,
    /// <summary>Extensible Markup Language (XML) format.</summary>
    Xml
}

/// <summary>Represents ForexQueryResult.</summary>
public sealed class ForexQueryResult
{
    /// <summary>Gets or sets IsSuccess.</summary>
    public bool IsSuccess { get; init; }
    /// <summary>Gets or sets IsFromCache.</summary>
    public bool IsFromCache { get; init; }
    /// <summary>Gets or sets IsStale.</summary>
    public bool IsStale { get; init; }
    /// <summary>Gets or sets ErrorMessage.</summary>
    public string? ErrorMessage { get; init; }
    /// <summary>Gets or sets ValidationErrors.</summary>
    public IReadOnlyList<string> ValidationErrors { get; init; } = [];
    /// <summary>Gets or sets Records.</summary>
    public IReadOnlyList<ForexRateRecord> Records { get; init; } = [];
    /// <summary>Gets or sets Pagination.</summary>
    public ForexPagination? Pagination { get; init; }
    /// <summary>Gets or sets RetrievedAtUtc.</summary>
    public DateTimeOffset? RetrievedAtUtc { get; init; }

    /// <summary>Represents ForexQueryResult.</summary>
    public static ForexQueryResult Failure(string errorMessage, IReadOnlyList<string>? validationErrors = null) =>
        new()
        {
            IsSuccess = false,
            ErrorMessage = errorMessage,
            ValidationErrors = validationErrors ?? []
        };
}
