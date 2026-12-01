namespace NepaliPanchanga.Calendar;

/// <summary>
/// Thrown when a BS or AD date is invalid or outside the verified calendar dataset range.
/// </summary>
public sealed class DateConversionException : ArgumentOutOfRangeException
{
    public DateConversionException(string paramName, string message)
        : base(paramName, message)
    {
    }
}
