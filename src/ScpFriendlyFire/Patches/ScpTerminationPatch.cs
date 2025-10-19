using HarmonyLib;
using LabApi.Features.Console;
using PlayerRoles;
using PlayerStatsSystem;
using System;

namespace ScpFriendlyFire.Patches;

[HarmonyPatch(typeof(NineTailedFoxAnnouncer), nameof(NineTailedFoxAnnouncer.AnnounceScpTermination))]
internal static class ScpTerminationPatch
{
    private static Exception? Finalizer(Exception? __exception, ReferenceHub scp, DamageHandlerBase hit)
    {
        if (__exception is not ArgumentNullException) return __exception;

        Logger.Error($"Caught {nameof(ArgumentNullException)}, Victim: [{scp.nicknameSync.MyNick}><{scp.GetRoleId()}], " +
                     $"DamageHandler: {hit}, SubtitlePartsLenght: {hit.CassieDeathAnnouncement?.SubtitleParts?.Length}, exception:\n{__exception}");
        return null;
    }
}