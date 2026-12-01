namespace SASDProject.DataAccess.Entities;

/// <summary>
/// บทบาทของผู้ใช้ในระบบ
/// Member = สมาชิกทั่วไป แก้ไข/ลบได้เฉพาะกระทู้และความเห็นของตัวเอง
/// Admin  = ผู้ดูแลระบบ จัดการได้ทุกกระทู้และทุกความเห็น
/// เก็บลงฐานข้อมูลเป็นข้อความ (เช่น "Member") เพื่อให้อ่านใน Database ได้ง่าย
/// </summary>
public enum UserRole
{
    Member = 0,
    Admin = 1
}
