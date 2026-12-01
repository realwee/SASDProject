namespace SASDProject.Shared.Dtos;

/// <summary>
/// ผลลัพธ์แบบแบ่งหน้า (Pagination) ใช้กับรายการกระทู้
/// </summary>
public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }

    /// <summary>จำนวนหน้าทั้งหมด (คำนวณจาก TotalCount / PageSize ปัดขึ้น)</summary>
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);

    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
}
