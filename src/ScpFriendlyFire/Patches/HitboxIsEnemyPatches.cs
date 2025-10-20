using HarmonyLib;
using PlayerRoles;
using ScpFriendlyFire.Configs;
using ScpFriendlyFire.Configs.Enums;
using ScpFriendlyFire.Extensions;
using System.Linq;

namespace ScpFriendlyFire.Patches;

[HarmonyPatch(typeof(HitboxIdentity), nameof(HitboxIdentity.IsEnemy), typeof(RoleTypeId), typeof(RoleTypeId))]
internal static class HitboxIsEnemyRolePatch
{
    private static bool Prefix(ref bool __result, RoleTypeId attackerRole, RoleTypeId victimRole)
    {
        if (!attackerRole.TryParseToFfRole(out FfRole attackerFfRole) ||
            !victimRole.TryParseToFfRole(out FfRole victimFfRole))
            return true;

        __result = ScpFfPlugin.PluginConfig.FriendlyFirePairs.Any(CheckFfPair) != ScpFfPlugin.PluginConfig.FfPairsBlackListMode;
        return false;

        bool CheckFfPair(FfPair pair)
        {
            bool result = pair.Left.HasFlag(attackerFfRole) && pair.Right.HasFlag(victimFfRole) ||
                          pair.Left.HasFlag(victimFfRole) && pair.Right.HasFlag(attackerFfRole);

            return result;
        }
    }
}

[HarmonyPatch(typeof(HitboxIdentity), nameof(HitboxIdentity.IsEnemy), typeof(ReferenceHub), typeof(ReferenceHub))]
internal static class HitboxIsEnemyHubPatch
{
    private static bool Prefix(ref bool __result, ReferenceHub attacker, ReferenceHub victim)
    {
        if (attacker.IsHost || attacker == victim) return true;

        __result = HitboxIdentity.IsEnemy(attacker.GetRoleId(), victim.GetRoleId());
        return false;
    }
}