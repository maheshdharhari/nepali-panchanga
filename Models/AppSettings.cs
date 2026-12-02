using NepaliPanchanga.Enums;

namespace NepaliPanchanga.Models;

/// <summary>
/// Persisted application preferences and window/widget geometry.
/// </summary>
public sealed class AppSettings
{
    /// <summary>Gets or sets Language.</summary>
    public AppLanguage Language { get; set; } = AppLanguage.English;
    /// <summary>Gets or sets Theme.</summary>
    public AppTheme Theme { get; set; } = AppTheme.Light;
    /// <summary>Gets or sets NumeralMode.</summary>
    public CalendarNumeralMode NumeralMode { get; set; } = CalendarNumeralMode.Both;
    /// <summary>Gets or sets CalculationSystem.</summary>
    public PanchangaCalculationSystem CalculationSystem { get; set; } = PanchangaCalculationSystem.ModernDrikLahiri;
    /// <summary>Gets or sets UseGlassmorphism.</summary>
    public bool UseGlassmorphism { get; set; } = true;
    /// <summary>Gets or sets AlwaysOnTop.</summary>
    public bool AlwaysOnTop { get; set; } = false;
    /// <summary>Gets or sets MinimizeToTray.</summary>
    public bool MinimizeToTray { get; set; } = true;
    /// <summary>Gets or sets AutoStartWithWindows.</summary>
    public bool AutoStartWithWindows { get; set; } = false;
    /// <summary>Gets or sets LocationName.</summary>
    public string LocationName { get; set; } = "Kathmandu, Nepal";
    /// <summary>Gets or sets EnableGlobalHotkey.</summary>
    public bool EnableGlobalHotkey { get; set; } = true;
    /// <summary>Gets or sets EnableMorningPanchangaAlert.</summary>
    public bool EnableMorningPanchangaAlert { get; set; } = false;
    /// <summary>Gets or sets EnableLunarTithiAlerts.</summary>
    public bool EnableLunarTithiAlerts { get; set; } = true;
    /// <summary>Gets or sets EnablePublicHolidayEveAlert.</summary>
    public bool EnablePublicHolidayEveAlert { get; set; } = true;
    /// <summary>Gets or sets ObserverLatitude.</summary>
    public double ObserverLatitude { get; set; } = 27.7172;
    /// <summary>Gets or sets ObserverLongitude.</summary>
    public double ObserverLongitude { get; set; } = 85.3240;
    /// <summary>Gets or sets ObserverElevationMeters.</summary>
    public double ObserverElevationMeters { get; set; } = 1400.0;
    /// <summary>Gets or sets ObserverTimeZoneId.</summary>
    public string ObserverTimeZoneId { get; set; } = "Nepal Standard Time";
    /// <summary>Gets or sets ObserverTimeZoneOffsetHours.</summary>
    public double ObserverTimeZoneOffsetHours { get; set; } = 5.75;
    /// <summary>Gets or sets ShowDualNepalTime.</summary>
    public bool ShowDualNepalTime { get; set; } = false;

    // Main window geometry
    /// <summary>Gets or sets WindowWidth.</summary>
    public double WindowWidth { get; set; } = 1220;
    /// <summary>Gets or sets WindowHeight.</summary>
    public double WindowHeight { get; set; } = 780;
    /// <summary>Gets or sets WindowLeft.</summary>
    public double? WindowLeft { get; set; }
    /// <summary>Gets or sets WindowTop.</summary>
    public double? WindowTop { get; set; }
    /// <summary>Gets or sets IsMaximized.</summary>
    public bool IsMaximized { get; set; } = false;

