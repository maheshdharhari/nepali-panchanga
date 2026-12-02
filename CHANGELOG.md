# Changelog

All notable changes to **NepaliPanchanga** will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.2.0.0] - 2026-12-02

### Changed (Breaking)
- Trimmed `AppSettings` to only the 7 observer and calculation properties used by `NepaliCalendarEngine` and `AstronomicalPanchangaService`.
- Removed unused desktop/UI/host-app types (`INrbForexService`, `ForexModels`, `AppLanguage`, `AppTheme`, `HolidayCategory`, `SidebarSection`, `ConversionDirection`, `IHolidayService`, `IEventRepository`, `IConversionHistoryRepository`, `ILocalizationService`, `HolidayInfo`, `ConversionRecord`, `CalendarDayInfo`, `WidgetPosition`).

### Added
- `PackageIcon` (`docs/logo.png`) and updated `PackageProjectUrl` (`https://nepalipanchanga.maheshyadav.com.np/`).
- Complete XML documentation across all public types, interfaces, enums, models, and members (`0` `CS1591`/`CS1570` warnings).
- Meaningful inline comments explaining astronomical calculations (J2000.0 epoch, UT-to-TT $\Delta T$, Lahiri ayanamsa, and Meeus Julian Day algorithm) in `AstronomicalPanchangaService`.
- Comprehensive `README.md` with installation, quick start, detailed usage examples, supported date range (`1901–2199 BS`), architecture overview, and FAQ.
- Compilable example project in `examples/NepaliPanchanga.Examples`.
- `.gitignore` for .NET build artifacts, NuGet packages, and IDE files.

### Fixed
- Corrected `README.md` API examples (`ObserverLocationPreset`, static `NepaliCalendarEngine.SearchLocations`, and `NepaliCalendarEngine` constructor configuration).
- Corrected dataset range documentation in XML comments (`1901–2199 BS`).
- Excluded `examples/**` from `NepaliPanchanga.csproj` default item compilation.

## [1.0.0] - 2026-12-02

### Added
- Initial release of `NepaliPanchanga` targeting `.NET 8.0` and `.NET 10.0`.
- Offline Bikram Sambat (BS) ↔ Gregorian (AD) date conversion (`1901–2199 BS`).
- Astronomical Nepali Panchanga engine (Tithi, Nakshatra, Yoga, Karana, Sunrise/Sunset, Moonrise/Moonset, Rahu/Yamaganda/Gulika Kalam, Muhurtas, Choghadiya, 24 Planetary Horas, and Lagna transits).
- Built-in observer location presets for all 77 districts of Nepal and diaspora cities.
- Support for `NepaliOfficialSuryaSiddhanta` and `ModernDrikLahiri` calculation systems.
