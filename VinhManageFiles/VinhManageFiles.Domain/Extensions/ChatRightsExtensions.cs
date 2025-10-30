using VinhManageFiles.Domain.Enums;

namespace VinhManageFiles.Domain.Extensions;

public static class ChatRightsExtensions
{
    public static bool HasRight(this ChatRights userRights, ChatRights rights)
    {
        return (userRights & rights) == rights;
    }
}
