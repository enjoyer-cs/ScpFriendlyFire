using HarmonyLib;
using PlayerRoles;
using ScpFriendlyFire.Configs.Enums;
using ScpFriendlyFire.Extensions;

namespace ScpFriendlyFire.Patches;

[HarmonyPatch(typeof(HitboxIdentity), nameof(HitboxIdentity.IsEnemy), typeof(RoleTypeId), typeof(RoleTypeId))]
internal static class HitboxIsEnemyRolePatch
{
    private static bool Prefix(ref bool __result, RoleTypeId attackerRole, RoleTypeId victimRole)
    {
        if (!attackerRole.TryParseToFfRole(out FfRole attackerFfRole) ||
            !victimRole.TryParseToFfRole(out FfRole victimFfRole) ||
            !ScpFfPlugin.PluginConfig.SettingsForRoles.TryGetValue(attackerFfRole, out FfRole settings) &&
            !ScpFfPlugin.PluginConfig.SettingsForRoles.TryGetValue(FfRole.All, out settings))
            return true;

        __result = settings.HasFlag(victimFfRole);
        return false;
    }
}

[HarmonyPatch(typeof(HitboxIdentity), nameof(HitboxIdentity.IsEnemy), typeof(ReferenceHub), typeof(ReferenceHub))]
internal static class HitboxIsEnemyHubPatch
{
    private static bool Prefix(ref bool __result, ReferenceHub attacker, ReferenceHub victim)
    {
        __result = HitboxIdentity.IsEnemy(attacker.GetRoleId(), victim.GetRoleId());
        return false;
    }
}