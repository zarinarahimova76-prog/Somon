namespace Application.DTOs.Messages;

public class SendMessageDto
{
    public int SenderId { get; set; }
    public int ReceiverId { get; set; }
    public int AdId { get; set; }
    public string Text { get; set; } = string.Empty;
}
