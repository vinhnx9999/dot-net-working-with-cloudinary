using VinhManageFiles.Application.Common.Interfaces;
namespace VinhManageFiles.Application.Services;

public class PasswordHasher : IPasswordHasher
{
    public PasswordHasher()
    {
    }

    public string VinhHash(string password) 
        => BCrypt.Net.BCrypt.EnhancedHashPassword(password);

    public bool Verify(string password, string hashedPassword)
    {
        ArgumentException.ThrowIfNullOrEmpty(hashedPassword);
        return BCrypt.Net.BCrypt.EnhancedVerify(password, hashedPassword);
    }
}
