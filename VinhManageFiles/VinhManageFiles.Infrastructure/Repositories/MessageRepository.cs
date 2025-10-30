using Microsoft.EntityFrameworkCore;
using VinhManageFiles.Domain.Entities;
using VinhManageFiles.Domain.Interfaces;
using VinhManageFiles.Infrastructure.Persistence;

namespace VinhManageFiles.Infrastructure.Repositories;

public class MessageRepository(VinhManageAppDbContext context) : Repository<VinhMessage>(context), IMessageRepository
{
    public Task<IQueryable<VinhMessage>> GetAllByChatIdAsync(Guid chatId)
    {
        var messages = _context.Messages
            .Include(m => m.Sender)
            .Include(m => m.Chat)
            .Where(m => m.ChatId == chatId)
            .AsQueryable();

        return Task.FromResult(messages);
    }

    public async Task<VinhMessage> GetById(Guid id)
    {
        var message = await _context.Messages.FirstAsync(m => m.Id == id);

        return message;
    }

    public async Task<VinhMessage> CreateAsync(Guid senderId, Guid chatId, string content)
    {
        var chat = await _context.Chats
            .Include(c => c.UserChats)!
                .ThenInclude(uc => uc.User)
            .FirstOrDefaultAsync(c => c.Id == chatId) ?? throw new ArgumentException("Invalid chat.");
        var sender = await _context.Users.FindAsync(senderId) ?? throw new ArgumentException("Invalid sender.");

        var message = new VinhMessage
        {
            Id = Guid.NewGuid(),
            SenderId = senderId,
            Sender = sender,
            ChatId = chatId,
            Chat = chat,
            Content = content.Trim(),
            SentAt = DateTime.UtcNow
        };

        _context.Messages.Add(message);
        await _context.SaveChangesAsync();

        return message;
    }

    public Task<IQueryable<VinhMessage>> GetByContentAsync(string senderUsername, string content)
    {
        var messages = _context.Messages
            .Include(m => m.Sender)
            .Where(m => m.Sender.Username == senderUsername && m.Content.Contains(content))
            .AsQueryable();

        return Task.FromResult(messages);
    }

    public async Task<bool> DeleteMessageAsync(Guid senderId, Guid messageId)
    {
        var message = await _context.Messages
            .FirstOrDefaultAsync(m => m.Id == messageId && m.SenderId == senderId);

        if (message == null)
        {
            return false;
        }

        _context.Messages.Remove(message);
        await SaveChangesAsync();

        return true;
    }
}