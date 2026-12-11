namespace messages;

public class MessageDTO {
    public int Id { get; }
    public string Author { get; }
    public string Text { get; }
    public DateTime CreatedAt { get;}

    public MessageDTO(Message message) {
        Id = message.Id;
        Author = message.Author;
        Text = message.Text;
        CreatedAt = message.CreatedAt;
    }
}