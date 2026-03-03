namespace UserApi.Models;

public class UserAccount
{
    public long Id { get; set; }
    public string username { get; set; }
    public string password { get; set; }
    public int role_id { get; set; }
    public Role Role { get; set; }
    public string display_name { get; set; }
    public DateTime created_at { get; set; }
}