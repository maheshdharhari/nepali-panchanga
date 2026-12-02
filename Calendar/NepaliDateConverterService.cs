using System.Runtime.CompilerServices;
using NepaliPanchanga.Constants;
using NepaliPanchanga.Interfaces;
using NepaliPanchanga.Models;

namespace NepaliPanchanga.Calendar;

/// <summary>
/// Exact, dataset-driven Bikram Sambat (BS) ↔ Gregorian (AD) converter.
/// Uses flat O(1) precomputed lookup tables with zero heap allocations on conversion paths
/// and strict boundary validation with zero silent approximation.
/// </summary>
public sealed class NepaliDateConverterService : IDateConverterService
{
    private readonly INepaliCalendarDataProvider _dataProvider;
    private readonly IReadOnlyList<BsYearData> _orderedYears;
    private readonly int _minBsYear;
    private readonly int _maxBsYear;
    private readonly int _epochDayNumber;
    private readonly int _maxDayOffsetExclusive;
    private readonly int[] _monthStartOffsets;
    private readonly byte[] _monthLengths;
    private readonly short[] _yearTotalDays;
    private readonly uint[] _dayOffsetToPackedBs;

    /// <summary>
    /// Initializes a new <see cref="NepaliDateConverterService"/> and precomputes O(1) lookup tables
    /// from the supplied <paramref name="dataProvider"/>.
    /// </summary>
    /// <param name="dataProvider">The Bikram Sambat year/month-length data provider.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="dataProvider"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the provider returns no year records or fails continuity validation.
    /// </exception>
    public NepaliDateConverterService(INepaliCalendarDataProvider dataProvider)
    {
        _dataProvider = dataProvider ?? throw new ArgumentNullException(nameof(dataProvider));
        _orderedYears = _dataProvider.GetAllYears();
        if (_orderedYears.Count == 0)
        {
            throw new InvalidOperationException("Calendar data provider returned no Bikram Sambat year records.");
        }

        _minBsYear = _orderedYears[0].Year;
        _maxBsYear = _orderedYears[^1].Year;
        DateOnly epochGregorianDate = _orderedYears[0].StartGregorianDate;
        _epochDayNumber = epochGregorianDate.DayNumber;

        int yearCount = _orderedYears.Count;
        _monthStartOffsets = new int[(yearCount * 12) + 1];
        _monthLengths = new byte[yearCount * 12];
        _yearTotalDays = new short[yearCount];

        int runningDays = 0;
        for (int i = 0; i < yearCount; i++)
        {
            BsYearData yearData = _orderedYears[i];
            if (yearData.Year != _minBsYear + i)
            {
                throw new InvalidOperationException(
                    $"Calendar dataset continuity error at index {i}: expected BS year {_minBsYear + i}, found {yearData.Year}.");
            }

            DateOnly expectedStart = DateOnly.FromDayNumber(_epochDayNumber + runningDays);
            if (yearData.StartGregorianDate != expectedStart)
            {
                throw new InvalidOperationException(
                    $"Calendar dataset continuity error at BS year {yearData.Year}: " +
                    $"expected start {expectedStart:yyyy-MM-dd}, found {yearData.StartGregorianDate:yyyy-MM-dd}.");
            }

            _yearTotalDays[i] = (short)yearData.TotalDays;
            int yearBase = i * 12;
            for (int m = 0; m < 12; m++)
            {
                int daysInMonth = yearData.MonthDays[m];
                _monthStartOffsets[yearBase + m] = runningDays;
                _monthLengths[yearBase + m] = (byte)daysInMonth;
                runningDays += daysInMonth;
            }
        }

        _monthStartOffsets[^1] = runningDays;
        _maxDayOffsetExclusive = runningDays;
        _dayOffsetToPackedBs = new uint[runningDays];

        int cursor = 0;
        for (int i = 0; i < yearCount; i++)
        {
            int year = _minBsYear + i;
            int yearBase = i * 12;
            for (int m = 0; m < 12; m++)
            {
                int month = m + 1;
                int len = _monthLengths[yearBase + m];
                uint ymBits = ((uint)year << 10) | ((uint)month << 6);
                for (int d = 1; d <= len; d++)
                {
                    _dayOffsetToPackedBs[cursor++] = ymBits | (uint)d;
                }
            }
        }
    }

    /// <summary>Returns the supported Bikram Sambat and Gregorian date bounds for the active dataset.</summary>
    public SupportedDateRange GetSupportedRange()
    {
        BsYearData first = _orderedYears[0];
        BsYearData last = _orderedYears[^1];
        return new SupportedDateRange(
            new NepaliDate(first.Year, 1, 1),
            new NepaliDate(last.Year, 12, last.MonthDays[11]),
            _dataProvider.MinGregorianDate,
            _dataProvider.MaxGregorianDate,
            _dataProvider.Metadata);
    }

    /// <summary>Determines whether <paramref name="date"/> is a valid Bikram Sambat date within the dataset.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidBsDate(NepaliDate date) => IsValidBsDate(date.Year, date.Month, date.Day);

    /// <summary>Determines whether the specified Bikram Sambat year, month, and day form a valid date within the dataset.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidBsDate(int year, int month, int day)
    {
        uint yOff = (uint)(year - _minBsYear);
        uint mOff = (uint)(month - 1);
        if (yOff >= (uint)_yearTotalDays.Length || mOff >= 12u || day < 1)
        {
            return false;
        }

        return day <= _monthLengths[(int)(yOff * 12u + mOff)];
    }

