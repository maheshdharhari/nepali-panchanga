# NepaliPanchanga

Zero-dependency .NET library for **offline Bikram Sambat (BS) ↔ Gregorian (AD) date conversion** (`1901–2199 BS`, `109,212` days) and **astronomical Nepali Panchanga** calculations.

## Installation

```bash
dotnet add package NepaliPanchanga
```

## Quick Start

```csharp
using NepaliPanchanga;
using NepaliPanchanga.Enums;
using NepaliPanchanga.Models;

var cal = NepaliCalendarEngine.Default;

// 1. Gregorian (AD) <-> Bikram Sambat (BS)
NepaliDate bs = cal.ToNepaliDate(new DateOnly(2026, 12, 1));
DateOnly ad = cal.ToGregorianDate(2083, 8, 15);
string formattedNp = cal.FormatBsDate(bs, CalendarNumeralMode.Nepali);

// 2. Daily Panchanga (Tithi, Nakshatra, Yoga, Karana, Sunrise/Sunset, Rahu Kaal)
PanchangaInfo panchang = cal.GetPanchanga(new DateOnly(2026, 12, 1));

// 3. Detailed Solar-Day Panchanga for any of Nepal's 77 districts
ObserverLocation pokhara = cal.SearchLocations("Pokhara")[0];
DetailedPanchangaInfo detailed = cal.GetDetailedPanchanga(
    new DateOnly(2026, 12, 1),
    pokhara,
    PanchangaCalculationSystem.NepaliOfficialSuryaSiddhanta);
```

## Features

- **Zero External Dependencies:** Self-contained `1901–2199 BS` dataset embedded directly in the assembly.
- **Exact BS ↔ AD Conversion:** Dataset-backed with startup continuity validation and zero silent approximations.
- **Astronomical Panchanga Engine:** Computes Tithi, Nakshatra, Yoga, Karana, transition end times, Sunrise/Sunset, Moonrise/Moonset, Rahu/Yamaganda/Gulika Kalam, Abhijit/Brahma/Dur Muhurta, Day & Night Choghadiya, 24 Planetary Horas, and Lagna transits.
- **77 Districts of Nepal + Diaspora Presets:** Built-in coordinates, elevation, and timezones via `ObserverLocations`.
- **Dual Calculation Modes:** `NepaliOfficialSuryaSiddhanta` and `ModernDrikLahiri`.
