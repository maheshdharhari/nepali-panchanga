using NepaliPanchanga.Constants;
using NepaliPanchanga.Enums;
using NepaliPanchanga.Interfaces;
using NepaliPanchanga.Models;

namespace NepaliPanchanga.Calendar;

/// <summary>
/// Computes Panchanga elements (Tithi, Paksha, Nakshatra, Yoga, Karana, Moon Rashi,
/// Ritu, Ayana, Sunrise/Sunset, Moonrise/Moonset, Rahu/Yamaganda/Gulika Kalam,
/// Abhijit/Brahma/Dur Muhurta, Choghadiya slots, Panchak, Bhadra, and Tithi/Nakshatra end times).
/// Position-based Panchanga values and sunrise/sunset use the configured calculation model.
/// </summary>
public sealed class AstronomicalPanchangaService : IPanchangaService
{
    private const double DefaultLatitude = 27.7172;
    private const double DefaultLongitude = 85.3240;
    private const double DefaultElevationMeters = 1400.0;
    private const double DefaultTimeZoneHours = 5.75;
    private const double DegToRad = Math.PI / 180.0;
    private const double RadToDeg = 180.0 / Math.PI;
    private const double KaliEpochJulianDay = 588465.5;
    private const double SuryaSiddhantaMahayugaDays = 1_577_917_828.0;
    private const double UjjainLongitude = 75.7684565;
    private const double SuryaSiddhantaSiderealYearDays = 365.2587565;
    private const int CacheSize = 512;

    private readonly IDateConverterService _dateConverter;
    private readonly ISettingsService? _settingsService;
    private readonly CacheEntry?[] _cache = new CacheEntry?[CacheSize];
    private readonly DetailedCacheEntry?[] _detailedCache = new DetailedCacheEntry?[64];

    // 1-based segment (of 8 daytime segments) indexed by DayOfWeek (Sun=0 .. Sat=6)
    private static readonly int[] RahuKalamSegments = [8, 2, 7, 5, 6, 4, 3];
    private static readonly int[] YamagandaSegments = [5, 4, 3, 2, 1, 7, 6];
    private static readonly int[] GulikaSegments = [7, 6, 5, 4, 3, 2, 1];

    // Daytime Dur Muhurta 1-based indices (out of 15 daytime muhurtas from Sunrise to Sunset)
    private static readonly int[][] DurMuhurtaIndicesByDow =
    [
        [14],      // Sun
        [9, 12],   // Mon
        [4],       // Tue
        [8],       // Wed
        [6, 12],   // Thu
        [4, 9],    // Fri
        [1, 2]     // Sat
    ];

    // Daytime Choghadiya cycle order (0..6): Udveg, Char, Labh, Amrit, Kaal, Shubh, Rog
    private static readonly (string En, string Np, ChoghadiyaQuality Quality)[] ChoghadiyaCycle =
    [
        ("Udveg", "उद्वेग", ChoghadiyaQuality.Avoid),
        ("Char", "चर", ChoghadiyaQuality.Neutral),
        ("Labh", "लाभ", ChoghadiyaQuality.Good),
        ("Amrit", "अमृत", ChoghadiyaQuality.Good),
        ("Kaal", "काल", ChoghadiyaQuality.Avoid),
        ("Shubh", "शुभ", ChoghadiyaQuality.Good),
        ("Rog", "रोग", ChoghadiyaQuality.Avoid)
    ];

    private static readonly int[] DayChoghadiyaStart = [0, 3, 6, 2, 5, 1, 4];
    private static readonly int[] NightChoghadiyaStart = [5, 1, 4, 0, 3, 6, 2];
    // Chaldean order start index per weekday (Sun=0..Sat=6) in CalendarConstants.HorasEn [Sun, Venus, Mercury, Moon, Saturn, Jupiter, Mars]
    private static readonly int[] HoraStartByDow = [0, 3, 6, 2, 5, 1, 4];

    /// <summary>
    /// Initializes a new <see cref="AstronomicalPanchangaService"/> with a date converter and optional settings service.
    /// </summary>
    /// <param name="dateConverter">The Bikram Sambat ↔ Gregorian date converter.</param>
    /// <param name="settingsService">
    /// Optional settings service providing observer coordinates, elevation, time zone, and calculation system.
    /// When <see langword="null"/>, defaults to Kathmandu, Nepal (27.7172° N, 85.3240° E, 1400 m, NST +05:45)
    /// and <see cref="PanchangaCalculationSystem.ModernDrikLahiri"/>.
    /// </param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="dateConverter"/> is <see langword="null"/>.</exception>
    public AstronomicalPanchangaService(IDateConverterService dateConverter, ISettingsService? settingsService = null)
    {
        _dateConverter = dateConverter ?? throw new ArgumentNullException(nameof(dateConverter));
        _settingsService = settingsService;
    }

