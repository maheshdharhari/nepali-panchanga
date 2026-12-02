namespace NepaliPanchanga.Calendar;

/// <summary>
/// Thrown when a BS or AD date is invalid or outside the verified calendar dataset range.
/// </summary>
public sealed class DateConversionException : ArgumentOutOfRangeException
{
    /// <summary>
    /// Initializes a new <see cref="DateConversionException"/> with the offending parameter name and error message.
    /// </summary>
    /// <param name="paramName">The name of the parameter that caused the exception.</param>
    /// <param name="message">A descriptive message explaining the invalid date or out-of-range condition.</param>
    public DateConversionException(string paramName, string message)
        : base(paramName, message)
    {
    }
}
