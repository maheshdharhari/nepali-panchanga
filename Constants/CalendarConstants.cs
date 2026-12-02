using System.Text;

namespace NepaliPanchanga.Constants;

/// <summary>
/// Canonical Nepali calendar names, Devanagari numerals, and Panchanga nomenclature.
/// </summary>
public static class CalendarConstants
{
    /// <summary>English names of the 12 Bikram Sambat months (Baisakh through Chaitra).</summary>
    public static readonly IReadOnlyList<string> NepaliMonthsEn =
    [
        "Baisakh", "Jestha", "Ashadh", "Shrawan",
        "Bhadra", "Ashwin", "Kartik", "Mangsir",
        "Poush", "Magh", "Falgun", "Chaitra"
    ];

    /// <summary>Nepali Devanagari names of the 12 Bikram Sambat months.</summary>
    public static readonly IReadOnlyList<string> NepaliMonthsNp =
    [
        "बैशाख", "जेठ", "असार", "साउन",
        "भदौ", "असोज", "कात्तिक", "मंसिर",
        "पुष", "माघ", "फागुन", "चैत"
    ];

    /// <summary>Three-letter English abbreviations for the 12 Gregorian months.</summary>
    public static readonly IReadOnlyList<string> EnglishMonthsShort =
    [
        "Jan", "Feb", "Mar", "Apr", "May", "Jun",
        "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"
    ];

    /// <summary>Full English names for the 12 Gregorian months.</summary>
    public static readonly IReadOnlyList<string> EnglishMonthsFull =
    [
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
    ];

    /// <summary>Nepali Devanagari transliterations for the 12 Gregorian months.</summary>
    public static readonly IReadOnlyList<string> EnglishMonthsNp =
    [
        "जनवरी", "फेब्रुअरी", "मार्च", "अप्रिल", "मे", "जुन",
        "जुलाई", "अगस्ट", "सेप्टेम्बर", "अक्टोबर", "नोभेम्बर", "डिसेम्बर"
    ];

    /// <summary>Three-letter English weekday abbreviations (Sunday through Saturday).</summary>
    public static readonly IReadOnlyList<string> WeekdaysShortEn =
        ["Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"];

