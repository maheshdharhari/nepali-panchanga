using NepaliPanchanga.Enums;

namespace NepaliPanchanga.Models;

/// <summary>
/// Observer location and calculation preferences for <see cref="Calendar.AstronomicalPanchangaService"/>.
/// </summary>
public sealed class AppSettings
{
    /// <summary>Gets or sets the display name of the observer location.</summary>
    public string LocationName { get; set; } = "Kathmandu, Nepal";

    /// <summary>Gets or sets the observer latitude in decimal degrees (positive North).</summary>
    public double ObserverLatitude { get; set; } = 27.7172;

    /// <summary>Gets or sets the observer longitude in decimal degrees (positive East).</summary>
    public double ObserverLongitude { get; set; } = 85.3240;

    /// <summary>Gets or sets the observer elevation above sea level in meters.</summary>
    public double ObserverElevationMeters { get; set; } = 1400.0;

    /// <summary>Gets or sets the Windows or IANA time zone identifier.</summary>
    public string ObserverTimeZoneId { get; set; } = "Nepal Standard Time";

    /// <summary>Gets or sets the fallback UTC offset in hours.</summary>
    public double ObserverTimeZoneOffsetHours { get; set; } = 5.75;

    /// <summary>Gets or sets the astronomical ephemeris model used for Panchanga calculations.</summary>
    public PanchangaCalculationSystem CalculationSystem { get; set; } = PanchangaCalculationSystem.ModernDrikLahiri;
}
