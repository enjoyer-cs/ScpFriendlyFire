using PlayerRoles;
using ScpFriendlyFire.Configs.Enums;
using System;

namespace ScpFriendlyFire.Extensions;

public static class RoleTypeExtensions
{
    public static bool TryParseToFfRole(this RoleTypeId role, out FfRole ffRole)
    {
        if (Enum.TryParse(role.ToString(), out ffRole)) return true;

        ffRole = default;
        return false;
    }
}