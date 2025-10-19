using HarmonyLib;
using PlayerRoles;

namespace ScpFriendlyFire.Patches;

[HarmonyPatch(typeof(HitboxIdentity), nameof(HitboxIdentity.IsEnemy), typeof(Team), typeof(Team))]
internal static class HitboxIsEnemyPatch
{
    private static bool Prefix(ref bool __result, Team attackerTeam, Team victimTeam)
    {
        if (attackerTeam != Team.SCPs || victimTeam != Team.SCPs) return true;

        __result = true;
        return false;
    }
}