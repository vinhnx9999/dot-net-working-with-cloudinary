using VinhManageFiles.Domain.Entities;

namespace VinhManageFiles.Domain.Interfaces;

public interface IMessageRepository: IRepository<VinhMessage>
{
    Task<IQueryable<VinhMessage>> GetAllByChatIdAsync(Guid chatId);
    Task<IQueryable<VinhMessage>> GetByContentAsync(string senderUsername, string content);
    Task<VinhMessage> CreateAsync(Guid senderId, Guid chatId, string content);
    Task<bool> DeleteMessageAsync(Guid senderId, Guid messageId);
}