    /// <summary>
    /// Computes daily Panchanga elements for the specified Gregorian date.
    /// </summary>
    /// <param name="gregorianDate">The Gregorian date for which to compute Panchanga.</param>
    /// <param name="knownNepaliDate">Optional pre-converted Bikram Sambat date to avoid redundant conversion.</param>
    /// <returns>A <see cref="PanchangaInfo"/> record containing the daily Panchanga summary.</returns>
    public PanchangaInfo GetPanchanga(DateOnly gregorianDate, NepaliDate? knownNepaliDate = null)
    {
        ObserverSpec observer = ResolveObserver(gregorianDate);
        int slot = gregorianDate.DayNumber & (CacheSize - 1);
        CacheEntry? cached = Volatile.Read(ref _cache[slot]);
        if (cached is not null && cached.Date == gregorianDate && cached.Observer == observer)
        {
            return cached.Value;
        }

        NepaliDate bsDate = knownNepaliDate ??
            (_dateConverter.TryConvertAdToBs(gregorianDate, out NepaliDate converted, out _)
                ? converted
                : new NepaliDate(gregorianDate.Year + 57, gregorianDate.Month, gregorianDate.Day));

        (TimeOnly sunrise, TimeOnly sunset, double solarNoonHours) = ComputeSunriseSunset(gregorianDate, observer);
        (TimeOnly? moonrise, TimeOnly? moonset) = ComputeMoonriseMoonset(gregorianDate, observer);

        double sunriseLocalHours = sunrise.Hour + (sunrise.Minute / 60.0) + (sunrise.Second / 3600.0);
        double sunriseUtHours = sunriseLocalHours - observer.TimeZoneHours;
        double jd = ToJulianDay(gregorianDate, sunriseUtHours);

        SolarLunarState state = EvaluateAtJd(jd, observer.CalculationSystem);
        double elongation = state.Elongation;
        int tithiIndex = Math.Clamp((int)Math.Floor(elongation / 12.0), 0, 29);

        bool isShukla = tithiIndex < 15;
        string pakshaEn = isShukla ? "Shukla Paksha" : "Krishna Paksha";
        string pakshaNp = isShukla ? "शुक्ल पक्ष" : "कृष्ण पक्ष";

        const double nakshatraSpan = 360.0 / 27.0;
        int nakshatraIndex = Math.Clamp((int)Math.Floor(state.SiderealMoon / nakshatraSpan), 0, 26);
        int yogaIndex = Math.Clamp((int)Math.Floor(NormalizeDeg(state.SiderealMoon + state.SiderealSun) / nakshatraSpan), 0, 26);

        int halfTithiIndex = Math.Clamp((int)Math.Floor(elongation / 6.0), 0, 59);
        int karanaIndex = halfTithiIndex switch
        {
            0 => 10, // Kimstughna
            >= 1 and <= 56 => (halfTithiIndex - 1) % 7,
            57 => 7, // Shakuni
            58 => 8, // Chatushpada
            _ => 9   // Naga
        };

        int rashiIndex = Math.Clamp((int)Math.Floor(state.SiderealMoon / 30.0), 0, 11);
        int rituIndex = Math.Clamp((bsDate.Month - 1) / 2, 0, 5);

        bool isUttarayana = state.SunLon >= 270.0 || state.SunLon < 90.0;
        string ayanaEn = isUttarayana ? "Uttarayana (Northward)" : "Dakshinayana (Southward)";
        string ayanaNp = isUttarayana ? "उत्तरायण" : "दक्षिणायन";

        int dow = (int)gregorianDate.DayOfWeek;
        (TimeOnly rahuStart, TimeOnly rahuEnd) = ComputeDaySegment(sunrise, sunset, RahuKalamSegments[dow]);
        (TimeOnly yamaStart, TimeOnly yamaEnd) = ComputeDaySegment(sunrise, sunset, YamagandaSegments[dow]);
        (TimeOnly gulikaStart, TimeOnly gulikaEnd) = ComputeDaySegment(sunrise, sunset, GulikaSegments[dow]);
        (TimeOnly abhijitStart, TimeOnly abhijitEnd) = ComputeAbhijitMuhurat(sunrise, sunset, solarNoonHours);

        string rahuKalam = $"{RoundToMinute(rahuStart):HH:mm} – {RoundToMinute(rahuEnd):HH:mm}";
        string yamagandaKalam = $"{RoundToMinute(yamaStart):HH:mm} – {RoundToMinute(yamaEnd):HH:mm}";
        string gulikaKalam = $"{RoundToMinute(gulikaStart):HH:mm} – {RoundToMinute(gulikaEnd):HH:mm}";
        string abhijit = $"{RoundToMinute(abhijitStart):HH:mm} – {RoundToMinute(abhijitEnd):HH:mm}";

        IReadOnlyList<ChoghadiyaSlot> choghadiyaSlots = BuildChoghadiyaSlots(sunrise, sunset, dow);
        string choghadiyaSummary = string.Join(" · ",
            choghadiyaSlots
                .Where(c => c.Quality == ChoghadiyaQuality.Good)
                .Select(c => $"{c.NameEn} {c.Start:HH:mm}–{c.End:HH:mm}"));

        // Brahma Muhurta: 2 Vedic muhurtas (96 min) before Sunrise ending 1 muhurta (48 min) before Sunrise
        TimeOnly brahmaStart = sunrise.AddMinutes(-96);
        TimeOnly brahmaEnd = sunrise.AddMinutes(-48);

        // Build structured Muhurat & Kaal windows
        var muhuratWindows = new List<MuhuratWindow>(8)
        {
            ToMuhuratWindow("Rahu kaal", "राहु काल", false, rahuStart, rahuEnd, sunrise, sunset, "Rahu"),
            ToMuhuratWindow("Yamaganda", "यमगण्ड", false, yamaStart, yamaEnd, sunrise, sunset, "Yamaganda"),
            ToMuhuratWindow("Gulika kaal", "गुलिक काल", false, gulikaStart, gulikaEnd, sunrise, sunset, "Gulika"),
            ToMuhuratWindow("Abhijit muhurta", "अभिजित् मुहूर्त", true, abhijitStart, abhijitEnd, sunrise, sunset, "Abhijit"),
            new("Brahma muhurta", "ब्रह्म मुहूर्त", true, brahmaStart, brahmaEnd, 0.0, 0.0, "Brahma")
        };

        double dayMuhurtaMin = (sunset - sunrise).TotalMinutes / 15.0;
        foreach (int idx in DurMuhurtaIndicesByDow[dow])
        {
            TimeOnly durStart = sunrise.AddMinutes((idx - 1) * dayMuhurtaMin);
            TimeOnly durEnd = sunrise.AddMinutes(idx * dayMuhurtaMin);
            muhuratWindows.Add(ToMuhuratWindow("Dur muhurta", "दुर्मुहूर्त", false, durStart, durEnd, sunrise, sunset, "Dur"));
        }

        // Panchak & Bhadra
        bool isPanchak = state.SiderealMoon >= (293.0 + (1.0 / 3.0));
        bool isBhadra = karanaIndex == 6;

        // Transition end times & Kshaya/Vriddhi detection
        string tithiEndText = FormatEndTime(
            FindBoundaryJd(jd, (tithiIndex + 1) * 12.0, s => s.Elongation, observer.CalculationSystem),
            gregorianDate,
            observer.TimeZoneHours);

        string nakshatraEndText = FormatEndTime(
            FindBoundaryJd(jd, (nakshatraIndex + 1) * nakshatraSpan, s => s.SiderealMoon, observer.CalculationSystem),
            gregorianDate,
            observer.TimeZoneHours);

        DateOnly tomorrow = gregorianDate.AddDays(1);
        (TimeOnly tmrSunrise, _, _) = ComputeSunriseSunset(tomorrow, observer);
        double tmrJd = ToJulianDay(tomorrow, (tmrSunrise.Hour + (tmrSunrise.Minute / 60.0) + (tmrSunrise.Second / 3600.0)) - observer.TimeZoneHours);
        int tmrTithiIndex = Math.Clamp((int)Math.Floor(EvaluateAtJd(tmrJd, observer.CalculationSystem).Elongation / 12.0), 0, 29);

        bool isVriddhi = tmrTithiIndex == tithiIndex;
        int? kshayaTithiNumber = ((tmrTithiIndex - tithiIndex + 30) % 30) == 2
            ? ((tithiIndex + 1) % 30) + 1
            : null;

        int vikramSamvat = bsDate.Year;
        int sakaSamvat = (bsDate.Month == 12 && bsDate.Day >= 5 && tithiIndex < 15)
            ? bsDate.Year - 134
            : bsDate.Year - 135;
        int nepalSambat = (bsDate.Month >= 8 || (bsDate.Month == 7 && bsDate.Day >= 5 && tithiIndex < 15))
            ? bsDate.Year - 936
            : bsDate.Year - 937;

        var result = new PanchangaInfo(
            gregorianDate,
            tithiIndex + 1,
            CalendarConstants.TithisEn[tithiIndex],
            CalendarConstants.TithisNp[tithiIndex],
            pakshaEn,
            pakshaNp,
            CalendarConstants.NakshatrasEn[nakshatraIndex],
            CalendarConstants.NakshatrasNp[nakshatraIndex],
            CalendarConstants.YogasEn[yogaIndex],
            CalendarConstants.YogasNp[yogaIndex],
            CalendarConstants.KaranasEn[karanaIndex],
            CalendarConstants.KaranasNp[karanaIndex],
            CalendarConstants.WeekdaysFullEn[dow],
            CalendarConstants.WeekdaysFullNp[dow],
            CalendarConstants.RashisEn[rashiIndex],
            CalendarConstants.RashisNp[rashiIndex],
            CalendarConstants.RitusEn[rituIndex],
            CalendarConstants.RitusNp[rituIndex],
            ayanaEn,
            ayanaNp,
            sunrise,
            sunset,
            rahuKalam,
            abhijit,
            vikramSamvat,
            nepalSambat,
            sakaSamvat,
            tithiEndText,
            nakshatraEndText,
            yamagandaKalam,
            gulikaKalam,
            choghadiyaSummary,
            isPanchak,
            isBhadra,
            isVriddhi,
            kshayaTithiNumber,
            moonrise,
            moonset,
            choghadiyaSlots,
            muhuratWindows);

        Volatile.Write(ref _cache[slot], new CacheEntry(gregorianDate, observer, result));
        return result;
    }

