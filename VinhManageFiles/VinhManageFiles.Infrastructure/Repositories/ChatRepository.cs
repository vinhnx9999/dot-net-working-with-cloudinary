using Microsoft.EntityFrameworkCore;
using System;
using VinhManageFiles.Domain.Entities;
using VinhManageFiles.Domain.Interfaces;
using VinhManageFiles.Infrastructure.Persistence;

namespace VinhManageFiles.Infrastructure.Repositories;

public class ChatRepository(VinhManageAppDbContext context) : Repository<VinhChat>(context), IChatRepository
{
    public async Task<IEnumerable<VinhChat?>> GetAllByUserAsync(Guid userId)
    {
        return await _context.Chats
            .Include(c => c.UserChats)!
            .ThenInclude(uc => uc.User)
            .Include(c => c.Messages)
            .Where(c => c.UserChats!
                .Any(uc => uc.UserId == userId))
            .ToListAsync();
    }
}
