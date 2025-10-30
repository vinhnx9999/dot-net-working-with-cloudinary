using VinhManageFiles.Domain.Entities;

namespace VinhManageFiles.Domain.Interfaces;

public interface IUserRepository: IRepository<User>
{
    Task<IEnumerable<User>> GetUsersByIdsAsync(IEnumerable<Guid> userIds);  
    Task<User?> GetByUserNameAsync(string? username);
}