    /// <summary>
    /// Computes the full solar-day (Sunrise to next Sunrise) Panchanga breakdown including transition windows,
    /// Day/Night Choghadiya, 24 Planetary Horas, and Lagna transits.
    /// </summary>
    /// <param name="gregorianDate">The Gregorian date for which to compute detailed Panchanga.</param>
    /// <param name="knownNepaliDate">Optional pre-converted Bikram Sambat date to avoid redundant conversion.</param>
    /// <returns>A <see cref="DetailedPanchangaInfo"/> record containing the complete solar-day breakdown.</returns>
    public DetailedPanchangaInfo GetDetailedPanchanga(DateOnly gregorianDate, NepaliDate? knownNepaliDate = null)
    {
        ObserverSpec observer = ResolveObserver(gregorianDate);
        int detailedSlot = gregorianDate.DayNumber & 63;
        DetailedCacheEntry? cached = Volatile.Read(ref _detailedCache[detailedSlot]);
        if (cached is not null && cached.Date == gregorianDate && cached.Observer == observer)
        {
            return cached.Value;
        }

        PanchangaInfo summary = GetPanchanga(gregorianDate, knownNepaliDate);
        DateOnly tomorrow = gregorianDate.AddDays(1);
        (TimeOnly tmrSunrise, _, _) = ComputeSunriseSunset(tomorrow, observer);

        double sunriseHours = summary.Sunrise.Hour + (summary.Sunrise.Minute / 60.0) + (summary.Sunrise.Second / 3600.0);
        double tmrSunriseHours = tmrSunrise.Hour + (tmrSunrise.Minute / 60.0) + (tmrSunrise.Second / 3600.0);
        double dayStartJd = ToJulianDay(gregorianDate, sunriseHours - observer.TimeZoneHours);
        double dayEndJd = ToJulianDay(tomorrow, tmrSunriseHours - observer.TimeZoneHours);

        SolarLunarState sunriseState = EvaluateAtJd(dayStartJd, observer.CalculationSystem);
        int moonSignIdx = Math.Clamp((int)Math.Floor(sunriseState.SiderealMoon / 30.0), 0, 11);
        int sunSignIdx = Math.Clamp((int)Math.Floor(sunriseState.SiderealSun / 30.0), 0, 11);

        const double nakSpan = 360.0 / 27.0;

        List<PanchangaTransitionWindow> tithiWindows = BuildAngleWindows(
            dayStartJd, dayEndJd, gregorianDate, observer.TimeZoneHours,
            totalSteps: 30, stepDeg: 12.0, lookBackDays: 1.6, stepHours: 2.0,
            jd => EvaluateAtJd(jd, observer.CalculationSystem).Elongation,
            (idx, st, en, isUdaya) =>
            {
                bool shukla = idx < 15;
                string pakshaEn = shukla ? "Shukla Paksha" : "Krishna Paksha";
                string pakshaNp = shukla ? "शुक्ल पक्ष" : "कृष्ण पक्ष";
                return new PanchangaTransitionWindow(
                    $"{(shukla ? "Shukla" : "Krishna")} {CalendarConstants.TithisEn[idx]}",
                    CalendarConstants.TithisNp[idx],
                    pakshaEn,
                    pakshaNp,
                    st, en, idx + 1, isUdaya);
            });

        List<PanchangaTransitionWindow> nakshatraWindows = BuildAngleWindows(
            dayStartJd, dayEndJd, gregorianDate, observer.TimeZoneHours,
            totalSteps: 27, stepDeg: nakSpan, lookBackDays: 1.6, stepHours: 2.0,
            jd => EvaluateAtJd(jd, observer.CalculationSystem).SiderealMoon,
            (idx, st, en, isUdaya) => new PanchangaTransitionWindow(
                CalendarConstants.NakshatrasEn[idx],
                CalendarConstants.NakshatrasNp[idx],
                string.Empty, string.Empty,
                st, en, idx + 1, isUdaya));

        List<PanchangaTransitionWindow> yogaWindows = BuildAngleWindows(
            dayStartJd, dayEndJd, gregorianDate, observer.TimeZoneHours,
            totalSteps: 27, stepDeg: nakSpan, lookBackDays: 1.6, stepHours: 2.0,
            jd =>
            {
                SolarLunarState state = EvaluateAtJd(jd, observer.CalculationSystem);
                return NormalizeDeg(state.SiderealMoon + state.SiderealSun);
            },
            (idx, st, en, isUdaya) => new PanchangaTransitionWindow(
                CalendarConstants.YogasEn[idx],
                CalendarConstants.YogasNp[idx],
                string.Empty, string.Empty,
                st, en, idx + 1, isUdaya));

        List<PanchangaTransitionWindow> karanaWindows = BuildAngleWindows(
            dayStartJd, dayEndJd, gregorianDate, observer.TimeZoneHours,
            totalSteps: 60, stepDeg: 6.0, lookBackDays: 1.2, stepHours: 1.5,
            jd => EvaluateAtJd(jd, observer.CalculationSystem).Elongation,
            (halfIdx, st, en, isUdaya) =>
            {
                int kIdx = MapHalfTithiToKarana(halfIdx);
                bool bhadra = kIdx == 6;
                return new PanchangaTransitionWindow(
                    bhadra ? "Vishti (Bhadra)" : CalendarConstants.KaranasEn[kIdx],
                    CalendarConstants.KaranasNp[kIdx],
                    string.Empty, string.Empty,
                    st, en, kIdx + 1, isUdaya, bhadra);
            });

        DateTime sunriseDt = gregorianDate.ToDateTime(RoundToMinute(summary.Sunrise));
        DateTime sunsetDt = gregorianDate.ToDateTime(RoundToMinute(summary.Sunset));
        DateTime nextSunriseDt = tomorrow.ToDateTime(RoundToMinute(tmrSunrise));
        int dow = (int)gregorianDate.DayOfWeek;

        List<DetailedChoghadiyaSlot> dayChoghadiya = BuildDetailedChoghadiya(sunriseDt, sunsetDt, DayChoghadiyaStart[dow], step: 1, isDaytime: true);
        List<DetailedChoghadiyaSlot> nightChoghadiya = BuildDetailedChoghadiya(sunsetDt, nextSunriseDt, NightChoghadiyaStart[dow], step: 5, isDaytime: false);
        List<HoraSlot> horas = BuildHoras(sunriseDt, sunsetDt, nextSunriseDt, dow);
        List<LagnaSlot> lagnas = BuildLagnaSlots(dayStartJd, dayEndJd, gregorianDate, observer);

        var detailed = new DetailedPanchangaInfo(
            summary,
            tmrSunrise,
            CalendarConstants.RashisShortEn[moonSignIdx],
            CalendarConstants.RashisNp[moonSignIdx],
            CalendarConstants.RashisShortEn[sunSignIdx],
            CalendarConstants.RashisNp[sunSignIdx],
            tithiWindows,
            nakshatraWindows,
            yogaWindows,
            karanaWindows,
            dayChoghadiya,
            nightChoghadiya,
            horas,
            lagnas);

        Volatile.Write(ref _detailedCache[detailedSlot], new DetailedCacheEntry(gregorianDate, observer, detailed));
        return detailed;
    }

