
public class UserProfile
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;

    // ForeignKey for User
    public int UserId { get; set; }
    // navigation property
    public User? User { get; set; }
}

