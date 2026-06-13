using ChatApp.Application.Interfaces;

namespace ChatApp.Web.Services;

public class CurrentUserService : ICurrentUserService
{
    // Tạo random ID tạm thời. Mỗi khi mở tab ẩn danh hoặc máy mới,
    // ứng dụng sẽ có một ID khác nhau để phân biệt 2 người.
    public string? UserId { get; } = "User-" + Guid.NewGuid().ToString().Substring(0, 4).ToUpper();
}