    private ObserverSpec ResolveObserver(DateOnly date)
    {
        if (_settingsService is null)
        {
            return new ObserverSpec(
                DefaultLatitude,
                DefaultLongitude,
                DefaultElevationMeters,
                DefaultTimeZoneHours,
                PanchangaCalculationSystem.ModernDrikLahiri);
        }

        AppSettings s = _settingsService.Current;
        double offsetHours = s.ObserverTimeZoneOffsetHours;
        if (!string.IsNullOrWhiteSpace(s.ObserverTimeZoneId))
        {
            try
            {
                TimeZoneInfo tz = TimeZoneInfo.FindSystemTimeZoneById(s.ObserverTimeZoneId);
                DateTime utcRef = date.ToDateTime(new TimeOnly(12, 0), DateTimeKind.Utc);
                offsetHours = tz.GetUtcOffset(utcRef).TotalHours;
            }
            catch
            {
                // Fall back to stored numeric offset if OS lacks the timezone ID.
            }
        }

        return new ObserverSpec(
            s.ObserverLatitude,
            s.ObserverLongitude,
            Math.Max(0, s.ObserverElevationMeters),
            offsetHours,
            Enum.IsDefined(s.CalculationSystem)
                ? s.CalculationSystem
                : PanchangaCalculationSystem.ModernDrikLahiri);
    }

    private readonly record struct ObserverSpec(
        double Latitude,
        double Longitude,
        double ElevationMeters,
        double TimeZoneHours,
        PanchangaCalculationSystem CalculationSystem);

    private sealed record CacheEntry(DateOnly Date, ObserverSpec Observer, PanchangaInfo Value);

    private sealed record DetailedCacheEntry(DateOnly Date, ObserverSpec Observer, DetailedPanchangaInfo Value);

    private readonly record struct SolarLunarState(double SunLon, double MoonLon, double SiderealSun, double SiderealMoon, double Elongation);

    private static int MapHalfTithiToKarana(int halfTithiIndex) => halfTithiIndex switch
    {
        0 => 10, // Kimstughna
        >= 1 and <= 56 => (halfTithiIndex - 1) % 7,
        57 => 7, // Shakuni
        58 => 8, // Chatushpada
        _ => 9   // Naga
    };

    private static List<PanchangaTransitionWindow> BuildAngleWindows(
        double dayStartJd,
        double dayEndJd,
        DateOnly baseDate,
        double tzHours,
        int totalSteps,
        double stepDeg,
        double lookBackDays,
        double stepHours,
        Func<double, double> angleAtJd,
        Func<int, DateTime, DateTime, bool, PanchangaTransitionWindow> factory)
    {
        var list = new List<PanchangaTransitionWindow>(4);
        double angleAtSunrise = NormalizeDeg(angleAtJd(dayStartJd));
        int idx = Math.Clamp((int)Math.Floor(angleAtSunrise / stepDeg), 0, totalSteps - 1);

        double? prevBoundary = FindBoundaryInRange(
            dayStartJd - lookBackDays,
            dayStartJd,
            idx * stepDeg,
            stepHours,
            angleAtJd,
            reverse: true);
        double curStartJd = prevBoundary ?? (dayStartJd - lookBackDays);

        for (int guard = 0; guard < 12; guard++)
        {
            double nextTargetDeg = ((idx + 1) % totalSteps) * stepDeg;
            double? nextBoundary = FindBoundaryInRange(
                Math.Max(curStartJd + 0.001, dayStartJd - 0.01),
                dayEndJd + lookBackDays,
                nextTargetDeg,
                stepHours,
                angleAtJd,
                reverse: false);
            double curEndJd = nextBoundary ?? (curStartJd + 1.0);

            DateTime stLocal = JdToRoundedLocalDateTime(curStartJd, baseDate, tzHours);
            DateTime enLocal = JdToRoundedLocalDateTime(curEndJd, baseDate, tzHours);
            list.Add(factory(idx, stLocal, enLocal, guard == 0));

            if (curEndJd >= dayEndJd - 0.0005)
            {
                break;
            }

            idx = (idx + 1) % totalSteps;
            curStartJd = curEndJd;
        }

        return list;
    }

    private static List<LagnaSlot> BuildLagnaSlots(
        double dayStartJd,
        double dayEndJd,
        DateOnly baseDate,
        ObserverSpec observer)
    {
        var list = new List<LagnaSlot>(14);
        Func<double, double> ascAtJd = jd => EvaluateSiderealAscendantDeg(jd, observer);

        int idx = Math.Clamp((int)Math.Floor(ascAtJd(dayStartJd) / 30.0), 0, 11);
        double curStartJd = dayStartJd;

        for (int guard = 0; guard < 16; guard++)
        {
            double nextTargetDeg = ((idx + 1) % 12) * 30.0;
            double? nextBoundary = FindBoundaryInRange(
                curStartJd + 0.0005,
                Math.Min(dayEndJd, curStartJd + 0.25),
                nextTargetDeg,
                stepHours: 0.25,
                ascAtJd,
                reverse: false);

            double curEndJd = nextBoundary.HasValue && nextBoundary.Value <= dayEndJd
                ? nextBoundary.Value
                : dayEndJd;

            DateTime stLocal = JdToRoundedLocalDateTime(curStartJd, baseDate, observer.TimeZoneHours);
            DateTime enLocal = JdToRoundedLocalDateTime(curEndJd, baseDate, observer.TimeZoneHours);
            if (enLocal > stLocal)
            {
                list.Add(new LagnaSlot(
                    CalendarConstants.RashisShortEn[idx],
                    CalendarConstants.RashisNp[idx],
                    stLocal,
                    enLocal));
            }

            if (curEndJd >= dayEndJd - 0.0005)
            {
                break;
            }

            idx = (idx + 1) % 12;
            curStartJd = curEndJd;
        }

        return list;
    }

    private static double? FindBoundaryInRange(
        double rangeStartJd,
        double rangeEndJd,
        double targetDeg,
        double stepHours,
        Func<double, double> angleAtJd,
        bool reverse)
    {
        double stepDays = Math.Max(0.005, stepHours / 24.0);
        int count = Math.Max(2, (int)Math.Ceiling((rangeEndJd - rangeStartJd) / stepDays));
        double normalizedTarget = NormalizeDeg(targetDeg);

        if (reverse)
        {
            double hiJd = rangeEndJd;
            double hiDiff = SignedAngleDelta(angleAtJd(hiJd), normalizedTarget);
            for (int i = 1; i <= count; i++)
            {
                double loJd = Math.Max(rangeStartJd, rangeEndJd - (i * stepDays));
                double loDiff = SignedAngleDelta(angleAtJd(loJd), normalizedTarget);
                if (loDiff <= 0 && hiDiff >= 0 && (hiDiff - loDiff) < 90.0)
                {
                    return BisectBoundary(loJd, hiJd, normalizedTarget, angleAtJd);
                }
                hiJd = loJd;
                hiDiff = loDiff;
            }
        }
        else
        {
            double loJd = rangeStartJd;
            double loDiff = SignedAngleDelta(angleAtJd(loJd), normalizedTarget);
            for (int i = 1; i <= count; i++)
            {
                double hiJd = Math.Min(rangeEndJd, rangeStartJd + (i * stepDays));
                double hiDiff = SignedAngleDelta(angleAtJd(hiJd), normalizedTarget);
                if (loDiff <= 0 && hiDiff >= 0 && (hiDiff - loDiff) < 90.0)
                {
                    return BisectBoundary(loJd, hiJd, normalizedTarget, angleAtJd);
                }
                loJd = hiJd;
                loDiff = hiDiff;
            }
        }

        return null;
    }

