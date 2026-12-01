using NepaliPanchanga.Enums;

namespace NepaliPanchanga.Models;

/// <summary>
/// Persisted application preferences and window/widget geometry.
/// </summary>
public sealed class AppSettings
{
    public AppLanguage Language { get; set; } = AppLanguage.English;
    public AppTheme Theme { get; set; } = AppTheme.Light;
    public CalendarNumeralMode NumeralMode { get; set; } = CalendarNumeralMode.Both;
    public PanchangaCalculationSystem CalculationSystem { get; set; } = PanchangaCalculationSystem.ModernDrikLahiri;
    public bool UseGlassmorphism { get; set; } = true;
    public bool AlwaysOnTop { get; set; } = false;
    public bool MinimizeToTray { get; set; } = true;
    public bool AutoStartWithWindows { get; set; } = false;
    public string LocationName { get; set; } = "Kathmandu, Nepal";
    public bool EnableGlobalHotkey { get; set; } = true;
    public bool EnableMorningPanchangaAlert { get; set; } = false;
    public bool EnableLunarTithiAlerts { get; set; } = true;
    public bool EnablePublicHolidayEveAlert { get; set; } = true;
    public double ObserverLatitude { get; set; } = 27.7172;
    public double ObserverLongitude { get; set; } = 85.3240;
    public double ObserverElevationMeters { get; set; } = 1400.0;
    public string ObserverTimeZoneId { get; set; } = "Nepal Standard Time";
    public double ObserverTimeZoneOffsetHours { get; set; } = 5.75;
    public bool ShowDualNepalTime { get; set; } = false;

    // Main window geometry
    public double WindowWidth { get; set; } = 1220;
    public double WindowHeight { get; set; } = 780;
    public double? WindowLeft { get; set; }
    public double? WindowTop { get; set; }
    public bool IsMaximized { get; set; } = false;

    // Floating desktop widget preferences
    public bool WidgetEnabled { get; set; } = false;
    public double WidgetOpacity { get; set; } = 0.88;
    public double WidgetScale { get; set; } = 1.0;
    public string WidgetBackgroundStyle { get; set; } = "FrostedGlass";
    public string WidgetTextColorMode { get; set; } = "Light";
    public bool WidgetAlwaysOnTop { get; set; } = false;
    public bool WidgetLockPosition { get; set; } = false;
    public bool WidgetClickThrough { get; set; } = false;
    public bool WidgetLightText { get; set; } = true;
    public CalendarNumeralMode WidgetNumeralMode { get; set; } = CalendarNumeralMode.Both;
    public bool WidgetShowBsDate { get; set; } = true;
    public bool WidgetShowClock { get; set; } = true;
    public bool WidgetShowTithi { get; set; } = true;
    public bool WidgetShowUpcomingFestival { get; set; } = true;
    public bool WidgetShowEnglishDate { get; set; } = true;
    public bool WidgetShowWeekStrip { get; set; } = true;
    public double WidgetWidth { get; set; } = 310;
    public double WidgetHeight { get; set; } = 250;
    public double? WidgetLeft { get; set; }
    public double? WidgetTop { get; set; }
    public string WidgetMonitorDevice { get; set; } = "PRIMARY";
    public Dictionary<string, WidgetPosition> WidgetMonitorPositions { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    // Borderless transparent wallpaper calendar overlay preferences
    public bool TransparentWidgetEnabled { get; set; } = false;
    public double TransparentWidgetOpacity { get; set; } = 0.95;
    public double TransparentWidgetScale { get; set; } = 1.0;
    public bool TransparentWidgetAlwaysOnTop { get; set; } = false;
    public bool TransparentWidgetLockPosition { get; set; } = false;
    public bool TransparentWidgetClickThrough { get; set; } = false;
    public bool TransparentWidgetShowGridLines { get; set; } = true;
    public bool TransparentWidgetLightText { get; set; } = true;
    public string TransparentWidgetBackgroundStyle { get; set; } = "Minimal";
    public string TransparentWidgetTextColorMode { get; set; } = "Light";
    public CalendarNumeralMode TransparentWidgetNumeralMode { get; set; } = CalendarNumeralMode.Both;
    public double TransparentWidgetWidth { get; set; } = 390;
    public double TransparentWidgetHeight { get; set; } = 360;
    public double? TransparentWidgetLeft { get; set; }
    public double? TransparentWidgetTop { get; set; }
    public string TransparentWidgetMonitorDevice { get; set; } = "PRIMARY";
    public Dictionary<string, WidgetPosition> TransparentWidgetMonitorPositions { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    // Borderless Nepali date & Tithi desktop overlay preferences
    public bool DateTithiWidgetEnabled { get; set; } = false;
    public double DateTithiWidgetOpacity { get; set; } = 0.95;
    public double DateTithiWidgetScale { get; set; } = 1.0;
    public bool DateTithiWidgetAlwaysOnTop { get; set; } = false;
    public bool DateTithiWidgetLockPosition { get; set; } = false;
    public bool DateTithiWidgetClickThrough { get; set; } = false;
    public bool DateTithiWidgetLightText { get; set; } = true;
    public string DateTithiWidgetBackgroundStyle { get; set; } = "Minimal";
    public string DateTithiWidgetTextColorMode { get; set; } = "Light";
    public CalendarNumeralMode DateTithiWidgetNumeralMode { get; set; } = CalendarNumeralMode.Both;
    public double DateTithiWidgetWidth { get; set; } = 310;
    public double DateTithiWidgetHeight { get; set; } = 115;
    public double? DateTithiWidgetLeft { get; set; }
    public double? DateTithiWidgetTop { get; set; }
    public string DateTithiWidgetMonitorDevice { get; set; } = "PRIMARY";
    public Dictionary<string, WidgetPosition> DateTithiWidgetMonitorPositions { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    // Windows 11 Widgets Board / Companion Widget Provider preferences
    public bool WindowsWidgetEnabled { get; set; } = true;
    public bool WindowsWidgetShowTithi { get; set; } = true;
    public bool WindowsWidgetShowEnglishDate { get; set; } = true;
    public bool WindowsWidgetShowNakshatra { get; set; } = true;
    public bool WindowsWidgetShowUpcomingHoliday { get; set; } = true;
    public bool WindowsWidgetShowWeekStrip { get; set; } = true;
    public bool WindowsWidgetCompactMode { get; set; } = false;

    // Installed plugin enable/disable overrides
    public List<string> DisabledPluginIds { get; set; } = [];
}

public sealed record WidgetPosition(double LeftPx, double TopPx);
