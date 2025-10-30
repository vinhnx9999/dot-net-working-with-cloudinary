using VinhManageFiles.Domain.Entities;

namespace VinhManageFiles.Domain.Interfaces;

public interface IJwtProvider
{
    string GenerateToken(User user);
    (string Sid, string Name) ExtractClaimsValues(string token);
}