    private static double BisectBoundary(double loJd, double hiJd, double normalizedTarget, Func<double, double> angleAtJd)
    {
        for (int i = 0; i < 14; i++)
        {
            double mid = 0.5 * (loJd + hiJd);
            double midDiff = SignedAngleDelta(angleAtJd(mid), normalizedTarget);
            if (midDiff < 0) loJd = mid;
            else hiJd = mid;
        }
        return 0.5 * (loJd + hiJd);
    }

    private static DateTime JdToRoundedLocalDateTime(double jd, DateOnly baseDate, double tzHours)
    {
        double baseMidnightJd = ToJulianDay(baseDate, -tzHours);
        long totalMinutes = (long)Math.Round((jd - baseMidnightJd) * 1440.0);
        return baseDate.ToDateTime(TimeOnly.MinValue).AddMinutes(totalMinutes);
    }

    private static double EvaluateSiderealAscendantDeg(double jd, ObserverSpec observer)
    {
        double t = (jd - 2451545.0) / 36525.0;
        double omega = (125.04 - (1934.136 * t)) * DegToRad;
        double meanObliq = 23.0 + ((26.0 + ((21.448 - t * (46.8150 + t * (0.00059 - t * 0.001813))) / 60.0)) / 60.0);
        double eps = (meanObliq + (0.00256 * Math.Cos(omega))) * DegToRad;

        double gmstDeg = NormalizeDeg(
            280.46061837
            + (360.98564736629 * (jd - 2451545.0))
            + (0.000387933 * t * t)
            - ((t * t * t) / 38710000.0));
        double theta = NormalizeDeg(gmstDeg + observer.Longitude) * DegToRad;
        double phi = observer.Latitude * DegToRad;

        double y = Math.Cos(theta);
        double x = -((Math.Sin(theta) * Math.Cos(eps)) + (Math.Tan(phi) * Math.Sin(eps)));
        double tropAsc = NormalizeDeg(Math.Atan2(y, x) * RadToDeg);
        double ayanamsa = GetAyanamsa(jd, observer.CalculationSystem);
        return NormalizeDeg(tropAsc - ayanamsa);
    }

    private static List<DetailedChoghadiyaSlot> BuildDetailedChoghadiya(
        DateTime spanStart,
        DateTime spanEnd,
        int startIdx,
        int step,
        bool isDaytime)
    {
        double segMin = Math.Max(1.0, (spanEnd - spanStart).TotalMinutes) / 8.0;
        var list = new List<DetailedChoghadiyaSlot>(8);
        for (int s = 0; s < 8; s++)
        {
            (string en, string np, ChoghadiyaQuality quality) = ChoghadiyaCycle[(startIdx + (s * step)) % 7];
            DateTime st = spanStart.AddMinutes(Math.Round(segMin * s));
            DateTime enDt = spanStart.AddMinutes(Math.Round(segMin * (s + 1)));
            list.Add(new DetailedChoghadiyaSlot(en, np, quality, st, enDt, isDaytime));
        }
        return list;
    }

    private static List<HoraSlot> BuildHoras(
        DateTime sunriseDt,
        DateTime sunsetDt,
        DateTime nextSunriseDt,
        int dow)
    {
        var list = new List<HoraSlot>(24);
        int startPlanet = HoraStartByDow[dow];
        double dayHoraMin = Math.Max(1.0, (sunsetDt - sunriseDt).TotalMinutes) / 12.0;
        double nightHoraMin = Math.Max(1.0, (nextSunriseDt - sunsetDt).TotalMinutes) / 12.0;

        for (int h = 0; h < 24; h++)
        {
            int pIdx = (startPlanet + h) % 7;
            bool isDay = h < 12;
            DateTime st = isDay
                ? sunriseDt.AddMinutes(Math.Round(dayHoraMin * h))
                : sunsetDt.AddMinutes(Math.Round(nightHoraMin * (h - 12)));
            DateTime en = isDay
                ? sunriseDt.AddMinutes(Math.Round(dayHoraMin * (h + 1)))
                : sunsetDt.AddMinutes(Math.Round(nightHoraMin * (h - 11)));

            // Benefic (Jupiter/Venus/Mercury/Moon) = Good, Sun = Neutral, Malefic (Saturn/Mars) = Avoid
            ChoghadiyaQuality quality = pIdx switch
            {
                1 or 2 or 3 or 5 => ChoghadiyaQuality.Good,
                0 => ChoghadiyaQuality.Neutral,
                _ => ChoghadiyaQuality.Avoid
            };

            list.Add(new HoraSlot(
                CalendarConstants.HorasEn[pIdx],
                CalendarConstants.HorasNp[pIdx],
                CalendarConstants.HoraMeaningEn[pIdx],
                quality,
                st,
                en,
                isDay));
        }

        return list;
    }

    private static SolarLunarState EvaluateAtJd(double jd, PanchangaCalculationSystem calculationSystem)
    {
        if (calculationSystem == PanchangaCalculationSystem.NepaliOfficialSuryaSiddhanta)
        {
            // Nepali official Panchangs (Nepal Panchanga Nirnayak Samiti / Bija-corrected Surya Siddhanta)
            // align solar/lunar positions with modern ephemeris at UT while using the traditional 54"/yr ayanamsa.
            double tUt = (jd - 2451545.0) / 36525.0;
            double sLon = ComputeApparentSunLongitude(tUt);
            double mLon = ComputeMoonLongitude(tUt);
            double ssAyanamsa = GetAyanamsa(jd, calculationSystem);
            return new SolarLunarState(
                sLon,
                mLon,
                NormalizeDeg(sLon - ssAyanamsa),
                NormalizeDeg(mLon - ssAyanamsa),
                NormalizeDeg(mLon - sLon));
        }

        // Modern Drik/Lahiri mode converts Universal Time (UT) to Terrestrial Time (TT) using Delta-T
        // before evaluating Julian centuries since J2000.0 (JD 2451545.0).
        double jdTt = jd + (EstimateDeltaTSeconds(jd) / 86400.0);
        double t = (jdTt - 2451545.0) / 36525.0;
        double sunLon = ComputeApparentSunLongitude(t);
        double moonLon = ComputeMoonLongitude(t);
        // Subtract the Lahiri ayanamsa from tropical longitudes to obtain nirayana (sidereal) longitudes in degrees.
        double ayanamsa = GetAyanamsa(jdTt, calculationSystem);
        double siderealSun = NormalizeDeg(sunLon - ayanamsa);
        double siderealMoon = NormalizeDeg(moonLon - ayanamsa);
        double elongation = NormalizeDeg(moonLon - sunLon);
        return new SolarLunarState(sunLon, moonLon, siderealSun, siderealMoon, elongation);
    }

    private static double GetAyanamsa(double jd, PanchangaCalculationSystem calculationSystem)
    {
        if (calculationSystem == PanchangaCalculationSystem.NepaliOfficialSuryaSiddhanta)
        {
            // Traditional Surya Siddhanta precession rate calibrated to Bija-corrected epoch
            return 23.857092 + (0.0142 * ((jd - 2451545.0) / 365.25));
        }

        double t = (jd - 2451545.0) / 36525.0;
        double omega = (125.04 - (1934.136 * t)) * DegToRad;
        double deltaPsiDeg = -0.00478 * Math.Sin(omega);
        return 23.857092 + (0.0139697 * ((jd - 2451545.0) / 365.25)) + deltaPsiDeg;
    }

