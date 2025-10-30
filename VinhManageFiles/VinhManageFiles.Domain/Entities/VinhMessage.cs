using VinhManageFiles.Domain.Enums;

namespace VinhManageFiles.Domain.Entities;

public class VinhMessage: BaseEntity
{    

    public required Guid SenderId { get; init; }

    public required User Sender { get; init; }

    public required Guid ChatId { get; init; }

    public required VinhChat Chat { get; init; }

    public required string Content { get; set; }

    public required DateTime SentAt { get; init; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsRead { get; set; }
}

public class User: BaseEntity
{
    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public required string Username { get; set; }

    public required string Email { get; set; }

    public required string PasswordHash { get; set; }

    public string? Bio { get; set; }

    public bool? IsOnline { get; set; }

    public required DateTime AccountCreatedAt { get; init; }

    public ICollection<UserChat>? UserChats { get; set; }
    public ICollection<VinhMessage>? Messages { get; set; }
}

public class UserChat: BaseEntity
{
    public required Guid UserId { get; set; }

    public required User User { get; set; }

    public required Guid ChatId { get; set; }

    public required VinhChat Chat { get; set; }

    public DateTime JoinedAt { get; init; }

    public ChatRights Rights { get; set; } = ChatRights.None;

    public ChatRole Role { get; set; }
}