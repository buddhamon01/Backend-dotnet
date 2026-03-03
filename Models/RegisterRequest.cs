namespace UserApi.Models;

public class RegisterRequest
{
    public string Username { get; set; }
    public string Password { get; set; }
    public string? DisplayName { get; set; }
    public int RoleId { get; set; }
}