    private static double EstimateDeltaTSeconds(double jd)
    {
        // Espenak & Meeus polynomial approximation for TT - UT (seconds) around 2005-2050+
        double year = 2000.0 + ((jd - 2451545.0) / 365.25);
        if (year >= 2005.0 && year <= 2050.0)
        {
            double t = year - 2000.0;
            return 62.92 + (0.32217 * t) + (0.005589 * t * t);
        }
        double u = (year - 1820.0) / 100.0;
        return -20.0 + (32.0 * u * u);
    }

    private static double ComputeMandaEquation(double meanLongitude, double apogeeLongitude, double peripheryDegrees)
    {
        double anomaly = NormalizeDeg(meanLongitude - apogeeLongitude) * DegToRad;
        double equationSine = (peripheryDegrees / 360.0) * Math.Sin(anomaly);
        return Math.Asin(Math.Clamp(equationSine, -1.0, 1.0)) * RadToDeg;
    }

    private static double? FindBoundaryJd(
        double startJd,
        double targetDeg,
        Func<SolarLunarState, double> selector,
        PanchangaCalculationSystem calculationSystem)
    {
        double normalizedTarget = NormalizeDeg(targetDeg);
        double v0 = selector(EvaluateAtJd(startJd, calculationSystem));
        double lo = startJd;
        double hi = startJd + 1.5;

        double prevDiff = SignedAngleDelta(v0, normalizedTarget);
        for (int step = 1; step <= 18; step++)
        {
            double probeJd = startJd + (step * (1.5 / 18.0));
            double curVal = selector(EvaluateAtJd(probeJd, calculationSystem));
            double curDiff = SignedAngleDelta(curVal, normalizedTarget);
            if (prevDiff <= 0 && curDiff >= 0 && (curDiff - prevDiff) < 60.0)
            {
                lo = startJd + ((step - 1) * (1.5 / 18.0));
                hi = probeJd;
                for (int i = 0; i < 12; i++)
                {
                    double mid = 0.5 * (lo + hi);
                    double midDiff = SignedAngleDelta(selector(EvaluateAtJd(mid, calculationSystem)), normalizedTarget);
                    if (midDiff < 0) lo = mid;
                    else hi = mid;
                }
                return 0.5 * (lo + hi);
            }
            prevDiff = curDiff;
        }
        return null;
    }

    private static double SignedAngleDelta(double valueDeg, double targetDeg)
    {
        double d = NormalizeDeg(valueDeg - targetDeg);
        return d > 180.0 ? d - 360.0 : d;
    }

    private static string FormatEndTime(double? boundaryJd, DateOnly baseDate, double tzHours)
    {
        if (boundaryJd is not double jd) return string.Empty;
        DateTime local = JdToRoundedLocalDateTime(jd, baseDate, tzHours);
        int dayOffset = (DateOnly.FromDateTime(local).DayNumber - baseDate.DayNumber);
        if (dayOffset < 0 || dayOffset > 1) return string.Empty;

        var time = TimeOnly.FromDateTime(local);
        return dayOffset == 0
            ? $"Ends {time:HH:mm}"
            : $"Ends next day {time:HH:mm}";
    }

    private static (TimeOnly? Moonrise, TimeOnly? Moonset) ComputeMoonriseMoonset(DateOnly date, ObserverSpec observer)
    {
        // Standard geocentric moonrise/moonset altitude threshold (+0.125 deg accounts for parallax, refraction, semidiameter)
        const double targetAlt = 0.125;
        double midnightUtHours = -observer.TimeZoneHours;
        double baseJd = ToJulianDay(date, midnightUtHours);

        TimeOnly? rise = null;
        TimeOnly? set = null;

        double prevAlt = ComputeMoonAltitudeDeg(baseJd, observer);
        const int steps = 48; // 30-minute resolution
        for (int i = 1; i <= steps; i++)
        {
            double loJd = baseJd + ((i - 1) / (double)steps);
            double hiJd = baseJd + (i / (double)steps);
            double curAlt = ComputeMoonAltitudeDeg(hiJd, observer);

            if (prevAlt < targetAlt && curAlt >= targetAlt && rise is null)
            {
                double exactJd = RefineMoonCrossing(loJd, hiJd, targetAlt, observer, rising: true);
                rise = JdOffsetToLocalTime(exactJd - baseJd);
            }
            else if (prevAlt >= targetAlt && curAlt < targetAlt && set is null)
            {
                double exactJd = RefineMoonCrossing(loJd, hiJd, targetAlt, observer, rising: false);
                set = JdOffsetToLocalTime(exactJd - baseJd);
            }

            prevAlt = curAlt;
        }

        return (rise, set);
    }

    private static double RefineMoonCrossing(double loJd, double hiJd, double targetAlt, ObserverSpec observer, bool rising)
    {
        for (int iter = 0; iter < 10; iter++)
        {
            double mid = 0.5 * (loJd + hiJd);
            double alt = ComputeMoonAltitudeDeg(mid, observer);
            if (rising)
            {
                if (alt < targetAlt) loJd = mid;
                else hiJd = mid;
            }
            else
            {
                if (alt >= targetAlt) loJd = mid;
                else hiJd = mid;
            }
        }
        return 0.5 * (loJd + hiJd);
    }

    private static TimeOnly JdOffsetToLocalTime(double dayFraction)
    {
        int minutes = Math.Clamp((int)Math.Round(dayFraction * 1440.0), 0, 1439);
        return new TimeOnly(minutes / 60, minutes % 60);
    }

    private static double ComputeMoonAltitudeDeg(double jd, ObserverSpec observer)
    {
        double jdTt = jd + (EstimateDeltaTSeconds(jd) / 86400.0);
        double t = (jdTt - 2451545.0) / 36525.0;
        (double lonDeg, double latDeg) = ComputeMoonEcliptic(t);

        double omega = (125.04 - (1934.136 * t)) * DegToRad;
        double meanObliq = 23.0 + ((26.0 + ((21.448 - t * (46.8150 + t * (0.00059 - t * 0.001813))) / 60.0)) / 60.0);
        double eps = (meanObliq + (0.00256 * Math.Cos(omega))) * DegToRad;

        double lon = lonDeg * DegToRad;
        double lat = latDeg * DegToRad;

        double sinDec = (Math.Sin(lat) * Math.Cos(eps)) + (Math.Cos(lat) * Math.Sin(eps) * Math.Sin(lon));
        double dec = Math.Asin(Math.Clamp(sinDec, -1.0, 1.0));

        double y = (Math.Sin(lon) * Math.Cos(eps)) - (Math.Tan(lat) * Math.Sin(eps));
        double x = Math.Cos(lon);
        double raRad = Math.Atan2(y, x);

        double gmstDeg = NormalizeDeg(
            280.46061837
            + (360.98564736629 * (jd - 2451545.0))
            + (0.000387933 * t * t)
            - ((t * t * t) / 38710000.0));
        double lstRad = NormalizeDeg(gmstDeg + observer.Longitude) * DegToRad;
        double ha = lstRad - raRad;

        double obsLatRad = observer.Latitude * DegToRad;
        double sinAlt = (Math.Sin(obsLatRad) * Math.Sin(dec)) + (Math.Cos(obsLatRad) * Math.Cos(dec) * Math.Cos(ha));
        return Math.Asin(Math.Clamp(sinAlt, -1.0, 1.0)) * RadToDeg;
    }

    private static double ToJulianDay(DateOnly date, double utHours)
    {
        // Meeus Julian Day algorithm: treat January and February as months 13 and 14 of the preceding year
        // so that leap-day adjustments fall cleanly at the end of the calculation year.
        int y = date.Year;
        int m = date.Month;
        if (m <= 2)
        {
            y -= 1;
            m += 12;
        }
        // Gregorian calendar century leap-year correction (B).
        int a = y / 100;
        int b = 2 - a + (a / 4);
        double dayFraction = date.Day + (utHours / 24.0);
        return Math.Floor(365.25 * (y + 4716)) + Math.Floor(30.6001 * (m + 1)) + dayFraction + b - 1524.5;
    }

