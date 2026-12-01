using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SASDProject.Shared.Dtos;

namespace SASDProject.Web.Services;

/// <summary>
/// Typed HttpClient สำหรับเรียก SASD Webboard REST API
/// - BaseAddress มาจาก appsettings.json → ApiSettings:BaseUrl
/// - JWT Token ของผู้ใช้ที่ล็อกอินอยู่ถูกแนบให้อัตโนมัติโดย BearerTokenHandler
/// - ถ้า API ตอบ Error จะโยน ApiException พร้อมข้อความจาก ProblemDetails
/// </summary>
public class WebboardApiClient : IWebboardApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _http;

    public WebboardApiClient(HttpClient http)
    {
        _http = http;
    }

    // ===================== Auth =====================

    public Task<AuthResponse> LoginAsync(LoginRequest request) =>
        SendAsync<AuthResponse>(HttpMethod.Post, "api/auth/login", request);

    public Task<AuthResponse> RegisterAsync(RegisterRequest request) =>
        SendAsync<AuthResponse>(HttpMethod.Post, "api/auth/register", request);

    // ===================== Rooms / Tags =====================

    public Task<List<RoomDto>> GetRoomsAsync() =>
        SendAsync<List<RoomDto>>(HttpMethod.Get, "api/rooms");

    public Task<RoomDto> GetRoomAsync(string slug) =>
        SendAsync<RoomDto>(HttpMethod.Get, $"api/rooms/{Uri.EscapeDataString(slug)}");

    public Task<List<TagDto>> GetTagsAsync() =>
        SendAsync<List<TagDto>>(HttpMethod.Get, "api/tags");

    // ===================== Topics =====================

    public Task<PagedResult<TopicSummaryDto>> GetTopicsAsync(TopicQuery query)
    {
        // สร้าง Query String จากเงื่อนไขที่มีค่าเท่านั้น
        var parameters = new List<string>
        {
            $"page={query.Page}",
            $"pageSize={query.PageSize}"
        };
        if (!string.IsNullOrWhiteSpace(query.Room)) parameters.Add($"room={Uri.EscapeDataString(query.Room)}");
        if (!string.IsNullOrWhiteSpace(query.Tag)) parameters.Add($"tag={Uri.EscapeDataString(query.Tag)}");
        if (!string.IsNullOrWhiteSpace(query.Search)) parameters.Add($"search={Uri.EscapeDataString(query.Search)}");
        if (query.AuthorId.HasValue) parameters.Add($"authorId={query.AuthorId.Value}");

        return SendAsync<PagedResult<TopicSummaryDto>>(HttpMethod.Get, "api/topics?" + string.Join("&", parameters));
    }

    public Task<TopicDetailDto> GetTopicAsync(int id, bool incrementView = true) =>
        SendAsync<TopicDetailDto>(HttpMethod.Get, $"api/topics/{id}?incrementView={incrementView.ToString().ToLowerInvariant()}");

    public Task<TopicDetailDto> CreateTopicAsync(TopicUpsertRequest request) =>
        SendAsync<TopicDetailDto>(HttpMethod.Post, "api/topics", request);

    public Task<TopicDetailDto> UpdateTopicAsync(int id, TopicUpsertRequest request) =>
        SendAsync<TopicDetailDto>(HttpMethod.Put, $"api/topics/{id}", request);

    public Task DeleteTopicAsync(int id) =>
        SendAsync(HttpMethod.Delete, $"api/topics/{id}");

    public async Task<bool> TogglePinAsync(int id)
    {
        var result = await SendAsync<JsonElement>(HttpMethod.Put, $"api/topics/{id}/pin");
        return result.GetProperty("isPinned").GetBoolean();
    }

    // ===================== Comments =====================

    public Task<CommentDto> CreateCommentAsync(int topicId, CreateCommentRequest request) =>
        SendAsync<CommentDto>(HttpMethod.Post, $"api/topics/{topicId}/comments", request);

    public Task<CommentDto> UpdateCommentAsync(int commentId, UpdateCommentRequest request) =>
        SendAsync<CommentDto>(HttpMethod.Put, $"api/comments/{commentId}", request);

    public Task DeleteCommentAsync(int commentId) =>
        SendAsync(HttpMethod.Delete, $"api/comments/{commentId}");

    // ===================== Core HTTP =====================

    private async Task<T> SendAsync<T>(HttpMethod method, string url, object? body = null)
    {
        using var response = await SendRawAsync(method, url, body);
        var result = await response.Content.ReadFromJsonAsync<T>(JsonOptions);
        return result ?? throw new ApiException(HttpStatusCode.InternalServerError, "API ตอบกลับข้อมูลว่างเปล่า");
    }

    private async Task SendAsync(HttpMethod method, string url, object? body = null)
    {
        using var response = await SendRawAsync(method, url, body);
    }

    private async Task<HttpResponseMessage> SendRawAsync(HttpMethod method, string url, object? body)
    {
        var request = new HttpRequestMessage(method, url);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body, options: JsonOptions);
        }

        var response = await _http.SendAsync(request);
        if (response.IsSuccessStatusCode)
        {
            return response;
        }

        // อ่าน ProblemDetails / ValidationProblemDetails จาก API แล้วแปลงเป็น ApiException
        var message = $"เกิดข้อผิดพลาดจาก API ({(int)response.StatusCode})";
        IDictionary<string, string[]>? errors = null;
        try
        {
            var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(JsonOptions);
            if (problem is not null)
            {
                errors = problem.Errors;
                message = problem.Detail
                          ?? problem.Errors.Values.SelectMany(v => v).FirstOrDefault()
                          ?? problem.Title
                          ?? message;
            }
        }
        catch (JsonException)
        {
            // Response ไม่ใช่ JSON ใช้ข้อความ Default
        }

        var statusCode = response.StatusCode;
        response.Dispose();
        throw new ApiException(statusCode, message, errors);
    }
}
