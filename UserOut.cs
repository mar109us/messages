namespace messages;

public class UserOut {
    public string GoogleId { get; }
    public string Email { get; }
    public string Name { get; }
    public string Role { get; }
    public DateTime CreatedAt { get; }
    
    public UserOut(User user) {
        GoogleId = user.GoogleId;
        Email = user.Email;
        Name = user.Name;
        Role = user.Role;
        CreatedAt = DateTime.SpecifyKind(user.CreatedAt, DateTimeKind.Utc);
    }
}