    /// <summary>Full English weekday names (Sunday through Saturday).</summary>
    public static readonly IReadOnlyList<string> WeekdaysFullEn =
        ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];

    /// <summary>Short Nepali Devanagari weekday names (Sunday through Saturday).</summary>
    public static readonly IReadOnlyList<string> WeekdaysShortNp =
        ["रवि", "सोम", "मंगल", "बुध", "बिही", "शुक्र", "शनि"];

    /// <summary>Full Nepali Devanagari weekday names (Sunday through Saturday).</summary>
    public static readonly IReadOnlyList<string> WeekdaysFullNp =
        ["आइतबार", "सोमबार", "मंगलबार", "बुधबार", "बिहीबार", "शुक्रबार", "शनिबार"];

    /// <summary>English names of the 30 lunar Tithis (15 Shukla Paksha followed by 15 Krishna Paksha).</summary>
    public static readonly IReadOnlyList<string> TithisEn =
    [
        "Pratipada", "Dwitiya", "Tritiya", "Chaturthi", "Panchami",
        "Shashthi", "Saptami", "Ashtami", "Navami", "Dashami",
        "Ekadashi", "Dwadashi", "Trayodashi", "Chaturdashi", "Purnima",
        "Pratipada", "Dwitiya", "Tritiya", "Chaturthi", "Panchami",
        "Shashthi", "Saptami", "Ashtami", "Navami", "Dashami",
        "Ekadashi", "Dwadashi", "Trayodashi", "Chaturdashi", "Amavasya"
    ];

    /// <summary>Nepali Devanagari names of the 30 lunar Tithis.</summary>
    public static readonly IReadOnlyList<string> TithisNp =
    [
        "प्रतिपदा", "द्वितीया", "तृतीया", "चतुर्थी", "पञ्चमी",
        "षष्ठी", "सप्तमी", "अष्टमी", "नवमी", "दशमी",
        "एकादशी", "द्वादशी", "त्रयोदशी", "चतुर्दशी", "पूर्णिमा",
        "प्रतिपदा", "द्वितीया", "तृतीया", "चतुर्थी", "पञ्चमी",
        "षष्ठी", "सप्तमी", "अष्टमी", "नवमी", "दशमी",
        "एकादशी", "द्वादशी", "त्रयोदशी", "चतुर्दशी", "औँसी"
    ];

    /// <summary>English names of the 27 lunar Nakshatras (Ashwini through Revati).</summary>
    public static readonly IReadOnlyList<string> NakshatrasEn =
    [
        "Ashwini", "Bharani", "Krittika", "Rohini", "Mrigashira", "Ardra",
        "Punarvasu", "Pushya", "Ashlesha", "Magha", "Purva Phalguni", "Uttara Phalguni",
        "Hasta", "Chitra", "Swati", "Vishakha", "Anuradha", "Jyeshtha",
        "Mula", "Purva Ashadha", "Uttara Ashadha", "Shravana", "Dhanishta", "Shatabhisha",
        "Purva Bhadrapada", "Uttara Bhadrapada", "Revati"
    ];

    /// <summary>Nepali Devanagari names of the 27 lunar Nakshatras.</summary>
    public static readonly IReadOnlyList<string> NakshatrasNp =
    [
        "अश्विनी", "भरणी", "कृत्तिका", "रोहिणी", "मृगशिरा", "आर्द्रा",
        "पुनर्वसु", "पुष्य", "अश्लेषा", "मघा", "पूर्वफाल्गुनी", "उत्तरफाल्गुनी",
        "हस्ता", "चित्रा", "स्वाती", "विशाखा", "अनुराधा", "ज्येष्ठा",
        "मूल", "पूर्वाषाढा", "उत्तराषाढा", "श्रवण", "धनिष्ठा", "शतभिषा",
        "पूर्वभाद्रपदा", "उत्तरभाद्रपदा", "रेवती"
    ];

    /// <summary>English names of the 27 Panchanga Yogas.</summary>
    public static readonly IReadOnlyList<string> YogasEn =
    [
        "Vishkambha", "Priti", "Ayushman", "Saubhagya", "Shobhana", "Atiganda",
        "Sukarma", "Dhriti", "Shula", "Ganda", "Vriddhi", "Dhruva",
        "Vyaghata", "Harshana", "Vajra", "Siddhi", "Vyatipata", "Variyan",
        "Parigha", "Shiva", "Siddha", "Sadhya", "Shubha", "Shukla",
        "Brahma", "Indra", "Vaidhriti"
    ];

    /// <summary>Nepali Devanagari names of the 27 Panchanga Yogas.</summary>
    public static readonly IReadOnlyList<string> YogasNp =
    [
        "विष्कम्भ", "प्रीति", "आयुष्मान्", "सौभाग्य", "शोभन", "अतिगण्ड",
        "सुकर्मा", "धृति", "शूल", "गण्ड", "वृद्धि", "ध्रुव",
        "व्याघात", "हर्षण", "वज्र", "सिद्धि", "व्यतीपात", "वरीयान्",
        "परिघ", "शिव", "सिद्ध", "साध्य", "शुभ", "शुक्ल",
        "ब्रह्म", "इन्द्र", "वैधृति"
    ];

    /// <summary>English names of the 11 Panchanga Karanas (7 movable + 4 fixed).</summary>
    public static readonly IReadOnlyList<string> KaranasEn =
    [
        "Bava", "Balava", "Kaulava", "Taitila", "Garaja", "Vanija", "Vishti",
        "Shakuni", "Chatushpada", "Naga", "Kimstughna"
    ];

    /// <summary>Nepali Devanagari names of the 11 Panchanga Karanas.</summary>
    public static readonly IReadOnlyList<string> KaranasNp =
    [
        "बव", "बालव", "कौलव", "तैतिल", "गर", "वणिज", "विष्टि (भद्रा)",
        "शकुनि", "चतुष्पद", "नाग", "किंस्तुघ्न"
    ];

    /// <summary>Full English names of the 12 zodiac signs (Rashis).</summary>
    public static readonly IReadOnlyList<string> RashisEn =
    [
        "Mesha (Aries)", "Vrishabha (Taurus)", "Mithuna (Gemini)", "Karkata (Cancer)",
        "Simha (Leo)", "Kanya (Virgo)", "Tula (Libra)", "Vrishchika (Scorpio)",
        "Dhanu (Sagittarius)", "Makara (Capricorn)", "Kumbha (Aquarius)", "Meena (Pisces)"
    ];

    /// <summary>Nepali Devanagari names of the 12 zodiac signs (Rashis).</summary>
    public static readonly IReadOnlyList<string> RashisNp =
    [
        "मेष", "वृष", "मिथुन", "कर्कट", "सिंह", "कन्या",
        "तुला", "वृश्चिक", "धनु", "मकर", "कुम्भ", "मीन"
    ];

    /// <summary>Short English names of the 12 zodiac signs (Rashis).</summary>
    public static readonly IReadOnlyList<string> RashisShortEn =
    [
        "Mesh", "Brish", "Mithun", "Karkat", "Simha", "Kanya",
        "Tula", "Brishchik", "Dhanu", "Makar", "Kumbha", "Meen"
    ];

    /// <summary>Chaldean planetary Hora sequence in English starting with Sun (Sunday ruler).</summary>
    public static readonly IReadOnlyList<string> HorasEn =
        ["Sun", "Venus", "Mercury", "Moon", "Saturn", "Jupiter", "Mars"];

    /// <summary>Chaldean planetary Hora sequence in Nepali Devanagari.</summary>
    public static readonly IReadOnlyList<string> HorasNp =
        ["सूर्य", "शुक्र", "बुध", "चन्द्र", "शनि", "गुरु", "मंगल"];

    /// <summary>Traditional activity meanings for each planetary Hora.</summary>
    public static readonly IReadOnlyList<string> HoraMeaningEn =
    [
        "Authority, leadership & vitality",
        "Arts, harmony & comforts",
        "Commerce, study & communication",
        "Travel, calm & intuition",
        "Discipline, structure & persistence",
        "Wisdom, auspicious rites & finance",
        "Action, courage & technical work"
    ];

    /// <summary>English names of the 6 traditional Nepali seasons (Ritus).</summary>
    public static readonly IReadOnlyList<string> RitusEn =
        ["Basanta (Spring)", "Grishma (Summer)", "Varsha (Monsoon)", "Sharad (Autumn)", "Hemanta (Pre-winter)", "Shishira (Winter)"];

    /// <summary>Nepali Devanagari names of the 6 traditional seasons (Ritus).</summary>
    public static readonly IReadOnlyList<string> RitusNp =
        ["वसन्त", "ग्रीष्म", "वर्षा", "शरद", "हेमन्त", "शिशिर"];

    /// <summary>Returns the English or Nepali name of a 1-based Bikram Sambat month (1–12).</summary>
    public static string GetNepaliMonthName(int month, bool nepaliScript) =>
        nepaliScript ? NepaliMonthsNp[month - 1] : NepaliMonthsEn[month - 1];

    /// <summary>Converts an integer to Nepali Devanagari digits.</summary>
    public static string ToDevanagariDigits(int value) =>
        ToDevanagariDigits(value.ToString(System.Globalization.CultureInfo.InvariantCulture));

    /// <summary>Replaces ASCII digits (<c>0</c>–<c>9</c>) in <paramref name="text"/> with Devanagari digits (<c>०</c>–<c>९</c>).</summary>
    public static string ToDevanagariDigits(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;
        var sb = new StringBuilder(text.Length);
        foreach (char c in text)
        {
            sb.Append(c is >= '0' and <= '9' ? (char)('\u0966' + (c - '0')) : c);
        }
        return sb.ToString();
    }

    /// <summary>Replaces Devanagari digits (<c>०</c>–<c>९</c>) in <paramref name="text"/> with ASCII digits (<c>0</c>–<c>9</c>).</summary>
    public static string ToEnglishDigits(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;
        var sb = new StringBuilder(text.Length);
        foreach (char c in text)
        {
            sb.Append(c is >= '\u0966' and <= '\u096F' ? (char)('0' + (c - '\u0966')) : c);
        }
        return sb.ToString();
    }

    /// <summary>Formats an integer as an English ordinal string (e.g., <c>1st</c>, <c>2nd</c>, <c>3rd</c>, <c>4th</c>).</summary>
    public static string GetOrdinalEn(int number)
    {
        int mod100 = number % 100;
        if (mod100 is >= 11 and <= 13) return $"{number}th";
        return (number % 10) switch
        {
            1 => $"{number}st",
            2 => $"{number}nd",
            3 => $"{number}rd",
            _ => $"{number}th"
        };
    }
}