    // Floating desktop widget preferences
    /// <summary>Gets or sets WidgetEnabled.</summary>
    public bool WidgetEnabled { get; set; } = false;
    /// <summary>Gets or sets WidgetOpacity.</summary>
    public double WidgetOpacity { get; set; } = 0.88;
    /// <summary>Gets or sets WidgetScale.</summary>
    public double WidgetScale { get; set; } = 1.0;
    /// <summary>Gets or sets WidgetBackgroundStyle.</summary>
    public string WidgetBackgroundStyle { get; set; } = "FrostedGlass";
    /// <summary>Gets or sets WidgetTextColorMode.</summary>
    public string WidgetTextColorMode { get; set; } = "Light";
    /// <summary>Gets or sets WidgetAlwaysOnTop.</summary>
    public bool WidgetAlwaysOnTop { get; set; } = false;
    /// <summary>Gets or sets WidgetLockPosition.</summary>
    public bool WidgetLockPosition { get; set; } = false;
    /// <summary>Gets or sets WidgetClickThrough.</summary>
    public bool WidgetClickThrough { get; set; } = false;
    /// <summary>Gets or sets WidgetLightText.</summary>
    public bool WidgetLightText { get; set; } = true;
    /// <summary>Gets or sets WidgetNumeralMode.</summary>
    public CalendarNumeralMode WidgetNumeralMode { get; set; } = CalendarNumeralMode.Both;
    /// <summary>Gets or sets WidgetShowBsDate.</summary>
    public bool WidgetShowBsDate { get; set; } = true;
    /// <summary>Gets or sets WidgetShowClock.</summary>
    public bool WidgetShowClock { get; set; } = true;
    /// <summary>Gets or sets WidgetShowTithi.</summary>
    public bool WidgetShowTithi { get; set; } = true;
    /// <summary>Gets or sets WidgetShowUpcomingFestival.</summary>
    public bool WidgetShowUpcomingFestival { get; set; } = true;
    /// <summary>Gets or sets WidgetShowEnglishDate.</summary>
    public bool WidgetShowEnglishDate { get; set; } = true;
    /// <summary>Gets or sets WidgetShowWeekStrip.</summary>
    public bool WidgetShowWeekStrip { get; set; } = true;
    /// <summary>Gets or sets WidgetWidth.</summary>
    public double WidgetWidth { get; set; } = 310;
    /// <summary>Gets or sets WidgetHeight.</summary>
    public double WidgetHeight { get; set; } = 250;
    /// <summary>Gets or sets WidgetLeft.</summary>
    public double? WidgetLeft { get; set; }
    /// <summary>Gets or sets WidgetTop.</summary>
    public double? WidgetTop { get; set; }
    /// <summary>Gets or sets WidgetMonitorDevice.</summary>
    public string WidgetMonitorDevice { get; set; } = "PRIMARY";
    /// <summary>Gets or sets member.</summary>
    public Dictionary<string, WidgetPosition> WidgetMonitorPositions { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    // Borderless transparent wallpaper calendar overlay preferences
    /// <summary>Gets or sets TransparentWidgetEnabled.</summary>
    public bool TransparentWidgetEnabled { get; set; } = false;
    /// <summary>Gets or sets TransparentWidgetOpacity.</summary>
    public double TransparentWidgetOpacity { get; set; } = 0.95;
    /// <summary>Gets or sets TransparentWidgetScale.</summary>
    public double TransparentWidgetScale { get; set; } = 1.0;
    /// <summary>Gets or sets TransparentWidgetAlwaysOnTop.</summary>
    public bool TransparentWidgetAlwaysOnTop { get; set; } = false;
    /// <summary>Gets or sets TransparentWidgetLockPosition.</summary>
    public bool TransparentWidgetLockPosition { get; set; } = false;
    /// <summary>Gets or sets TransparentWidgetClickThrough.</summary>
    public bool TransparentWidgetClickThrough { get; set; } = false;
    /// <summary>Gets or sets TransparentWidgetShowGridLines.</summary>
    public bool TransparentWidgetShowGridLines { get; set; } = true;
    /// <summary>Gets or sets TransparentWidgetLightText.</summary>
    public bool TransparentWidgetLightText { get; set; } = true;
    /// <summary>Gets or sets TransparentWidgetBackgroundStyle.</summary>
    public string TransparentWidgetBackgroundStyle { get; set; } = "Minimal";
    /// <summary>Gets or sets TransparentWidgetTextColorMode.</summary>
    public string TransparentWidgetTextColorMode { get; set; } = "Light";
    /// <summary>Gets or sets TransparentWidgetNumeralMode.</summary>
    public CalendarNumeralMode TransparentWidgetNumeralMode { get; set; } = CalendarNumeralMode.Both;
    /// <summary>Gets or sets TransparentWidgetWidth.</summary>
    public double TransparentWidgetWidth { get; set; } = 390;
    /// <summary>Gets or sets TransparentWidgetHeight.</summary>
    public double TransparentWidgetHeight { get; set; } = 360;
    /// <summary>Gets or sets TransparentWidgetLeft.</summary>
    public double? TransparentWidgetLeft { get; set; }
    /// <summary>Gets or sets TransparentWidgetTop.</summary>
    public double? TransparentWidgetTop { get; set; }
    /// <summary>Gets or sets TransparentWidgetMonitorDevice.</summary>
    public string TransparentWidgetMonitorDevice { get; set; } = "PRIMARY";
    /// <summary>Gets or sets member.</summary>
    public Dictionary<string, WidgetPosition> TransparentWidgetMonitorPositions { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    // Borderless Nepali date & Tithi desktop overlay preferences
    /// <summary>Gets or sets DateTithiWidgetEnabled.</summary>
    public bool DateTithiWidgetEnabled { get; set; } = false;
    /// <summary>Gets or sets DateTithiWidgetOpacity.</summary>
    public double DateTithiWidgetOpacity { get; set; } = 0.95;
    /// <summary>Gets or sets DateTithiWidgetScale.</summary>
    public double DateTithiWidgetScale { get; set; } = 1.0;
    /// <summary>Gets or sets DateTithiWidgetAlwaysOnTop.</summary>
    public bool DateTithiWidgetAlwaysOnTop { get; set; } = false;
    /// <summary>Gets or sets DateTithiWidgetLockPosition.</summary>
    public bool DateTithiWidgetLockPosition { get; set; } = false;
    /// <summary>Gets or sets DateTithiWidgetClickThrough.</summary>
    public bool DateTithiWidgetClickThrough { get; set; } = false;
    /// <summary>Gets or sets DateTithiWidgetLightText.</summary>
    public bool DateTithiWidgetLightText { get; set; } = true;
    /// <summary>Gets or sets DateTithiWidgetBackgroundStyle.</summary>
    public string DateTithiWidgetBackgroundStyle { get; set; } = "Minimal";
    /// <summary>Gets or sets DateTithiWidgetTextColorMode.</summary>
    public string DateTithiWidgetTextColorMode { get; set; } = "Light";
    /// <summary>Gets or sets DateTithiWidgetNumeralMode.</summary>
    public CalendarNumeralMode DateTithiWidgetNumeralMode { get; set; } = CalendarNumeralMode.Both;
    /// <summary>Gets or sets DateTithiWidgetWidth.</summary>
    public double DateTithiWidgetWidth { get; set; } = 310;
    /// <summary>Gets or sets DateTithiWidgetHeight.</summary>
    public double DateTithiWidgetHeight { get; set; } = 115;
    /// <summary>Gets or sets DateTithiWidgetLeft.</summary>
    public double? DateTithiWidgetLeft { get; set; }
    /// <summary>Gets or sets DateTithiWidgetTop.</summary>
    public double? DateTithiWidgetTop { get; set; }
    /// <summary>Gets or sets DateTithiWidgetMonitorDevice.</summary>
    public string DateTithiWidgetMonitorDevice { get; set; } = "PRIMARY";
    /// <summary>Gets or sets member.</summary>
    public Dictionary<string, WidgetPosition> DateTithiWidgetMonitorPositions { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    // Windows 11 Widgets Board / Companion Widget Provider preferences
    /// <summary>Gets or sets WindowsWidgetEnabled.</summary>
    public bool WindowsWidgetEnabled { get; set; } = true;
    /// <summary>Gets or sets WindowsWidgetShowTithi.</summary>
    public bool WindowsWidgetShowTithi { get; set; } = true;
    /// <summary>Gets or sets WindowsWidgetShowEnglishDate.</summary>
    public bool WindowsWidgetShowEnglishDate { get; set; } = true;
    /// <summary>Gets or sets WindowsWidgetShowNakshatra.</summary>
    public bool WindowsWidgetShowNakshatra { get; set; } = true;
    /// <summary>Gets or sets WindowsWidgetShowUpcomingHoliday.</summary>
    public bool WindowsWidgetShowUpcomingHoliday { get; set; } = true;
    /// <summary>Gets or sets WindowsWidgetShowWeekStrip.</summary>
    public bool WindowsWidgetShowWeekStrip { get; set; } = true;
    /// <summary>Gets or sets WindowsWidgetCompactMode.</summary>
    public bool WindowsWidgetCompactMode { get; set; } = false;

    // Installed plugin enable/disable overrides
    /// <summary>Gets or sets DisabledPluginIds.</summary>
    public List<string> DisabledPluginIds { get; set; } = [];
}

/// <summary>Represents WidgetPosition.</summary>
public sealed record WidgetPosition(double LeftPx, double TopPx);
