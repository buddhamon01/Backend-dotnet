namespace UserApi.Models;
public class Role
{
    public int id { get; set; }
    public string name { get; set; }
    public string? description { get; set; }
    public DateTime? created_at { get; set; }

    public ICollection<UserAccount> Users { get; set; }
}