
// what api returns for User
public class UserDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public UserProfileDto? Profile { get; set; }
    public List<PostDto> Posts { get; set; } = new();
}

// what api expects when creating a new User
public class CreateUserDto
{
    public string Username { get; set; } = string.Empty;
    public CreateUserProfileDto? Profile { get; set; }
}

