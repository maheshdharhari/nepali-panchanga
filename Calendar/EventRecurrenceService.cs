using NepaliPanchanga.Enums;
using NepaliPanchanga.Interfaces;
using NepaliPanchanga.Models;

namespace NepaliPanchanga.Calendar;

/// <summary>
/// Evaluates and expands Bikram Sambat, Gregorian, and lunar-Tithi recurring events.
/// </summary>
public sealed class EventRecurrenceService : IEventRecurrenceService
{
    private readonly IDateConverterService _dateConverter;
    private readonly IPanchangaService _panchangaService;

    /// <summary>
    /// Initializes a new <see cref="EventRecurrenceService"/>.
    /// </summary>
    /// <param name="dateConverter">The Bikram Sambat ↔ Gregorian date converter.</param>
    /// <param name="panchangaService">The Panchanga service used for lunar Tithi recurrence evaluation.</param>
    public EventRecurrenceService(IDateConverterService dateConverter, IPanchangaService panchangaService)
    {
        _dateConverter = dateConverter;
        _panchangaService = panchangaService;
    }

    /// <summary>
    /// Determines whether the specified calendar event occurs on <paramref name="gregorianDate"/>.
    /// </summary>
    /// <param name="ev">The calendar event to evaluate.</param>
    /// <param name="gregorianDate">The target Gregorian date.</param>
    /// <param name="knownNepaliDate">Optional pre-converted Bikram Sambat date for <paramref name="gregorianDate"/>.</param>
    /// <returns><see langword="true"/> if the event occurs on the given date; otherwise <see langword="false"/>.</returns>
    public bool OccursOnDate(CalendarEvent ev, DateOnly gregorianDate, NepaliDate? knownNepaliDate = null)
    {
        if (ev.Recurrence == EventRecurrenceType.None)
        {
            return ev.GregorianDate == gregorianDate;
        }

        if (gregorianDate < ev.GregorianDate)
        {
            return false;
        }

        if (ev.Recurrence == EventRecurrenceType.Daily)
        {
            return true;
        }

        if (ev.Recurrence == EventRecurrenceType.Weekly)
        {
            return (gregorianDate.DayNumber - ev.GregorianDate.DayNumber) % 7 == 0;
        }

        if (ev.Recurrence == EventRecurrenceType.YearlyAd)
        {
            int targetDay = Math.Min(ev.GregorianDate.Day, DateTime.DaysInMonth(gregorianDate.Year, gregorianDate.Month));
            return gregorianDate.Month == ev.GregorianDate.Month && gregorianDate.Day == targetDay;
        }

        NepaliDate targetBs;
        if (knownNepaliDate is { } known)
        {
            targetBs = known;
        }
        else if (!_dateConverter.TryConvertAdToBs(gregorianDate, out targetBs, out _))
        {
            return false;
        }

        switch (ev.Recurrence)
        {
            case EventRecurrenceType.MonthlyBs:
            {
                NepaliDate anchorBs = ResolveAnchorBs(ev);
                if (anchorBs.Year <= 0) return false;
                int maxDay = _dateConverter.IsValidBsDate(targetBs.Year, targetBs.Month, 1)
                    ? _dateConverter.GetDaysInBsMonth(targetBs.Year, targetBs.Month)
                    : 30;
                return targetBs.Day == Math.Min(anchorBs.Day, maxDay);
            }

            case EventRecurrenceType.YearlyBs:
            {
                NepaliDate anchorBs = ResolveAnchorBs(ev);
                if (anchorBs.Year <= 0) return false;
                int maxDay = _dateConverter.IsValidBsDate(targetBs.Year, anchorBs.Month, 1)
                    ? _dateConverter.GetDaysInBsMonth(targetBs.Year, anchorBs.Month)
                    : 30;
                int targetDay = Math.Min(anchorBs.Day, maxDay);
                return targetBs.Month == anchorBs.Month && targetBs.Day == targetDay;
            }

            case EventRecurrenceType.MonthlySankranti:
                return targetBs.Day == 1;

            case EventRecurrenceType.MonthlyPurnima:
            {
                PanchangaInfo p = _panchangaService.GetPanchanga(gregorianDate, targetBs);
                return p.TithiNumber == 15;
            }

            case EventRecurrenceType.MonthlyEkadashi:
            {
                PanchangaInfo p = _panchangaService.GetPanchanga(gregorianDate, targetBs);
                return p.TithiNumber is 11 or 26;
            }

            case EventRecurrenceType.YearlyLunarTithi:
            {
                NepaliDate anchorBs = ResolveAnchorBs(ev);
                int targetBsMonth = ev.LunarBsMonth ?? anchorBs.Month;
                if (targetBs.Month != targetBsMonth) return false;

                int targetTithi = ev.LunarTithiNumber ?? _panchangaService.GetPanchanga(ev.GregorianDate, anchorBs).TithiNumber;
                PanchangaInfo p = _panchangaService.GetPanchanga(gregorianDate, targetBs);
                if (p.TithiNumber != targetTithi) return false;

                // Ensure Vriddhi Tithi spanning two sunrises only matches on the first day.
                DateOnly prev = gregorianDate.AddDays(-1);
                if (_dateConverter.TryConvertAdToBs(prev, out NepaliDate prevBs, out _) && prevBs.Month == targetBsMonth)
                {
                    PanchangaInfo prevP = _panchangaService.GetPanchanga(prev, prevBs);
                    if (prevP.TithiNumber == targetTithi) return false;
                }
                return true;
            }

            default:
                return false;
        }
    }

