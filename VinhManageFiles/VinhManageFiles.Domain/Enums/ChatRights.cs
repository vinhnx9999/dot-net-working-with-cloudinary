namespace VinhManageFiles.Domain.Enums;

[Flags]
public enum ChatRights
{
    None = 0,
    Read = 1,
    Write = 2,
    Update = 3,
    Delete = 4
}