    /// <summary>Determines whether <paramref name="date"/> falls within the supported Gregorian date range.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidAdDate(DateOnly date) =>
        (uint)(date.DayNumber - _epochDayNumber) < (uint)_maxDayOffsetExclusive;

    /// <summary>Returns the number of days in the specified Bikram Sambat year and month.</summary>
    /// <exception cref="DateConversionException">Thrown when <paramref name="month"/> or <paramref name="year"/> is out of range.</exception>
    public int GetDaysInBsMonth(int year, int month)
    {
        if (month is < 1 or > 12)
        {
            throw new DateConversionException(nameof(month), $"Nepali month must be between 1 and 12 (received {month}).");
        }

        uint yOff = (uint)(year - _minBsYear);
        if (yOff >= (uint)_yearTotalDays.Length)
        {
            throw new DateConversionException(
                nameof(year),
                $"BS year {year} is outside the supported dataset range ({_minBsYear}–{_maxBsYear}).");
        }

        return _monthLengths[(int)(yOff * 12u) + (month - 1)];
    }

    /// <summary>Returns the total number of days in the specified Bikram Sambat year.</summary>
    /// <exception cref="DateConversionException">Thrown when <paramref name="year"/> is outside the supported dataset range.</exception>
    public int GetDaysInBsYear(int year)
    {
        uint yOff = (uint)(year - _minBsYear);
        if (yOff >= (uint)_yearTotalDays.Length)
        {
            throw new DateConversionException(
                nameof(year),
                $"BS year {year} is outside the supported dataset range ({_minBsYear}–{_maxBsYear}).");
        }

        return _yearTotalDays[yOff];
    }

    /// <summary>Converts a Bikram Sambat date to Gregorian (AD).</summary>
    /// <exception cref="DateConversionException">Thrown when <paramref name="nepaliDate"/> is invalid or out of range.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DateOnly ConvertBsToAd(NepaliDate nepaliDate)
    {
        if (!TryConvertBsToAd(nepaliDate, out DateOnly result, out string? error))
        {
            throw new DateConversionException(nameof(nepaliDate), error ?? "Invalid Nepali date.");
        }
        return result;
    }

    /// <summary>Converts a Gregorian (AD) date to Bikram Sambat (BS).</summary>
    /// <exception cref="DateConversionException">Thrown when <paramref name="gregorianDate"/> is outside the supported dataset range.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public NepaliDate ConvertAdToBs(DateOnly gregorianDate)
    {
        if (!TryConvertAdToBs(gregorianDate, out NepaliDate result, out string? error))
        {
            throw new DateConversionException(nameof(gregorianDate), error ?? "Gregorian date is out of range.");
        }
        return result;
    }

    /// <summary>Attempts to convert a Bikram Sambat date to Gregorian (AD) without throwing.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryConvertBsToAd(NepaliDate nepaliDate, out DateOnly gregorianDate, out string? errorMessage)
    {
        uint yOff = (uint)(nepaliDate.Year - _minBsYear);
        if (yOff >= (uint)_yearTotalDays.Length)
        {
            gregorianDate = default;
            errorMessage =
                $"BS year {nepaliDate.Year} is outside the supported range ({_minBsYear}–{_maxBsYear} BS).";
            return false;
        }

        uint mOff = (uint)(nepaliDate.Month - 1);
        if (mOff >= 12u)
        {
            gregorianDate = default;
            errorMessage = $"Nepali month must be between 1 and 12 (received {nepaliDate.Month}).";
            return false;
        }

        int idx = (int)(yOff * 12u + mOff);
        int maxDay = _monthLengths[idx];
        if ((uint)(nepaliDate.Day - 1) >= (uint)maxDay)
        {
            gregorianDate = default;
            string monthName = CalendarConstants.NepaliMonthsEn[(int)mOff];
            errorMessage =
                $"Day {nepaliDate.Day} is invalid for {monthName} {nepaliDate.Year} BS (valid range: 1–{maxDay}).";
            return false;
        }

        gregorianDate = DateOnly.FromDayNumber(_epochDayNumber + _monthStartOffsets[idx] + nepaliDate.Day - 1);
        errorMessage = null;
        return true;
    }

    /// <summary>Attempts to convert a Gregorian (AD) date to Bikram Sambat (BS) without throwing.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryConvertAdToBs(DateOnly gregorianDate, out NepaliDate nepaliDate, out string? errorMessage)
    {
        int offset = gregorianDate.DayNumber - _epochDayNumber;
        if ((uint)offset >= (uint)_maxDayOffsetExclusive)
        {
            nepaliDate = default;
            errorMessage =
                $"Gregorian date {gregorianDate:yyyy-MM-dd} is outside the supported range " +
                $"({_dataProvider.MinGregorianDate:yyyy-MM-dd} to {_dataProvider.MaxGregorianDate:yyyy-MM-dd}).";
            return false;
        }

        uint packed = _dayOffsetToPackedBs[offset];
        nepaliDate = new NepaliDate((int)(packed >> 10), (int)((packed >> 6) & 0xF), (int)(packed & 0x3F));
        errorMessage = null;
        return true;
    }
}
