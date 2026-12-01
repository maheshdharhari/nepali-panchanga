using System.Text;

namespace NepaliPanchanga.Constants;

/// <summary>
/// Canonical Nepali calendar names, Devanagari numerals, and Panchanga nomenclature.
/// </summary>
public static class CalendarConstants
{
    public static readonly IReadOnlyList<string> NepaliMonthsEn =
    [
        "Baisakh", "Jestha", "Ashadh", "Shrawan",
        "Bhadra", "Ashwin", "Kartik", "Mangsir",
        "Poush", "Magh", "Falgun", "Chaitra"
    ];

    public static readonly IReadOnlyList<string> NepaliMonthsNp =
    [
        "बैशाख", "जेठ", "असार", "साउन",
        "भदौ", "असोज", "कात्तिक", "मंसिर",
        "पुष", "माघ", "फागुन", "चैत"
    ];

    public static readonly IReadOnlyList<string> EnglishMonthsShort =
    [
        "Jan", "Feb", "Mar", "Apr", "May", "Jun",
        "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"
    ];

    public static readonly IReadOnlyList<string> EnglishMonthsFull =
    [
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
    ];

    public static readonly IReadOnlyList<string> EnglishMonthsNp =
    [
        "जनवरी", "फेब्रुअरी", "मार्च", "अप्रिल", "मे", "जुन",
        "जुलाई", "अगस्ट", "सेप्टेम्बर", "अक्टोबर", "नोभेम्बर", "डिसेम्बर"
    ];

    public static readonly IReadOnlyList<string> WeekdaysShortEn =
        ["Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"];

