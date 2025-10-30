using Microsoft.EntityFrameworkCore;
using VinhManageFiles.Domain.Entities;
using VinhManageFiles.Domain.Interfaces;
using VinhManageFiles.Infrastructure.Persistence;

namespace VinhManageFiles.Infrastructure.Repositories;

public class UserRepository(VinhManageAppDbContext context) : Repository<User>(context), IUserRepository
{
    public async Task<IEnumerable<User>> GetUsersByIdsAsync(IEnumerable<Guid> userIds)
    {
        return await _context.Users
            .Where(u => userIds.Contains(u.Id))
            .ToListAsync();
    }

    public async Task<User?> GetByUserNameAsync(string? username)
        => await _context.Users.FirstOrDefaultAsync(x => x.Username == username);
}