using Microsoft.EntityFrameworkCore;
using SASDProject.DataAccess.Entities;

namespace SASDProject.DataAccess.Seed;

/// <summary>
/// ใส่ข้อมูลจำลองเริ่มต้น (Seed Data) เพื่อให้เปิดเว็บครั้งแรกแล้วมีห้อง กระทู้ ความเห็น และแท็กพร้อมเดโม่ทันที
/// จะทำงานเฉพาะตอนที่ฐานข้อมูลยังว่างอยู่ (ยังไม่มีห้องใดเลย) จึงรันซ้ำได้อย่างปลอดภัย
///
/// บัญชีทดลองที่สร้างให้ (รหัสผ่านเดียวกันทุกบัญชี: Demo@1234)
///   admin   (ผู้ดูแลระบบ)
///   somchai (สมาชิก)
///   suda    (สมาชิก)
///   nattapong (สมาชิก)
/// </summary>
public static class DataSeeder
{
    public const string DemoPassword = "Demo@1234";

    /// <param name="db">DbContext ที่เชื่อมฐานข้อมูลแล้ว</param>
    /// <param name="hashPassword">
    /// ฟังก์ชัน Hash รหัสผ่าน ส่งมาจากชั้น API (ใช้ PasswordHasher ตัวเดียวกับตอนสมัครสมาชิก)
    /// ทำให้ชั้น Data Access ไม่ต้องรู้ว่าใช้อัลกอริทึม Hash แบบไหน
    /// </param>
    public static async Task SeedAsync(AppDbContext db, Func<string, string> hashPassword)
    {
        if (await db.Rooms.AnyAsync())
        {
            return; // มีข้อมูลแล้ว ไม่ต้อง Seed ซ้ำ
        }

        var now = DateTime.UtcNow;
        var passwordHash = hashPassword(DemoPassword);

        // ---------- ผู้ใช้ ----------
        var admin = new User { Username = "admin", Email = "admin@sasd-webboard.local", DisplayName = "ผู้ดูแลระบบ", Role = UserRole.Admin, PasswordHash = passwordHash, CreatedAt = now.AddDays(-30) };
        var somchai = new User { Username = "somchai", Email = "somchai@sasd-webboard.local", DisplayName = "สมชาย ใจดี", PasswordHash = passwordHash, CreatedAt = now.AddDays(-25) };
        var suda = new User { Username = "suda", Email = "suda@sasd-webboard.local", DisplayName = "สุดา รักเรียน", PasswordHash = passwordHash, CreatedAt = now.AddDays(-20) };
        var nattapong = new User { Username = "nattapong", Email = "nattapong@sasd-webboard.local", DisplayName = "ณัฐพงศ์ Dev", PasswordHash = passwordHash, CreatedAt = now.AddDays(-15) };
        db.Users.AddRange(admin, somchai, suda, nattapong);

        // ---------- ห้อง (One-to-Many กับกระทู้) ----------
        var tech = new Room { Name = "ห้องเทคโนโลยี", Slug = "technology", Description = "พูดคุยเรื่องคอมพิวเตอร์ มือถือ การเขียนโปรแกรม และ Gadget", Icon = "bi-cpu", DisplayOrder = 1, CreatedAt = now.AddDays(-30) };
        var general = new Room { Name = "ห้องพูดคุยทั่วไป", Slug = "general", Description = "สนทนาเรื่องทั่วไป ชีวิตประจำวัน แลกเปลี่ยนความคิดเห็น", Icon = "bi-chat-dots", DisplayOrder = 2, CreatedAt = now.AddDays(-30) };
        var study = new Room { Name = "ห้องการเรียน", Slug = "study", Description = "ถามตอบเรื่องเรียน การบ้าน การสอบ และเทคนิคการเรียน", Icon = "bi-mortarboard", DisplayOrder = 3, CreatedAt = now.AddDays(-30) };
        var entertainment = new Room { Name = "ห้องบันเทิง", Slug = "entertainment", Description = "หนัง ซีรีส์ เพลง เกม และงานอดิเรก", Icon = "bi-film", DisplayOrder = 4, CreatedAt = now.AddDays(-30) };
        db.Rooms.AddRange(tech, general, study, entertainment);

        // ---------- แท็ก (Many-to-Many กับกระทู้) ----------
        var tQuestion = new Tag { Name = "คำถาม" };
        var tReview = new Tag { Name = "รีวิว" };
        var tNews = new Tag { Name = "ข่าวสาร" };
        var tTips = new Tag { Name = "แนะนำ" };
        var tDotnet = new Tag { Name = "dotnet" };
        var tHelp = new Tag { Name = "ช่วยด้วย" };
        db.Tags.AddRange(tQuestion, tReview, tNews, tTips, tDotnet, tHelp);

        // ---------- กระทู้ ----------
        var t1 = NewTopic("ยินดีต้อนรับสู่ SASD Webboard! กติกาการใช้งาน", general, admin, now.AddDays(-14), pinned: true, views: 320,
            "สวัสดีทุกคนครับ ยินดีต้อนรับสู่เว็บบอร์ดของเรา\n\nกติกาง่าย ๆ:\n1. สุภาพต่อกัน ไม่ใช้คำหยาบ\n2. ตั้งกระทู้ให้ตรงห้อง และติดแท็กให้เหมาะสม\n3. ห้ามโพสต์ข้อมูลส่วนตัวของผู้อื่น\n\nขอให้สนุกกับการพูดคุยครับ",
            tNews);
        var t2 = NewTopic("แนะนำโน้ตบุ๊กสำหรับเขียนโปรแกรม งบไม่เกิน 35,000 บาท", tech, somchai, now.AddDays(-6), pinned: false, views: 154,
            "กำลังจะซื้อโน้ตบุ๊กไว้เขียนโปรแกรม ใช้ Visual Studio, Docker และเปิด Chrome หลายแท็บ\nงบประมาณไม่เกิน 35,000 บาท ควรเลือกรุ่นไหนดีครับ แรม 16GB พอไหม",
            tQuestion, tTips);
        var t3 = NewTopic("รีวิว .NET 10 หลังใช้งานจริง 1 เดือน", tech, nattapong, now.AddDays(-4), pinned: false, views: 98,
            "ย้ายโปรเจกต์จาก .NET 8 มา .NET 10 แล้วรู้สึกว่า:\n- Build เร็วขึ้นชัดเจน\n- EF Core 10 รองรับ ExecuteUpdate/ExecuteDelete ได้ดีมาก\n- Minimal API กับ Controller ใช้ร่วมกันได้สะดวก\n\nใครย้ายแล้วเจอปัญหาอะไรบ้าง มาแชร์กันครับ",
            tReview, tDotnet);
        var t4 = NewTopic("EF Core ทำ Self-Referencing (คอมเมนต์ซ้อนคอมเมนต์) ยังไงครับ", study, suda, now.AddDays(-3), pinned: false, views: 76,
            "ทำโปรเจกต์ Webboard ส่งอาจารย์ อยากให้ตอบกลับความเห็นซ้อนกันได้หลายชั้นแบบ Pantip ต้องออกแบบตารางยังไงครับ",
            tQuestion, tDotnet, tHelp);
        var t5 = NewTopic("เทคนิคอ่านหนังสือสอบให้จำได้นาน", study, suda, now.AddDays(-2), pinned: false, views: 61,
            "แชร์เทคนิคที่ใช้แล้วได้ผล: อ่านแบบ Active Recall + Spaced Repetition, สรุปเป็น Mind Map และสอนเพื่อนให้ฟัง\nใครมีเทคนิคอื่นมาแชร์กันได้นะคะ",
            tTips);
        var t6 = NewTopic("ซีรีส์ไทยเรื่องไหนน่าดูช่วงนี้บ้าง", entertainment, somchai, now.AddDays(-1), pinned: false, views: 40,
            "ช่วงนี้ว่าง ๆ อยากหาซีรีส์ไทยดูต่อเนื่อง ชอบแนวสืบสวนหรือดราม่า มีเรื่องไหนแนะนำบ้างครับ",
            tQuestion, tReview);
        var t7 = NewTopic("ประกาศ: ปรับปรุงระบบค้นหากระทู้", general, admin, now.AddHours(-20), pinned: false, views: 25,
            "ตอนนี้สามารถค้นหากระทู้จากหัวข้อและเนื้อหาได้แล้ว และกดที่แท็กเพื่อกรองกระทู้ได้ทันทีครับ",
            tNews);
        var t8 = NewTopic("Docker กับ Render.com Deploy ฟรีได้จริงไหม", tech, nattapong, now.AddHours(-6), pinned: false, views: 12,
            "อยากเอาเว็บ ASP.NET Core ขึ้นออนไลน์ฟรีเพื่อพรีเซนต์ ใช้ Render.com คู่กับฐานข้อมูล Neon.tech ได้ไหมครับ ใครเคยทำบ้าง",
            tQuestion, tDotnet);
        db.Topics.AddRange(t1, t2, t3, t4, t5, t6, t7, t8);

        // ---------- ความเห็น (รวม Nested Comment) ----------
        var c1 = NewComment(t2, nattapong, null, now.AddDays(-6).AddHours(2), "แนะนำแรม 16GB ขั้นต่ำครับ ถ้าใช้ Docker ด้วย 32GB จะสบายกว่า");
        var c2 = NewComment(t2, suda, c1, now.AddDays(-6).AddHours(3), "32GB เกินงบไหมคะ ในงบนี้หาได้ไหม");
        var c3 = NewComment(t2, nattapong, c2, now.AddDays(-6).AddHours(4), "หาได้ครับ บางรุ่นใส่แรมเพิ่มเองได้ ซื้อ 16GB แล้วอัปเกรดทีหลังก็ได้");
        var c4 = NewComment(t2, admin, null, now.AddDays(-5), "เลือกรุ่นที่จอเป็น IPS และ SSD อย่างน้อย 512GB ด้วยนะครับ");
        var c5 = NewComment(t4, nattapong, null, now.AddDays(-3).AddHours(1), "ใส่คอลัมน์ ParentCommentId (nullable) ชี้กลับไปที่ตาราง Comments เองครับ แล้วตั้งค่าใน Fluent API ด้วย HasOne(c => c.ParentComment).WithMany(c => c.Replies)");
        var c6 = NewComment(t4, suda, c5, now.AddDays(-3).AddHours(2), "ขอบคุณค่ะ แล้วตอนดึงข้อมูลต้อง Include ซ้อนกันหลายชั้นไหมคะ");
        var c7 = NewComment(t4, nattapong, c6, now.AddDays(-3).AddHours(3), "ไม่ต้องครับ ดึงความเห็นทั้งหมดของกระทู้มาครั้งเดียว แล้วประกอบเป็นต้นไม้ในโค้ด C# จะเร็วกว่า");
        var c8 = NewComment(t3, somchai, null, now.AddDays(-4).AddHours(5), "เห็นด้วยครับ Build เร็วขึ้นจริง");
        var c9 = NewComment(t5, somchai, null, now.AddDays(-2).AddHours(1), "Pomodoro 25 นาทีพัก 5 นาทีก็ช่วยได้เยอะครับ");
        var c10 = NewComment(t1, suda, null, now.AddDays(-13), "รับทราบค่ะ");
        var c11 = NewComment(t8, admin, null, now.AddHours(-5), "ได้ครับ ใช้ Dockerfile Deploy บน Render แบบ Free Instance และต่อ Neon ผ่าน Connection String");
        var c12 = NewComment(t8, nattapong, c11, now.AddHours(-4), "ขอบคุณครับ เดี๋ยวลองทำตามดู");
        db.Comments.AddRange(c1, c2, c3, c4, c5, c6, c7, c8, c9, c10, c11, c12);

        await db.SaveChangesAsync();
    }

    private static Topic NewTopic(string title, Room room, User author, DateTime createdAt, bool pinned, int views, string content, params Tag[] tags)
    {
        var topic = new Topic
        {
            Title = title,
            Content = content,
            Room = room,
            Author = author,
            CreatedAt = createdAt,
            IsPinned = pinned,
            ViewCount = views
        };

        foreach (var tag in tags)
        {
            topic.TopicTags.Add(new TopicTag { Topic = topic, Tag = tag, TaggedAt = createdAt });
        }

        return topic;
    }

    private static Comment NewComment(Topic topic, User author, Comment? parent, DateTime createdAt, string content) =>
        new()
        {
            Topic = topic,
            Author = author,
            ParentComment = parent,
            CreatedAt = createdAt,
            Content = content
        };
}