    /// <summary>
    /// Filters and returns all events from <paramref name="events"/> that occur on <paramref name="gregorianDate"/>.
    /// </summary>
    /// <param name="events">The source collection of calendar events.</param>
    /// <param name="gregorianDate">The target Gregorian date.</param>
    /// <returns>A read-only list of events occurring on <paramref name="gregorianDate"/>.</returns>
    public IReadOnlyList<CalendarEvent> ExpandForDate(IEnumerable<CalendarEvent> events, DateOnly gregorianDate)
    {
        if (!_dateConverter.TryConvertAdToBs(gregorianDate, out NepaliDate targetBs, out _))
        {
            return events.Where(e => e.GregorianDate == gregorianDate).ToArray();
        }

        string targetBsIso = targetBs.ToIsoString();
        List<CalendarEvent>? result = null;
        foreach (CalendarEvent ev in events)
        {
            if (OccursOnDate(ev, gregorianDate, targetBs))
            {
                result ??= [];
                result.Add(ev.GregorianDate == gregorianDate
                    ? ev
                    : ev with { GregorianDate = gregorianDate, NepaliDateIso = targetBsIso });
            }
        }
        return result is null ? [] : result;
    }

    /// <summary>
    /// Expands all recurring and non-recurring events that occur within the inclusive date range [<paramref name="start"/>, <paramref name="end"/>].
    /// </summary>
    /// <param name="events">The source collection of calendar events.</param>
    /// <param name="start">Inclusive start date.</param>
    /// <param name="end">Inclusive end date.</param>
    /// <returns>A read-only list of expanded <see cref="CalendarEvent"/> occurrences.</returns>
    public IReadOnlyList<CalendarEvent> ExpandForRange(IEnumerable<CalendarEvent> events, DateOnly start, DateOnly end)
    {
        if (end < start) return [];

        CalendarEvent[] eventList = events as CalendarEvent[] ?? events.ToArray();
        if (eventList.Length == 0) return [];

        List<CalendarEvent> nonRecurring = [];
        List<CalendarEvent> recurring = [];
        foreach (CalendarEvent ev in eventList)
        {
            if (ev.Recurrence == EventRecurrenceType.None) nonRecurring.Add(ev);
            else recurring.Add(ev);
        }

        List<CalendarEvent> results = [];
        foreach (CalendarEvent ev in nonRecurring)
        {
            if (ev.GregorianDate >= start && ev.GregorianDate <= end)
            {
                results.Add(ev);
            }
        }

        if (recurring.Count > 0)
        {
            for (DateOnly d = start; d <= end; d = d.AddDays(1))
            {
                bool hasBs = _dateConverter.TryConvertAdToBs(d, out NepaliDate bs, out _);
                string? bsIso = hasBs ? bs.ToIsoString() : null;

                foreach (CalendarEvent ev in recurring)
                {
                    if (OccursOnDate(ev, d, hasBs ? bs : null))
                    {
                        results.Add(ev.GregorianDate == d
                            ? ev
                            : ev with { GregorianDate = d, NepaliDateIso = bsIso ?? ev.NepaliDateIso });
                    }
                }
            }
        }

        results.Sort((a, b) =>
        {
            int cmp = a.GregorianDate.CompareTo(b.GregorianDate);
            return cmp != 0 ? cmp : Nullable.Compare(a.Time, b.Time);
        });
        return results;
    }

    /// <summary>
    /// Finds the next occurrence of <paramref name="ev"/> on or after <paramref name="fromDate"/>.
    /// </summary>
    /// <param name="ev">The calendar event to evaluate.</param>
    /// <param name="fromDate">The earliest Gregorian date to consider.</param>
    /// <returns>The next occurrence date, or <see langword="null"/> if no occurrence exists within the search horizon.</returns>
    public DateOnly? GetNextOccurrence(CalendarEvent ev, DateOnly fromDate)
    {
        if (ev.Recurrence == EventRecurrenceType.None)
        {
            return ev.GregorianDate >= fromDate ? ev.GregorianDate : null;
        }

        DateOnly maxAd = _dateConverter.GetSupportedRange().MaxGregorianDate;
        DateOnly start = ev.GregorianDate > fromDate ? ev.GregorianDate : fromDate;
        if (start > maxAd) return null;

        if (ev.Recurrence == EventRecurrenceType.Daily)
        {
            return start;
        }

        if (ev.Recurrence == EventRecurrenceType.Weekly)
        {
            int delta = (start.DayNumber - ev.GregorianDate.DayNumber) % 7;
            DateOnly next = delta == 0 ? start : start.AddDays(7 - delta);
            return next <= maxAd ? next : null;
        }

        DateOnly limit = start.AddDays(400);
        if (limit > maxAd) limit = maxAd;

        for (DateOnly d = start; d <= limit; d = d.AddDays(1))
        {
            if (OccursOnDate(ev, d))
            {
                return d;
            }
        }
        return null;
    }

    private NepaliDate ResolveAnchorBs(CalendarEvent ev)
    {
        if (!string.IsNullOrWhiteSpace(ev.NepaliDateIso) && NepaliDate.TryParse(ev.NepaliDateIso, out NepaliDate parsed))
        {
            return parsed;
        }
        return _dateConverter.TryConvertAdToBs(ev.GregorianDate, out NepaliDate bs, out _) ? bs : default;
    }
}
