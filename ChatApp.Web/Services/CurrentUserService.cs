using ChatApp.Application.Interfaces;

namespace ChatApp.Web.Services;

public class CurrentUserService : ICurrentUserService
{
    // TODO: Sẽ thay thế bằng việc đọc từ HttpContext User (Authentication)
    public string? UserId => "test-user-id-123"; 
}
