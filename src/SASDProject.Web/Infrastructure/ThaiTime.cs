namespace SASDProject.Web.Infrastructure;

/// <summary>
/// แปลงเวลา UTC จากฐานข้อมูลเป็นเวลาประเทศไทย (UTC+7) และแสดงผลเป็นภาษาไทยแบบ พ.ศ.
/// เขียนเองโดยไม่พึ่ง TimeZone/Culture ของเครื่อง เพื่อให้แสดงผลเหมือนกันทั้งบน Windows และ Docker (Linux)
/// </summary>
public static class ThaiTime
{
    private static readonly TimeSpan ThaiOffset = TimeSpan.FromHours(7);

    private static readonly string[] Months =
    {
        "ม.ค.", "ก.พ.", "มี.ค.", "เม.ย.", "พ.ค.", "มิ.ย.",
        "ก.ค.", "ส.ค.", "ก.ย.", "ต.ค.", "พ.ย.", "ธ.ค."
    };

    /// <summary>ตัวอย่าง: "1 ธ.ค. 2569 21:30 น."</summary>
    public static string Format(DateTime utc)
    {
        var t = ToThai(utc);
        return $"{t.Day} {Months[t.Month - 1]} {t.Year + 543} {t:HH:mm} น.";
    }

    /// <summary>ตัวอย่าง: "เมื่อสักครู่", "5 นาทีที่แล้ว", "3 ชั่วโมงที่แล้ว", "2 วันที่แล้ว" หรือวันที่เต็มถ้าเกิน 7 วัน</summary>
    public static string Relative(DateTime utc)
    {
        var diff = DateTime.UtcNow - DateTime.SpecifyKind(utc, DateTimeKind.Utc);
        if (diff.TotalMinutes < 1) return "เมื่อสักครู่";
        if (diff.TotalHours < 1) return $"{(int)diff.TotalMinutes} นาทีที่แล้ว";
        if (diff.TotalDays < 1) return $"{(int)diff.TotalHours} ชั่วโมงที่แล้ว";
        if (diff.TotalDays < 7) return $"{(int)diff.TotalDays} วันที่แล้ว";
        return Format(utc);
    }

    private static DateTime ToThai(DateTime utc) =>
        DateTime.SpecifyKind(utc, DateTimeKind.Utc).Add(ThaiOffset);
}