    public static readonly IReadOnlyList<string> WeekdaysFullEn =
        ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];

    public static readonly IReadOnlyList<string> WeekdaysShortNp =
        ["रवि", "सोम", "मंगल", "बुध", "बिही", "शुक्र", "शनि"];

    public static readonly IReadOnlyList<string> WeekdaysFullNp =
        ["आइतबार", "सोमबार", "मंगलबार", "बुधबार", "बिहीबार", "शुक्रबार", "शनिबार"];

    public static readonly IReadOnlyList<string> TithisEn =
    [
        "Pratipada", "Dwitiya", "Tritiya", "Chaturthi", "Panchami",
        "Shashthi", "Saptami", "Ashtami", "Navami", "Dashami",
        "Ekadashi", "Dwadashi", "Trayodashi", "Chaturdashi", "Purnima",
        "Pratipada", "Dwitiya", "Tritiya", "Chaturthi", "Panchami",
        "Shashthi", "Saptami", "Ashtami", "Navami", "Dashami",
        "Ekadashi", "Dwadashi", "Trayodashi", "Chaturdashi", "Amavasya"
    ];

    public static readonly IReadOnlyList<string> TithisNp =
    [
        "प्रतिपदा", "द्वितीया", "तृतीया", "चतुर्थी", "पञ्चमी",
        "षष्ठी", "सप्तमी", "अष्टमी", "नवमी", "दशमी",
        "एकादशी", "द्वादशी", "त्रयोदशी", "चतुर्दशी", "पूर्णिमा",
        "प्रतिपदा", "द्वितीया", "तृतीया", "चतुर्थी", "पञ्चमी",
        "षष्ठी", "सप्तमी", "अष्टमी", "नवमी", "दशमी",
        "एकादशी", "द्वादशी", "त्रयोदशी", "चतुर्दशी", "औँसी"
    ];

    public static readonly IReadOnlyList<string> NakshatrasEn =
    [
        "Ashwini", "Bharani", "Krittika", "Rohini", "Mrigashira", "Ardra",
        "Punarvasu", "Pushya", "Ashlesha", "Magha", "Purva Phalguni", "Uttara Phalguni",
        "Hasta", "Chitra", "Swati", "Vishakha", "Anuradha", "Jyeshtha",
        "Mula", "Purva Ashadha", "Uttara Ashadha", "Shravana", "Dhanishta", "Shatabhisha",
        "Purva Bhadrapada", "Uttara Bhadrapada", "Revati"
    ];

    public static readonly IReadOnlyList<string> NakshatrasNp =
    [
        "अश्विनी", "भरणी", "कृत्तिका", "रोहिणी", "मृगशिरा", "आर्द्रा",
        "पुनर्वसु", "पुष्य", "अश्लेषा", "मघा", "पूर्वफाल्गुनी", "उत्तरफाल्गुनी",
        "हस्ता", "चित्रा", "स्वाती", "विशाखा", "अनुराधा", "ज्येष्ठा",
        "मूल", "पूर्वाषाढा", "उत्तराषाढा", "श्रवण", "धनिष्ठा", "शतभिषा",
        "पूर्वभाद्रपदा", "उत्तरभाद्रपदा", "रेवती"
    ];

    public static readonly IReadOnlyList<string> YogasEn =
    [
        "Vishkambha", "Priti", "Ayushman", "Saubhagya", "Shobhana", "Atiganda",
        "Sukarma", "Dhriti", "Shula", "Ganda", "Vriddhi", "Dhruva",
        "Vyaghata", "Harshana", "Vajra", "Siddhi", "Vyatipata", "Variyan",
        "Parigha", "Shiva", "Siddha", "Sadhya", "Shubha", "Shukla",
        "Brahma", "Indra", "Vaidhriti"
    ];

    public static readonly IReadOnlyList<string> YogasNp =
    [
        "विष्कम्भ", "प्रीति", "आयुष्मान्", "सौभाग्य", "शोभन", "अतिगण्ड",
        "सुकर्मा", "धृति", "शूल", "गण्ड", "वृद्धि", "ध्रुव",
        "व्याघात", "हर्षण", "वज्र", "सिद्धि", "व्यतीपात", "वरीयान्",
        "परिघ", "शिव", "सिद्ध", "साध्य", "शुभ", "शुक्ल",
        "ब्रह्म", "इन्द्र", "वैधृति"
    ];

    public static readonly IReadOnlyList<string> KaranasEn =
    [
        "Bava", "Balava", "Kaulava", "Taitila", "Garaja", "Vanija", "Vishti",
        "Shakuni", "Chatushpada", "Naga", "Kimstughna"
    ];

    public static readonly IReadOnlyList<string> KaranasNp =
    [
        "बव", "बालव", "कौलव", "तैतिल", "गर", "वणिज", "विष्टि (भद्रा)",
        "शकुनि", "चतुष्पद", "नाग", "किंस्तुघ्न"
    ];

    public static readonly IReadOnlyList<string> RashisEn =
    [
        "Mesha (Aries)", "Vrishabha (Taurus)", "Mithuna (Gemini)", "Karkata (Cancer)",
        "Simha (Leo)", "Kanya (Virgo)", "Tula (Libra)", "Vrishchika (Scorpio)",
        "Dhanu (Sagittarius)", "Makara (Capricorn)", "Kumbha (Aquarius)", "Meena (Pisces)"
    ];

    public static readonly IReadOnlyList<string> RashisNp =
    [
        "मेष", "वृष", "मिथुन", "कर्कट", "सिंह", "कन्या",
        "तुला", "वृश्चिक", "धनु", "मकर", "कुम्भ", "मीन"
    ];

    public static readonly IReadOnlyList<string> RashisShortEn =
    [
        "Mesh", "Brish", "Mithun", "Karkat", "Simha", "Kanya",
        "Tula", "Brishchik", "Dhanu", "Makar", "Kumbha", "Meen"
    ];

    // Chaldean planetary hora sequence starting with Sun (Sunday ruler)
    public static readonly IReadOnlyList<string> HorasEn =
        ["Sun", "Venus", "Mercury", "Moon", "Saturn", "Jupiter", "Mars"];

    public static readonly IReadOnlyList<string> HorasNp =
        ["सूर्य", "शुक्र", "बुध", "चन्द्र", "शनि", "गुरु", "मंगल"];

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

    public static readonly IReadOnlyList<string> RitusEn =
        ["Basanta (Spring)", "Grishma (Summer)", "Varsha (Monsoon)", "Sharad (Autumn)", "Hemanta (Pre-winter)", "Shishira (Winter)"];

    public static readonly IReadOnlyList<string> RitusNp =
        ["वसन्त", "ग्रीष्म", "वर्षा", "शरद", "हेमन्त", "शिशिर"];

    public static string GetNepaliMonthName(int month, bool nepaliScript) =>
        nepaliScript ? NepaliMonthsNp[month - 1] : NepaliMonthsEn[month - 1];

    public static string ToDevanagariDigits(int value) =>
        ToDevanagariDigits(value.ToString(System.Globalization.CultureInfo.InvariantCulture));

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