    private static double ComputeApparentSunLongitude(double t)
    {
        double l0 = NormalizeDeg(280.46646 + (36000.76983 * t) + (0.0003032 * t * t));
        double m = NormalizeDeg(357.52911 + (35999.05029 * t) - (0.0001537 * t * t)) * DegToRad;
        double c = ((1.914602 - (0.004817 * t) - (0.000014 * t * t)) * Math.Sin(m))
                 + ((0.019993 - (0.000101 * t)) * Math.Sin(2 * m))
                 + (0.000289 * Math.Sin(3 * m));
        double trueLon = l0 + c;
        double omega = (125.04 - (1934.136 * t)) * DegToRad;
        return NormalizeDeg(trueLon - 0.00569 - (0.00478 * Math.Sin(omega)));
    }

    private static double ComputeMoonLongitude(double t) => ComputeMoonEcliptic(t).LongitudeDeg;

    private static (double LongitudeDeg, double LatitudeDeg) ComputeMoonEcliptic(double t)
    {
        double t2 = t * t;
        double t3 = t2 * t;
        double t4 = t3 * t;

        double lp = NormalizeDeg(218.3164477 + (481267.88123421 * t) - (0.0015786 * t2) + (t3 / 538841.0) - (t4 / 65194000.0));
        double d = NormalizeDeg(297.8501921 + (445267.1114034 * t) - (0.0018819 * t2) + (t3 / 545868.0) - (t4 / 113065000.0)) * DegToRad;
        double m = NormalizeDeg(357.5291092 + (35999.0502909 * t) - (0.0001536 * t2) + (t3 / 24490000.0)) * DegToRad;
        double mp = NormalizeDeg(134.9633964 + (477198.8675055 * t) + (0.0087414 * t2) + (t3 / 69699.0) - (t4 / 14712000.0)) * DegToRad;
        double f = NormalizeDeg(93.2720950 + (483202.0175233 * t) - (0.0036539 * t2) - (t3 / 3526000.0) + (t4 / 863310000.0)) * DegToRad;

        double a1 = NormalizeDeg(119.75 + (131.849 * t)) * DegToRad;
        double a2 = NormalizeDeg(53.09 + (479264.290 * t)) * DegToRad;
        double a3 = NormalizeDeg(313.45 + (481266.484 * t)) * DegToRad;
        double e = 1.0 - (0.002516 * t) - (0.0000074 * t2);

        double sigmaL =
            (6288774.0 * Math.Sin(mp)) +
            (1274027.0 * Math.Sin((2 * d) - mp)) +
            (658314.0 * Math.Sin(2 * d)) +
            (213618.0 * Math.Sin(2 * mp)) -
            (185116.0 * e * Math.Sin(m)) -
            (114332.0 * Math.Sin(2 * f)) +
            (58793.0 * Math.Sin((2 * d) - (2 * mp))) +
            (57066.0 * e * Math.Sin((2 * d) - m - mp)) +
            (53322.0 * Math.Sin((2 * d) + mp)) +
            (45758.0 * e * Math.Sin((2 * d) - m)) -
            (40923.0 * e * Math.Sin(m - mp)) -
            (34720.0 * Math.Sin(d)) -
            (30383.0 * e * Math.Sin(m + mp)) +
            (15327.0 * Math.Sin((2 * d) - (2 * f))) -
            (12528.0 * Math.Sin(mp + (2 * f))) +
            (10980.0 * Math.Sin(mp - (2 * f))) +
            (10675.0 * Math.Sin((4 * d) - mp)) +
            (10034.0 * Math.Sin(3 * mp)) +
            (8548.0 * Math.Sin((4 * d) - (2 * mp))) -
            (7888.0 * e * Math.Sin((2 * d) + m - mp)) -
            (6766.0 * e * Math.Sin((2 * d) + m)) -
            (5163.0 * Math.Sin(d - mp)) +
            (4987.0 * e * Math.Sin(d + m)) +
            (4036.0 * e * Math.Sin((2 * d) - m + mp)) +
            (3994.0 * Math.Sin((2 * d) + (2 * mp))) +
            (3861.0 * Math.Sin(4 * d)) +
            (3665.0 * Math.Sin((2 * d) - (3 * mp))) -
            (2689.0 * e * Math.Sin(m - (2 * mp))) -
            (2602.0 * Math.Sin((2 * d) - mp + (2 * f))) +
            (2390.0 * e * Math.Sin((2 * d) - m - (2 * mp))) +
            (3958.0 * Math.Sin(a1)) +
            (1962.0 * Math.Sin((lp * DegToRad) - f)) +
            (318.0 * Math.Sin(a2));

        double sigmaB =
            (5128122.0 * Math.Sin(f)) +
            (280602.0 * Math.Sin(mp + f)) +
            (277693.0 * Math.Sin(mp - f)) +
            (173237.0 * Math.Sin((2 * d) - f)) +
            (55413.0 * Math.Sin((2 * d) - mp + f)) +
            (46271.0 * Math.Sin((2 * d) - mp - f)) +
            (32573.0 * Math.Sin((2 * d) + f)) +
            (17198.0 * Math.Sin((2 * mp) + f)) +
            (9266.0 * Math.Sin((2 * d) + mp - f)) +
            (8822.0 * Math.Sin((2 * mp) - f)) +
            (8216.0 * e * Math.Sin((2 * d) - m - f)) -
            (2235.0 * Math.Sin((lp * DegToRad) + f)) +
            (382.0 * Math.Sin(a3)) +
            (175.0 * Math.Sin(a1 - f)) +
            (175.0 * Math.Sin(a1 + f));

        double omega = (125.04 - (1934.136 * t)) * DegToRad;
        double deltaPsiDeg = -0.00478 * Math.Sin(omega);
        return (NormalizeDeg(lp + (sigmaL / 1_000_000.0) + deltaPsiDeg), sigmaB / 1_000_000.0);
    }

