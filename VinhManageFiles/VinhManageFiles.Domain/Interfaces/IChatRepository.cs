using VinhManageFiles.Domain.Entities;

namespace VinhManageFiles.Domain.Interfaces;

public interface IChatRepository: IRepository<VinhChat>
{
    Task<IEnumerable<VinhChat?>> GetAllByUserAsync(Guid userId);
}
