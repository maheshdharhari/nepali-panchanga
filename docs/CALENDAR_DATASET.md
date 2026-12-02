# Bikram Sambat Calendar Dataset Documentation

## Overview

The Nepali Calendar desktop application uses a verified, table-driven Bikram Sambat (BS) month-length dataset rather than a fixed-offset approximation. Because BS months vary irregularly between 29 and 32 days according to solar-sidereal sankranti timings published by the Nepal Panchanga Nirnayak Samiti, exact lookup tables are required for accurate conversion.

## Provenance, Version & License

- **Dataset Version:** `1.0.0`
- **Primary Source:** `bahadurbaniya/Date-Converter-Bikram-Sambat-to-English-Date` (`Lookup.java`, MIT License)
- **Cross-Verification:**
  - Cross-checked against `askbuddie/bikram-sambat` (MIT License) for 1975–2100 BS.
  - Anchor dates for 2081–2083 BS (e.g., `2082-07-13 BS = 2025-10-30 AD`, `2083-08-09 BS = 2026-11-25 AD`) verified against published Nepal Panchanga / Hamro Patro calendars.
  - Year-to-year continuity invariant (`StartDate(Y) + Sum(MonthDays(Y)) == StartDate(Y + 1)`) verified with **0 mismatches** across all 126 years (1975–2100 BS).
- **License:** MIT License

## Supported Date Range

- **Nepali (BS):** `1975-01-01 BS` (1 Baisakh 1975) to `2100-12-30 BS` (30 Chaitra 2100) — **126 BS years / 46,021 days**
- **Gregorian (AD):** `1918-04-13 AD` to `2044-04-12 AD`

## Provider Abstraction & Validation Policy

- All lookups flow through `INepaliCalendarDataProvider` (`EmbeddedNepaliCalendarDataProvider` by default, loading `Data/nepali-bs-data.json` with optional local cache override).
- Dates outside the verified range raise `DateConversionException` (or return `false` with a descriptive error from `TryConvert...`).
- **No silent approximations** are ever performed outside the supported range.
- Exhaustive round-trip verification (`BS -> AD -> BS` and `AD -> BS -> AD`) is enforced across every single day in the dataset by `BsAdConversionTests`.
