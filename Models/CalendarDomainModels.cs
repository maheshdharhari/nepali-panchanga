using NepaliPanchanga.Enums;

namespace NepaliPanchanga.Models;

/// <summary>Traditional auspiciousness classification for Choghadiya and Hora time slots.</summary>
public enum ChoghadiyaQuality
{
    /// <summary>Auspicious / favorable period.</summary>
    Good,
    /// <summary>Neutral / moderate period.</summary>
    Neutral,
    /// <summary>Inauspicious / period to avoid for new undertakings.</summary>
    Avoid
}

/// <summary>Represents a single Choghadiya time slot within a day.</summary>
/// <param name="NameEn">English name of the Choghadiya (e.g., <c>Amrit</c>, <c>Shubh</c>).</param>
/// <param name="NameNp">Nepali Devanagari name of the Choghadiya.</param>
/// <param name="Quality">Auspiciousness classification.</param>
/// <param name="Start">Local start time of the slot.</param>
/// <param name="End">Local end time of the slot.</param>
/// <param name="StartFraction">Normalized start position (0.0–1.0) within the daytime span.</param>
/// <param name="WidthFraction">Normalized duration (0.0–1.0) within the daytime span.</param>
public sealed record ChoghadiyaSlot(
    string NameEn,
    string NameNp,
    ChoghadiyaQuality Quality,
    TimeOnly Start,
    TimeOnly End,
    double StartFraction,
    double WidthFraction);

/// <summary>Represents an auspicious or inauspicious Muhurta / Kalam window within a day.</summary>
/// <param name="NameEn">English name (e.g., <c>Abhijit Muhurta</c>, <c>Rahu Kalam</c>).</param>
/// <param name="NameNp">Nepali Devanagari name.</param>
/// <param name="IsAuspicious"><see langword="true"/> for auspicious muhurtas; <see langword="false"/> for inauspicious periods.</param>
/// <param name="Start">Local start time.</param>
/// <param name="End">Local end time.</param>
/// <param name="StartFraction">Normalized start position (0.0–1.0) within the day.</param>
/// <param name="WidthFraction">Normalized duration (0.0–1.0) within the day.</param>
/// <param name="ColorKey">UI color key hint for rendering.</param>
public sealed record MuhuratWindow(
    string NameEn,
    string NameNp,
    bool IsAuspicious,
    TimeOnly Start,
    TimeOnly End,
    double StartFraction,
    double WidthFraction,
    string ColorKey);

/// <summary>Represents a single Panchanga element transition window (Tithi, Nakshatra, Yoga, or Karana) during a solar day.</summary>
/// <param name="NameEn">English name of the element.</param>
/// <param name="NameNp">Nepali Devanagari name of the element.</param>
/// <param name="PakshaEn">English Paksha name (applicable to Tithi; empty otherwise).</param>
/// <param name="PakshaNp">Nepali Paksha name (applicable to Tithi; empty otherwise).</param>
/// <param name="StartLocal">Local start date and time of this window.</param>
/// <param name="EndLocal">Local end date and time of this window.</param>
/// <param name="IndexNumber">1-based index of the element.</param>
/// <param name="IsUdaya"><see langword="true"/> if this element is active at sunrise (Udaya).</param>
/// <param name="IsBhadra"><see langword="true"/> if this window corresponds to Vishti/Bhadra Karana.</param>
public sealed record PanchangaTransitionWindow(
    string NameEn,
    string NameNp,
    string PakshaEn,
    string PakshaNp,
    DateTime StartLocal,
    DateTime EndLocal,
    int IndexNumber,
    bool IsUdaya,
    bool IsBhadra = false);

/// <summary>Represents a daytime or nighttime Choghadiya slot with full local <see cref="DateTime"/> bounds.</summary>
/// <param name="NameEn">English name of the Choghadiya.</param>
/// <param name="NameNp">Nepali Devanagari name of the Choghadiya.</param>
/// <param name="Quality">Auspiciousness classification.</param>
/// <param name="StartLocal">Local start date and time.</param>
/// <param name="EndLocal">Local end date and time.</param>
/// <param name="IsDaytime"><see langword="true"/> for daytime slots (Sunrise to Sunset); <see langword="false"/> for nighttime.</param>
public sealed record DetailedChoghadiyaSlot(
    string NameEn,
    string NameNp,
    ChoghadiyaQuality Quality,
    DateTime StartLocal,
    DateTime EndLocal,
    bool IsDaytime);

