
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;

    // 1:1 Relationship (User - UserProfile) // navigation property
    public UserProfile? Profile { get; set; }

    //  1:N Relationship (User - Posts) // navigation property
    public ICollection<Post> Posts { get; set; } = new List<Post>();
}

