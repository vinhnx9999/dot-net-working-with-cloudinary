namespace VinhManageFiles.Application.Common.Interfaces;

public interface IPasswordHasher
{
    string VinhHash(string password);
    bool Verify(string password, string hashedPassword);
}