/// <summary>Represents one of the 24 planetary Horas in a solar day.</summary>
/// <param name="PlanetEn">English name of the ruling planet (e.g., <c>Sun</c>, <c>Jupiter</c>).</param>
/// <param name="PlanetNp">Nepali Devanagari name of the ruling planet.</param>
/// <param name="MeaningEn">Traditional brief meaning/activity guidance.</param>
/// <param name="Quality">Auspiciousness classification.</param>
/// <param name="StartLocal">Local start date and time.</param>
/// <param name="EndLocal">Local end date and time.</param>
/// <param name="IsDaytime"><see langword="true"/> for daytime Horas; <see langword="false"/> for nighttime.</param>
public sealed record HoraSlot(
    string PlanetEn,
    string PlanetNp,
    string MeaningEn,
    ChoghadiyaQuality Quality,
    DateTime StartLocal,
    DateTime EndLocal,
    bool IsDaytime);

/// <summary>Represents a Rising Sign (Lagna / Ascendant) transit window during a solar day.</summary>
/// <param name="SignEn">English zodiac sign name (e.g., <c>Mesha</c>, <c>Vrishabha</c>).</param>
/// <param name="SignNp">Nepali Devanagari zodiac sign name.</param>
/// <param name="StartLocal">Local start date and time.</param>
/// <param name="EndLocal">Local end date and time.</param>
public sealed record LagnaSlot(
    string SignEn,
    string SignNp,
    DateTime StartLocal,
    DateTime EndLocal);

/// <summary>
/// Full solar-day (Sunrise to next Sunrise) Panchanga breakdown including multi-window
/// element transitions, Day/Night Choghadiya, 24 Planetary Horas, and Rising Sign (Lagna) transits.
/// </summary>
public sealed record DetailedPanchangaInfo(
    PanchangaInfo Summary,
    TimeOnly NextSunrise,
    string MoonSignShortEn,
    string MoonSignNp,
    string SunSignShortEn,
    string SunSignNp,
    IReadOnlyList<PanchangaTransitionWindow> TithiWindows,
    IReadOnlyList<PanchangaTransitionWindow> NakshatraWindows,
    IReadOnlyList<PanchangaTransitionWindow> YogaWindows,
    IReadOnlyList<PanchangaTransitionWindow> KaranaWindows,
    IReadOnlyList<DetailedChoghadiyaSlot> DayChoghadiya,
    IReadOnlyList<DetailedChoghadiyaSlot> NightChoghadiya,
    IReadOnlyList<HoraSlot> HoraSlots,
    IReadOnlyList<LagnaSlot> LagnaSlots);

/// <summary>
/// Traditional Nepali Panchanga details for a single calendar date.
/// </summary>
public sealed record PanchangaInfo(
    DateOnly GregorianDate,
    int TithiNumber,
    string TithiNameEn,
    string TithiNameNp,
    string PakshaEn,
    string PakshaNp,
    string NakshatraEn,
    string NakshatraNp,
    string YogaEn,
    string YogaNp,
    string KaranaEn,
    string KaranaNp,
    string VaraEn,
    string VaraNp,
    string MoonRashiEn,
    string MoonRashiNp,
    string RituEn,
    string RituNp,
    string AyanaEn,
    string AyanaNp,
    TimeOnly Sunrise,
    TimeOnly Sunset,
    string RahuKalam,
    string ShubhaMuhurat,
    int VikramSamvatYear,
    int NepalSambatYear,
    int SakaSamvatYear,
    string TithiEndTimeText = "",
    string NakshatraEndTimeText = "",
    string YamagandaKalam = "",
    string GulikaKalam = "",
    string ChoghadiyaSummary = "",
    bool IsPanchak = false,
    bool IsBhadra = false,
    bool IsVriddhiTithi = false,
    int? KshayaTithiNumber = null,
    TimeOnly? Moonrise = null,
    TimeOnly? Moonset = null,
    IReadOnlyList<ChoghadiyaSlot>? DayChoghadiyaSlots = null,
    IReadOnlyList<MuhuratWindow>? MuhuratWindows = null)
{
    /// <summary>Gets the combined English Paksha and Tithi name (e.g., <c>Shukla Paksha Pratipada</c>).</summary>
    public string FullTithiEn => $"{PakshaEn} {TithiNameEn}";
    /// <summary>Gets the combined Nepali Paksha and Tithi name.</summary>
    public string FullTithiNp => $"{PakshaNp} {TithiNameNp}";
}

/// <summary>
/// User-created event or reminder stored locally.
/// </summary>
public sealed record CalendarEvent(
    Guid Id,
    string Title,
    string Notes,
    DateOnly GregorianDate,
    string NepaliDateIso,
    TimeOnly? Time,
    string Category,
    string ColorHex,
    bool IsReminderEnabled,
    int ReminderMinutesBefore,
    DateTime CreatedAtUtc,
    EventRecurrenceType Recurrence = EventRecurrenceType.None,
    int? LunarTithiNumber = null,
    int? LunarBsMonth = null);
