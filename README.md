# NepaliPanchanga

[![NuGet](https://img.shields.io/nuget/v/NepaliPanchanga.svg)](https://www.nuget.org/packages/NepaliPanchanga)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://opensource.org/licenses/MIT)
[![Target Frameworks](https://img.shields.io/badge/.NET-8.0%20%7C%2010.0-512BD4.svg)](https://dotnet.microsoft.com/)

**NepaliPanchanga** is an offline-first, zero-dependency .NET library for **Bikram Sambat (BS) ↔ Gregorian (AD) date conversion** (`1901–2199 BS` / `1844-04-11` to `2143-04-15` AD, `109,212` days) and **astronomical Nepali Panchanga** calculations.

---

## Highlights

- **100% Offline & Zero Dependencies:** Self-contained `1901–2199 BS` dataset embedded directly in the assembly.
- **Exact BS ↔ AD Conversion:** O(1) precomputed lookup tables with startup continuity validation and zero silent approximations.
- **Astronomical Panchanga Engine:** Computes Tithi, Nakshatra, Yoga, Karana, transition windows, Sunrise/Sunset, Moonrise/Moonset, Rahu/Yamaganda/Gulika Kalam, Abhijit/Brahma/Dur Muhurta, Day & Night Choghadiya, 24 Planetary Horas, and Lagna transits.
- **All 77 Districts of Nepal + Diaspora Presets:** Built-in coordinates, elevation, and time zones via `ObserverLocations`.
- **Dual Calculation Systems:** `NepaliOfficialSuryaSiddhanta` (default) and `ModernDrikLahiri`.

---

## Feature Overview

- **Nepali Calendar Conversion:** Bidirectional conversion between `NepaliDate` (BS) and `DateOnly` / `DateTime` (AD), plus formatting in English, Devanagari (`०–९`), or both.
- **Date Validation:** Validate BS dates (`IsValidBsDate`), query month lengths (`GetDaysInBsMonth`), query year lengths (`GetDaysInBsYear`), and use non-throwing `TryToNepaliDate` / `TryToGregorianDate` methods.
- **Panchanga:** Daily Panchanga (`PanchangaInfo`) evaluated at local sunrise, including Tithi, Paksha, Nakshatra, Yoga, Karana, Vara, Moon Rashi, Ritu, Ayana, and Vikram/Nepal/Saka Sambat years.
- **Detailed Solar-Day Panchanga:** Full sunrise-to-next-sunrise breakdown (`DetailedPanchangaInfo`) with exact transition windows (`PanchangaTransitionWindow`), Day & Night Choghadiya (`DetailedChoghadiyaSlot`), 24 Planetary Horas (`HoraSlot`), and Rising Sign / Lagna transits (`LagnaSlot`).
- **Observer Locations:** Predefined `ObserverLocationPreset` entries for all 77 districts of Nepal and major diaspora cities (Sydney, London, New York, Tokyo, Doha).
- **Calculation Systems:** Switch between `PanchangaCalculationSystem.NepaliOfficialSuryaSiddhanta` and `PanchangaCalculationSystem.ModernDrikLahiri`.

---

## Installation

### .NET CLI

```bash
dotnet add package NepaliPanchanga
```

### Package Manager Console (Visual Studio)

```powershell
Install-Package NepaliPanchanga
```

### PackageReference (`.csproj`)

```xml
<PackageReference Include="NepaliPanchanga" Version="1.0.0" />
```

---

## Requirements

- **Target Frameworks:** `.NET 8.0` and `.NET 10.0`
- **External Dependencies:** None
- **Network Access:** Not required (all calendar conversion and Panchanga calculations run offline)

---

## Quick Start

```csharp
using NepaliPanchanga;
using NepaliPanchanga.Constants;
using NepaliPanchanga.Enums;
using NepaliPanchanga.Models;

var engine = NepaliCalendarEngine.Default;

// 1. Gregorian (AD) <-> Bikram Sambat (BS)
NepaliDate bs = engine.ToNepaliDate(new DateOnly(2026, 12, 1));
DateOnly ad = engine.ToGregorianDate(2083, 8, 15);
string formattedNp = engine.FormatBsDate(bs, CalendarNumeralMode.Nepali);

// 2. Daily Panchanga (Kathmandu, Surya Siddhanta)
PanchangaInfo panchanga = engine.GetPanchanga(new DateOnly(2026, 12, 1));

// 3. Detailed Solar-Day Panchanga for Pokhara
ObserverLocationPreset pokhara = NepaliCalendarEngine.SearchLocations("Pokhara")[0];
var pokharaEngine = new NepaliCalendarEngine(
    pokhara,
    PanchangaCalculationSystem.NepaliOfficialSuryaSiddhanta);

DetailedPanchangaInfo detailed = pokharaEngine.GetDetailedPanchanga(new DateOnly(2026, 12, 1));
```

---

## Detailed Usage Guide

### A. BS to AD Conversion

```csharp
var engine = NepaliCalendarEngine.Default;

DateOnly gregorianDate = engine.ToGregorianDate(2083, 8, 15);
Console.WriteLine(gregorianDate); // 2026-12-01
```

### B. AD to BS Conversion

```csharp
var engine = NepaliCalendarEngine.Default;

NepaliDate nepaliDate = engine.ToNepaliDate(new DateOnly(2026, 12, 1));
Console.WriteLine(nepaliDate); // 2083-08-15
```

### C. Format Nepali Date

```csharp
var engine = NepaliCalendarEngine.Default;
NepaliDate nepaliDate = new(2083, 8, 15);

string englishDate = engine.FormatBsDate(nepaliDate, CalendarNumeralMode.English);
string nepaliDateText = engine.FormatBsDate(nepaliDate, CalendarNumeralMode.Nepali);
string bothFormats = engine.FormatBsDate(nepaliDate, CalendarNumeralMode.Both);
```

### D. Validate BS Dates

```csharp
var engine = NepaliCalendarEngine.Default;

bool valid = engine.IsValidBsDate(2083, 8, 15);   // true
bool invalid = engine.IsValidBsDate(2083, 8, 32); // false

int daysInMonth = engine.GetDaysInBsMonth(2083, 8); // Days in Mangsir 2083
int daysInYear = engine.GetDaysInBsYear(2083);      // Total days in 2083 BS

if (engine.TryToGregorianDate(new NepaliDate(2083, 8, 15), out DateOnly adDate))
{
    Console.WriteLine(adDate);
}
```

### E. Get Daily Panchanga

```csharp
var engine = NepaliCalendarEngine.Default;
PanchangaInfo info = engine.GetPanchanga(new DateOnly(2026, 12, 1));

Console.WriteLine($"Tithi: {info.FullTithiEn}");
Console.WriteLine($"Nakshatra: {info.NakshatraEn}");
Console.WriteLine($"Yoga: {info.YogaEn}, Karana: {info.KaranaEn}");
Console.WriteLine($"Sunrise: {info.Sunrise}, Sunset: {info.Sunset}");
Console.WriteLine($"Rahu Kalam: {info.RahuKalam}");
```

### F. Get Detailed Panchanga

```csharp
var engine = NepaliCalendarEngine.Default;
DetailedPanchangaInfo detailed = engine.GetDetailedPanchanga(new DateOnly(2026, 12, 1));

Console.WriteLine($"Next Sunrise: {detailed.NextSunrise}");
Console.WriteLine($"Tithi windows: {detailed.TithiWindows.Count}");
Console.WriteLine($"Day Choghadiya slots: {detailed.DayChoghadiya.Count}");
Console.WriteLine($"Night Choghadiya slots: {detailed.NightChoghadiya.Count}");
Console.WriteLine($"Planetary Horas: {detailed.HoraSlots.Count}");
Console.WriteLine($"Lagna transits: {detailed.LagnaSlots.Count}");
```

### G. Observer Locations

```csharp
// All built-in locations (77 districts + diaspora)
IReadOnlyList<ObserverLocationPreset> all = NepaliCalendarEngine.GetAllLocations();

// Search by city, district, or province
IReadOnlyList<ObserverLocationPreset> kaski = NepaliCalendarEngine.SearchLocations("Pokhara");
IReadOnlyList<ObserverLocationPreset> koshi = NepaliCalendarEngine.SearchLocations("Koshi");

// Create an engine for a specific location
var pokharaEngine = new NepaliCalendarEngine(kaski[0]);
```

### H. Calculation Systems

```csharp
ObserverLocationPreset kathmandu = NepaliCalendarEngine.GetAllLocations()[0];

var suryaEngine = new NepaliCalendarEngine(
    kathmandu,
    PanchangaCalculationSystem.NepaliOfficialSuryaSiddhanta);

var drikEngine = new NepaliCalendarEngine(
    kathmandu,
    PanchangaCalculationSystem.ModernDrikLahiri);
```

- `NepaliOfficialSuryaSiddhanta`: Aligns solar/lunar positions with UT while applying the traditional Surya Siddhanta precession rate (54″/year) calibrated to the Bija-corrected epoch.
- `ModernDrikLahiri`: Converts UT to Terrestrial Time (TT) using $\Delta T$ and applies the Lahiri (Chitrapaksha) Ayanamsa.

### I. Custom Engine Configuration

```csharp
var customLocation = new ObserverLocationPreset(
    Name: "Custom Observatory",
    Latitude: 27.7172,
    Longitude: 85.3240,
    ElevationMeters: 1400,
    TimeZoneId: "Nepal Standard Time",
    FallbackOffsetHours: 5.75,
    Region: "Bagmati");

var customEngine = new NepaliCalendarEngine(
    location: customLocation,
    calculationSystem: PanchangaCalculationSystem.ModernDrikLahiri,
    dataProvider: null); // Uses EmbeddedBsDataProvider when null
```

### J. Error Handling

```csharp
var engine = NepaliCalendarEngine.Default;

try
{
    DateOnly ad = engine.ToGregorianDate(1800, 1, 1);
}
catch (DateConversionException ex)
{
    Console.WriteLine($"Conversion error ({ex.ParamName}): {ex.Message}");
}

// Or use non-throwing Try* methods:
if (!engine.TryToGregorianDate(new NepaliDate(1800, 1, 1), out _))
{
    Console.WriteLine("Date is outside the supported 1901–2199 BS range.");
}
```

---

## Supported Date Range

- **Bikram Sambat (BS):** `1901-01-01 BS` to `2199-12-30 BS`
- **Gregorian (AD):** `1844-04-11` to `2143-04-15` (`109,212` days)
- **Astronomical Panchanga:** Computed algorithmically for any Gregorian date; when a date falls outside the BS dataset range, Panchanga calculations still run using an approximate BS year fallback.

---

## Architecture Overview

```text
Calendar/       Date conversion, astronomical Panchanga, and recurrence services
Constants/      Nepali/English calendar names, Devanagari digits, 77 district presets
Data/           Embedded nepali-bs-data.json (1901–2199 BS)
Enums/          Calculation systems, numeral modes, holiday & recurrence enums
Interfaces/     Service abstractions (IDateConverterService, IPanchangaService, etc.)
Models/         NepaliDate, PanchangaInfo, DetailedPanchangaInfo, AppSettings, etc.
Providers/      EmbeddedBsDataProvider
NepaliCalendarEngine.cs
```

---

## Troubleshooting / FAQ

- **Does it require internet?** No. All conversions and Panchanga calculations run 100% offline.
- **Why do `NepaliOfficialSuryaSiddhanta` and `ModernDrikLahiri` differ slightly?** They use different ayanamsa (precession) models and time-scale conventions (UT vs. TT with $\Delta T$), which can shift Tithi/Nakshatra transition boundaries by several minutes.
- **How do I use it in ASP.NET Core or WPF?** Register `NepaliCalendarEngine.Default` (or a configured instance) as a singleton service, or call `NepaliCalendarEngine.Default` directly.

---

## Contributing

1. Fork the repository: https://github.com/maheshdharhari/nepali-panchanga
2. Create a feature branch.
3. Build and verify: `dotnet build --configuration Release`
4. Submit a pull request.

---

## License

Licensed under the [MIT License](https://opensource.org/licenses/MIT).

---

## Author & Links

**Mahesh Kumar Yadav**

- GitHub: https://github.com/maheshdharhari
- Repository: https://github.com/maheshdharhari/nepali-panchanga
- Documentation: https://nepalipanchanga.maheshyadav.com.np/
- NuGet: https://www.nuget.org/packages/NepaliPanchanga
