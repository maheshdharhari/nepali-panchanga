namespace NepaliPanchanga.Constants;

/// <summary>
/// Predefined observer coordinates and timezones for all 77 districts and major cities of Nepal,
/// along with major diaspora cities.
/// </summary>
/// <param name="Name">Display name of the location (e.g., <c>Kathmandu, Nepal</c>).</param>
/// <param name="Latitude">Geographic latitude in decimal degrees (positive North).</param>
/// <param name="Longitude">Geographic longitude in decimal degrees (positive East).</param>
/// <param name="ElevationMeters">Observer elevation above sea level in meters.</param>
/// <param name="TimeZoneId">Windows or IANA time zone identifier (e.g., <c>Nepal Standard Time</c>).</param>
/// <param name="FallbackOffsetHours">UTC offset in hours used if <paramref name="TimeZoneId"/> cannot be resolved on the host OS.</param>
/// <param name="Region">Province/district or country region label used for display and search filtering.</param>
public sealed record ObserverLocationPreset(
    string Name,
    double Latitude,
    double Longitude,
    double ElevationMeters,
    string TimeZoneId,
    double FallbackOffsetHours,
    string Region = "Nepal");

/// <summary>
/// Provides built-in observer location presets covering all 77 districts of Nepal and major diaspora cities.
/// </summary>
public static class ObserverLocations
{
    private const string Nst = "Nepal Standard Time";
    private const double NstOffset = 5.75;

