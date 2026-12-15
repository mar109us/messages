namespace messages;

public class MessageOut {
    public int Id { get; }
    public string Author { get; }
    public string Text { get; }
    public DateTime CreatedAt { get;}

    public MessageOut(Message message) {
        Id = message.Id;
        Author = message.Author;
        Text = message.Text;
        CreatedAt = message.CreatedAt;
    }
}