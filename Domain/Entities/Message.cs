namespace Domain.Entities;

public class Message
{
    public int Id { get; set; }

    public int SenderId { get; set; }
    public int ReceiverId { get; set; }
    public int AdId { get; set; }

    public string Text { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; }

    public ApplicationUser Sender { get; set; } = null!;
    public ApplicationUser Receiver { get; set; } = null!;
    public Ad Ad { get; set; } = null!;
}