    /// <summary>
    /// Gets the complete read-only list of built-in observer location presets.
    /// Index 0 is <c>Kathmandu, Nepal</c>.
    /// </summary>
    public static readonly IReadOnlyList<ObserverLocationPreset> Presets =
    [
        // Featured & Provincial Hubs (keep Kathmandu at index 0 for default reset)
        new("Kathmandu, Nepal", 27.7172, 85.3240, 1400, Nst, NstOffset, "Bagmati · Kathmandu"),
        new("Pokhara, Nepal", 28.2096, 83.9856, 827, Nst, NstOffset, "Gandaki · Kaski"),
        new("Biratnagar, Nepal", 26.4525, 87.2718, 80, Nst, NstOffset, "Koshi · Morang"),
        new("Rautahat, Nepal", 27.0130, 85.3130, 125, Nst, NstOffset, "Madhesh · Gaur / Rautahat"),
        new("Nepalgunj, Nepal", 28.0500, 81.6167, 150, Nst, NstOffset, "Lumbini · Banke"),
        new("Janakpur, Nepal", 26.7271, 85.9407, 74, Nst, NstOffset, "Madhesh · Dhanusha"),

        // Koshi Province (Remaining 13 districts + major cities)
        new("Bhojpur, Nepal", 27.1717, 87.0481, 1540, Nst, NstOffset, "Koshi · Bhojpur"),
        new("Dhankuta, Nepal", 26.9833, 87.3333, 1200, Nst, NstOffset, "Koshi · Dhankuta"),
        new("Ilam, Nepal", 26.9094, 87.9267, 1210, Nst, NstOffset, "Koshi · Ilam"),
        new("Jhapa (Bhadrapur), Nepal", 26.5417, 88.0942, 91, Nst, NstOffset, "Koshi · Jhapa"),
        new("Damak (Jhapa), Nepal", 26.6667, 87.7000, 115, Nst, NstOffset, "Koshi · Jhapa"),
        new("Birtamod (Jhapa), Nepal", 26.6430, 87.9910, 125, Nst, NstOffset, "Koshi · Jhapa"),
        new("Khotang (Diktel), Nepal", 27.2139, 86.7897, 1650, Nst, NstOffset, "Koshi · Khotang"),
        new("Okhaldhunga, Nepal", 27.3167, 86.5000, 1720, Nst, NstOffset, "Koshi · Okhaldhunga"),
        new("Panchthar (Phidim), Nepal", 27.1436, 87.7656, 1150, Nst, NstOffset, "Koshi · Panchthar"),
        new("Sankhuwasabha (Khandbari), Nepal", 27.3761, 87.2039, 1050, Nst, NstOffset, "Koshi · Sankhuwasabha"),
        new("Solukhumbu (Salleri), Nepal", 27.5050, 86.5872, 2360, Nst, NstOffset, "Koshi · Solukhumbu"),
        new("Namche Bazaar (Solukhumbu), Nepal", 27.8069, 86.7140, 3440, Nst, NstOffset, "Koshi · Solukhumbu"),
        new("Sunsari (Inaruwa), Nepal", 26.6067, 87.1478, 80, Nst, NstOffset, "Koshi · Sunsari"),
        new("Itahari (Sunsari), Nepal", 26.6646, 87.2718, 110, Nst, NstOffset, "Koshi · Sunsari"),
        new("Dharan (Sunsari), Nepal", 26.8143, 87.2797, 349, Nst, NstOffset, "Koshi · Sunsari"),
        new("Taplejung (Phungling), Nepal", 27.3547, 87.6681, 1780, Nst, NstOffset, "Koshi · Taplejung"),
        new("Terhathum (Myanglung), Nepal", 27.1319, 87.5394, 1520, Nst, NstOffset, "Koshi · Terhathum"),
        new("Udayapur (Gaighat), Nepal", 26.7919, 86.6997, 145, Nst, NstOffset, "Koshi · Udayapur"),

        // Madhesh Province (Remaining 6 districts + major cities)
        new("Bara (Kalaiya), Nepal", 27.0325, 85.0044, 95, Nst, NstOffset, "Madhesh · Bara"),
        new("Mahottari (Jaleshwar), Nepal", 26.6475, 85.8008, 62, Nst, NstOffset, "Madhesh · Mahottari"),
        new("Bardibas (Mahottari), Nepal", 26.9894, 85.8942, 220, Nst, NstOffset, "Madhesh · Mahottari"),
        new("Parsa (Birgunj), Nepal", 27.0104, 84.8770, 80, Nst, NstOffset, "Madhesh · Parsa"),
        new("Saptari (Rajbiraj), Nepal", 26.5419, 86.7467, 76, Nst, NstOffset, "Madhesh · Saptari"),
        new("Sarlahi (Malangwa), Nepal", 26.8569, 85.5581, 82, Nst, NstOffset, "Madhesh · Sarlahi"),
        new("Siraha, Nepal", 26.6542, 86.2089, 80, Nst, NstOffset, "Madhesh · Siraha"),
        new("Lahan (Siraha), Nepal", 26.7172, 86.4828, 110, Nst, NstOffset, "Madhesh · Siraha"),

        // Bagmati Province (Remaining 12 districts + major cities)
        new("Bhaktapur, Nepal", 27.6710, 85.4298, 1340, Nst, NstOffset, "Bagmati · Bhaktapur"),
        new("Chitwan (Bharatpur), Nepal", 27.6833, 84.4333, 208, Nst, NstOffset, "Bagmati · Chitwan"),
        new("Dhading (Dhading Besi), Nepal", 27.9114, 84.8920, 620, Nst, NstOffset, "Bagmati · Dhading"),
        new("Dolakha (Charikot), Nepal", 27.6694, 86.0486, 1970, Nst, NstOffset, "Bagmati · Dolakha"),
        new("Kavrepalanchok (Dhulikhel), Nepal", 27.6221, 85.5428, 1550, Nst, NstOffset, "Bagmati · Kavrepalanchok"),
        new("Banepa (Kavrepalanchok), Nepal", 27.6324, 85.5214, 1460, Nst, NstOffset, "Bagmati · Kavrepalanchok"),
        new("Lalitpur (Patan), Nepal", 27.6588, 85.3247, 1330, Nst, NstOffset, "Bagmati · Lalitpur"),
        new("Makwanpur (Hetauda), Nepal", 27.4284, 85.0322, 465, Nst, NstOffset, "Bagmati · Makwanpur"),
        new("Nuwakot (Bidur), Nepal", 27.9136, 85.1422, 540, Nst, NstOffset, "Bagmati · Nuwakot"),
        new("Ramechhap (Manthali), Nepal", 27.3944, 86.0608, 530, Nst, NstOffset, "Bagmati · Ramechhap"),
        new("Rasuwa (Dhunche), Nepal", 28.1119, 85.2975, 1960, Nst, NstOffset, "Bagmati · Rasuwa"),
        new("Sindhuli (Sindhulimadhi), Nepal", 27.2167, 85.9167, 460, Nst, NstOffset, "Bagmati · Sindhuli"),
        new("Sindhupalchok (Chautara), Nepal", 27.7717, 85.7131, 1418, Nst, NstOffset, "Bagmati · Sindhupalchok"),

        // Gandaki Province (Remaining 10 districts)
        new("Baglung, Nepal", 28.2683, 83.5892, 1020, Nst, NstOffset, "Gandaki · Baglung"),
        new("Gorkha, Nepal", 28.0000, 84.6333, 1080, Nst, NstOffset, "Gandaki · Gorkha"),
        new("Lamjung (Besisahar), Nepal", 28.2342, 84.3769, 760, Nst, NstOffset, "Gandaki · Lamjung"),
        new("Manang (Chame), Nepal", 28.5553, 84.2367, 2650, Nst, NstOffset, "Gandaki · Manang"),
        new("Mustang (Jomsom), Nepal", 28.7806, 83.7222, 2720, Nst, NstOffset, "Gandaki · Mustang"),
        new("Myagdi (Beni), Nepal", 28.3422, 83.5653, 830, Nst, NstOffset, "Gandaki · Myagdi"),
        new("Nawalpur (Kawasoti), Nepal", 27.6431, 84.1228, 175, Nst, NstOffset, "Gandaki · Nawalpur"),
        new("Parbat (Kusma), Nepal", 28.2211, 83.6797, 890, Nst, NstOffset, "Gandaki · Parbat"),
        new("Syangja (Putalibazar), Nepal", 28.0972, 83.8686, 860, Nst, NstOffset, "Gandaki · Syangja"),
        new("Tanahun (Damauli), Nepal", 27.9756, 84.2722, 360, Nst, NstOffset, "Gandaki · Tanahun"),

        // Lumbini Province (Remaining 11 districts + major cities)
        new("Arghakhanchi (Sandhikharka), Nepal", 27.9711, 83.1333, 980, Nst, NstOffset, "Lumbini · Arghakhanchi"),
        new("Bardiya (Gulariya), Nepal", 28.2083, 81.3450, 145, Nst, NstOffset, "Lumbini · Bardiya"),
        new("Dang (Ghorahi), Nepal", 28.0442, 82.4872, 690, Nst, NstOffset, "Lumbini · Dang"),
        new("Tulsipur (Dang), Nepal", 28.1311, 82.2972, 680, Nst, NstOffset, "Lumbini · Dang"),
        new("Eastern Rukum (Rukumkot), Nepal", 28.6094, 82.6203, 1520, Nst, NstOffset, "Lumbini · Eastern Rukum"),
        new("Gulmi (Tamghas), Nepal", 28.0672, 83.2492, 1480, Nst, NstOffset, "Lumbini · Gulmi"),
        new("Kapilvastu (Taulihawa), Nepal", 27.5419, 83.0539, 106, Nst, NstOffset, "Lumbini · Kapilvastu"),
        new("Palpa (Tansen), Nepal", 27.8675, 83.5467, 1340, Nst, NstOffset, "Lumbini · Palpa"),
        new("Parasi (Ramgram), Nepal", 27.5344, 83.6714, 115, Nst, NstOffset, "Lumbini · Parasi"),
        new("Pyuthan (Khalanga), Nepal", 28.1014, 82.8669, 1280, Nst, NstOffset, "Lumbini · Pyuthan"),
        new("Rolpa (Liwang), Nepal", 28.3056, 82.6333, 1410, Nst, NstOffset, "Lumbini · Rolpa"),
        new("Rupandehi (Siddharthanagar), Nepal", 27.5064, 83.4503, 108, Nst, NstOffset, "Lumbini · Rupandehi"),
        new("Butwal (Rupandehi), Nepal", 27.7006, 83.4484, 180, Nst, NstOffset, "Lumbini · Rupandehi"),
        new("Lumbini (Rupandehi), Nepal", 27.4844, 83.2758, 150, Nst, NstOffset, "Lumbini · Rupandehi"),

        // Karnali Province (All 10 districts)
        new("Dailekh, Nepal", 28.8442, 81.7103, 1400, Nst, NstOffset, "Karnali · Dailekh"),
        new("Dolpa (Dunai), Nepal", 28.9436, 82.8936, 2090, Nst, NstOffset, "Karnali · Dolpa"),
        new("Humla (Simikot), Nepal", 29.9697, 81.8256, 2910, Nst, NstOffset, "Karnali · Humla"),
        new("Jajarkot (Khalanga), Nepal", 28.6989, 82.1986, 1280, Nst, NstOffset, "Karnali · Jajarkot"),
        new("Jumla (Chandannath), Nepal", 29.2747, 82.1838, 2360, Nst, NstOffset, "Karnali · Jumla"),
        new("Kalikot (Manma), Nepal", 29.1525, 81.6178, 1790, Nst, NstOffset, "Karnali · Kalikot"),
        new("Mugu (Gamgadhi), Nepal", 29.5469, 82.1489, 2060, Nst, NstOffset, "Karnali · Mugu"),
        new("Salyan (Khalanga), Nepal", 28.3758, 82.1647, 1500, Nst, NstOffset, "Karnali · Salyan"),
        new("Surkhet (Birendranagar), Nepal", 28.6019, 81.6175, 665, Nst, NstOffset, "Karnali · Surkhet"),
        new("Western Rukum (Musikot), Nepal", 28.6344, 82.4706, 1530, Nst, NstOffset, "Karnali · Western Rukum"),

        // Sudurpashchim Province (All 9 districts + major cities)
        new("Achham (Mangalsen), Nepal", 29.1394, 81.2508, 1340, Nst, NstOffset, "Sudurpashchim · Achham"),
        new("Baitadi (Dasharathchand), Nepal", 29.5356, 80.4197, 1630, Nst, NstOffset, "Sudurpashchim · Baitadi"),
        new("Bajhang (Chainpur), Nepal", 29.5517, 81.1967, 1300, Nst, NstOffset, "Sudurpashchim · Bajhang"),
        new("Bajura (Martadi), Nepal", 29.4578, 81.4733, 1590, Nst, NstOffset, "Sudurpashchim · Bajura"),
        new("Dadeldhura (Amargadhi), Nepal", 29.2986, 80.5839, 1840, Nst, NstOffset, "Sudurpashchim · Dadeldhura"),
        new("Darchula (Khalanga), Nepal", 29.8478, 80.5469, 910, Nst, NstOffset, "Sudurpashchim · Darchula"),
        new("Doti (Dipayal Silgadhi), Nepal", 29.2614, 80.9358, 630, Nst, NstOffset, "Sudurpashchim · Doti"),
        new("Kailali (Dhangadhi), Nepal", 28.6852, 80.6216, 175, Nst, NstOffset, "Sudurpashchim · Kailali"),
        new("Tikapur (Kailali), Nepal", 28.5322, 81.1194, 150, Nst, NstOffset, "Sudurpashchim · Kailali"),
        new("Kanchanpur (Mahendranagar), Nepal", 28.9631, 80.1772, 220, Nst, NstOffset, "Sudurpashchim · Kanchanpur"),

        // International / Diaspora
        new("Sydney, Australia", -33.8688, 151.2093, 20, "AUS Eastern Standard Time", 10.0, "International"),
        new("London, UK", 51.5072, -0.1276, 15, "GMT Standard Time", 0.0, "International"),
        new("New York, USA", 40.7128, -74.0060, 10, "Eastern Standard Time", -5.0, "International"),
        new("Tokyo, Japan", 35.6762, 139.6503, 40, "Tokyo Standard Time", 9.0, "International"),
        new("Doha, Qatar", 25.2854, 51.5310, 10, "Arab Standard Time", 3.0, "International")
    ];

    /// <summary>
    /// Finds an observer location preset by its exact display name (case-insensitive).
    /// </summary>
    /// <param name="name">The location name to search for.</param>
    /// <returns>The matching <see cref="ObserverLocationPreset"/>, or <see langword="null"/> if not found.</returns>
    public static ObserverLocationPreset? FindByName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        string trimmed = name.Trim();
        return Presets.FirstOrDefault(p => string.Equals(p.Name, trimmed, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Filters built-in observer locations by matching <paramref name="query"/> against the location name or region.
    /// </summary>
    /// <param name="query">Case-insensitive search text; returns all presets when <see langword="null"/> or whitespace.</param>
    /// <returns>A read-only list of matching <see cref="ObserverLocationPreset"/> entries.</returns>
    public static IReadOnlyList<ObserverLocationPreset> Filter(string? query)
    {
        if (string.IsNullOrWhiteSpace(query)) return Presets;
        string q = query.Trim();
        return Presets
            .Where(p => p.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
                     || p.Region.Contains(q, StringComparison.OrdinalIgnoreCase))
            .ToArray();
    }
}
