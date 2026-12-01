using NepaliPanchanga.Enums;

namespace NepaliPanchanga.Models;

public enum ChoghadiyaQuality
{
    Good,
    Neutral,
    Avoid
}

public sealed record ChoghadiyaSlot(
    string NameEn,
    string NameNp,
    ChoghadiyaQuality Quality,
    TimeOnly Start,
    TimeOnly End,
    double StartFraction,
    double WidthFraction);

public sealed record MuhuratWindow(
    string NameEn,
    string NameNp,
    bool IsAuspicious,
    TimeOnly Start,
    TimeOnly End,
    double StartFraction,
    double WidthFraction,
    string ColorKey);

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

public sealed record DetailedChoghadiyaSlot(
    string NameEn,
    string NameNp,
    ChoghadiyaQuality Quality,
    DateTime StartLocal,
    DateTime EndLocal,
    bool IsDaytime);

public sealed record HoraSlot(
    string PlanetEn,
    string PlanetNp,
    string MeaningEn,
    ChoghadiyaQuality Quality,
    DateTime StartLocal,
    DateTime EndLocal,
    bool IsDaytime);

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
    public string FullTithiEn => $"{PakshaEn} {TithiNameEn}";
    public string FullTithiNp => $"{PakshaNp} {TithiNameNp}";
}

/// <summary>
/// Represents a Nepali public holiday, festival, or cultural observance.
/// </summary>
public sealed record HolidayInfo(
    string Id,
    NepaliDate NepaliDate,
    DateOnly GregorianDate,
    string TitleEn,
    string TitleNp,
    string DescriptionEn,
    string DescriptionNp,
    HolidayCategory Category,
    bool IsPublicHoliday,
    bool IsFestival,
    string Scope = "National");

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

/// <summary>
/// Recorded entry in the Date Converter history.
/// </summary>
public sealed record ConversionRecord(
    Guid Id,
    DateTime Timestamp,
    ConversionDirection Direction,
    string InputDisplay,
    string OutputDisplay,
    DateOnly GregorianDate,
    NepaliDate NepaliDate);

/// <summary>
/// Aggregated information for a single day displayed in calendar grids and detail inspectors.
/// </summary>
public sealed record CalendarDayInfo(
    NepaliDate NepaliDate,
    DateOnly GregorianDate,
    DayOfWeek DayOfWeek,
    bool IsCurrentMonth,
    bool IsToday,
    bool IsSelected,
    PanchangaInfo Panchanga,
    IReadOnlyList<HolidayInfo> Holidays,
    IReadOnlyList<CalendarEvent> Events)
{
    public bool IsPublicHoliday => Holidays.Any(h => h.IsPublicHoliday);
    public bool IsFestival => Holidays.Any(h => h.IsFestival);
    public bool HasHolidayOrFestival => Holidays.Count > 0;
    public bool HasEvents => Events.Count > 0;
    public bool IsSaturday => DayOfWeek == DayOfWeek.Saturday;
    public bool IsSunday => DayOfWeek == DayOfWeek.Sunday;
}