    private static (TimeOnly Sunrise, TimeOnly Sunset, double SolarNoonHours) ComputeSunriseSunset(DateOnly date, ObserverSpec observer)
    {
        if (observer.CalculationSystem == PanchangaCalculationSystem.NepaliOfficialSuryaSiddhanta)
        {
            return ComputeSuryaSiddhantaSunriseSunset(date, observer);
        }

        double jd = ToJulianDay(date, 12.0 - observer.TimeZoneHours);
        double t = (jd - 2451545.0) / 36525.0;

        double l0 = NormalizeDeg(280.46646 + (36000.76983 * t) + (0.0003032 * t * t));
        double m = NormalizeDeg(357.52911 + (35999.05029 * t) - (0.0001537 * t * t)) * DegToRad;
        double ecc = 0.016708634 - (0.000042037 * t) - (0.0000001267 * t * t);

        double c = ((1.914602 - (0.004817 * t) - (0.000014 * t * t)) * Math.Sin(m))
                 + ((0.019993 - (0.000101 * t)) * Math.Sin(2 * m))
                 + (0.000289 * Math.Sin(3 * m));

        double sunTrueLon = l0 + c;
        double omega = (125.04 - (1934.136 * t)) * DegToRad;
        double sunAppLon = (sunTrueLon - 0.00569 - (0.00478 * Math.Sin(omega))) * DegToRad;

        double meanObliq = 23.0 + ((26.0 + ((21.448 - t * (46.8150 + t * (0.00059 - t * 0.001813))) / 60.0)) / 60.0);
        double obliqCorr = (meanObliq + (0.00256 * Math.Cos(omega))) * DegToRad;

        double declin = Math.Asin(Math.Sin(obliqCorr) * Math.Sin(sunAppLon));
        double y = Math.Pow(Math.Tan(obliqCorr / 2.0), 2);
        double l0Rad = l0 * DegToRad;
        double eqTimeMinutes = 4.0 * RadToDeg * (
            (y * Math.Sin(2 * l0Rad))
            - (2 * ecc * Math.Sin(m))
            + (4 * ecc * y * Math.Sin(m) * Math.Cos(2 * l0Rad))
            - (0.5 * y * y * Math.Sin(4 * l0Rad))
            - (1.25 * ecc * ecc * Math.Sin(2 * m)));

        double latRad = observer.Latitude * DegToRad;
        const double zenithDeg = 90.833;
        double cosHa = (Math.Cos(zenithDeg * DegToRad) / (Math.Cos(latRad) * Math.Cos(declin)))
                     - (Math.Tan(latRad) * Math.Tan(declin));
        cosHa = Math.Clamp(cosHa, -1.0, 1.0);
        double haDeg = Math.Acos(cosHa) * RadToDeg;

        double solarNoonMinutes = 720.0 - (4.0 * observer.Longitude) - eqTimeMinutes + (observer.TimeZoneHours * 60.0);
        double sunriseMinutes = solarNoonMinutes - (4.0 * haDeg);
        double sunsetMinutes = solarNoonMinutes + (4.0 * haDeg);

        return (
            TimeOnly.FromTimeSpan(TimeSpan.FromMinutes(Math.Clamp(sunriseMinutes, 0, 1439))),
            TimeOnly.FromTimeSpan(TimeSpan.FromMinutes(Math.Clamp(sunsetMinutes, 0, 1439))),
            solarNoonMinutes / 60.0);
    }

    private static (TimeOnly Sunrise, TimeOnly Sunset, double SolarNoonHours) ComputeSuryaSiddhantaSunriseSunset(
        DateOnly date,
        ObserverSpec observer)
    {
        double jd = ToJulianDay(date, 12.0 - observer.TimeZoneHours);
        SolarLunarState state = EvaluateAtJd(jd, PanchangaCalculationSystem.NepaliOfficialSuryaSiddhanta);
        double sunLongitudeRad = state.SunLon * DegToRad;
        double t = (jd - 2451545.0) / 36525.0;
        double obliquityRad = (23.439291 - (0.0130042 * t)) * DegToRad;
        double declination = Math.Asin(Math.Sin(obliquityRad) * Math.Sin(sunLongitudeRad));
        double rightAscension = NormalizeDeg(Math.Atan2(
            Math.Cos(obliquityRad) * Math.Sin(sunLongitudeRad),
            Math.Cos(sunLongitudeRad)) * RadToDeg);

        double meanSiderealSun = NormalizeDeg(256.6094 + ((jd - 2451545.0) * (360.0 / 365.256363)));
        double meanTropicalSun = NormalizeDeg(
            meanSiderealSun + GetAyanamsa(jd, PanchangaCalculationSystem.NepaliOfficialSuryaSiddhanta));
        double equationOfTimeMinutes = 4.0 * SignedAngleDelta(meanTropicalSun, rightAscension);

        double latitudeRad = observer.Latitude * DegToRad;
        const double zenithDeg = 90.833;
        double cosHourAngle = (Math.Cos(zenithDeg * DegToRad) / (Math.Cos(latitudeRad) * Math.Cos(declination)))
                            - (Math.Tan(latitudeRad) * Math.Tan(declination));
        double hourAngleDeg = Math.Acos(Math.Clamp(cosHourAngle, -1.0, 1.0)) * RadToDeg;

        double solarNoonMinutes = 720.0 - (4.0 * observer.Longitude) - equationOfTimeMinutes + (observer.TimeZoneHours * 60.0);
        double sunriseMinutes = solarNoonMinutes - (4.0 * hourAngleDeg);
        double sunsetMinutes = solarNoonMinutes + (4.0 * hourAngleDeg);
        return (
            TimeOnly.FromTimeSpan(TimeSpan.FromMinutes(Math.Clamp(sunriseMinutes, 0, 1439))),
            TimeOnly.FromTimeSpan(TimeSpan.FromMinutes(Math.Clamp(sunsetMinutes, 0, 1439))),
            solarNoonMinutes / 60.0);
    }

    private static (TimeOnly Start, TimeOnly End) ComputeDaySegment(TimeOnly sunrise, TimeOnly sunset, int segment)
    {
        double segmentMinutes = (sunset - sunrise).TotalMinutes / 8.0;
        return (
            sunrise.AddMinutes(segmentMinutes * (segment - 1)),
            sunrise.AddMinutes(segmentMinutes * segment));
    }

    private static (TimeOnly Start, TimeOnly End) ComputeAbhijitMuhurat(TimeOnly sunrise, TimeOnly sunset, double solarNoonHours)
    {
        double clamped = Math.Clamp(solarNoonHours, 1.0, 23.0);
        var noon = TimeOnly.FromTimeSpan(TimeSpan.FromHours(clamped));
        double halfMuhurtaMin = Math.Max(15.0, (sunset - sunrise).TotalMinutes / 30.0);
        return (noon.AddMinutes(-halfMuhurtaMin), noon.AddMinutes(halfMuhurtaMin));
    }

    private static IReadOnlyList<ChoghadiyaSlot> BuildChoghadiyaSlots(TimeOnly sunrise, TimeOnly sunset, int dow)
    {
        double segmentMinutes = (sunset - sunrise).TotalMinutes / 8.0;
        int startIdx = DayChoghadiyaStart[dow];
        var slots = new ChoghadiyaSlot[8];
        for (int s = 0; s < 8; s++)
        {
            (string en, string np, ChoghadiyaQuality quality) = ChoghadiyaCycle[(startIdx + s) % 7];
            TimeOnly st = sunrise.AddMinutes(segmentMinutes * s);
            TimeOnly enTime = sunrise.AddMinutes(segmentMinutes * (s + 1));
            slots[s] = new ChoghadiyaSlot(en, np, quality, st, enTime, s / 8.0, 1.0 / 8.0);
        }
        return slots;
    }

    private static MuhuratWindow ToMuhuratWindow(
        string nameEn,
        string nameNp,
        bool isAuspicious,
        TimeOnly start,
        TimeOnly end,
        TimeOnly sunrise,
        TimeOnly sunset,
        string colorKey)
    {
        double daySpan = Math.Max(1.0, (sunset - sunrise).TotalMinutes);
        double startFrac = Math.Clamp((start - sunrise).TotalMinutes / daySpan, 0.0, 1.0);
        double endFrac = Math.Clamp((end - sunrise).TotalMinutes / daySpan, 0.0, 1.0);
        return new MuhuratWindow(nameEn, nameNp, isAuspicious, start, end, startFrac, Math.Max(0.0, endFrac - startFrac), colorKey);
    }

    private static TimeOnly RoundToMinute(TimeOnly time)
    {
        TimeOnly rounded = time.Second >= 30 ? time.AddMinutes(1) : time;
        return new TimeOnly(rounded.Hour, rounded.Minute);
    }

    private static double NormalizeDeg(double deg)
    {
        double r = deg % 360.0;
        return r < 0 ? r + 360.0 : r;
    }
}
