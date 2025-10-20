using HarmonyLib;
using LabApi.Features.Console;
using PlayerRoles.PlayableScps.Scp3114;
using PlayerStatsSystem;
using Subtitles;
using System;
using System.Collections.Generic;
using System.Reflection;
using static HarmonyLib.AccessTools;

namespace ScpFriendlyFire.Patches;

[HarmonyPatch]
internal static class DamageHandlerCassiePatch
{
    private static IEnumerable<MethodBase> TargetMethods()
    {
        Type[] types =
        [
            typeof(Scp049DamageHandler),
            typeof(Scp3114DamageHandler),
            typeof(ScpDamageHandler)
        ];

        foreach (Type type in types)
            yield return PropertyGetter(type, nameof(AttackerDamageHandler.CassieDeathAnnouncement));
    }

    private static void Finalizer(Exception? __exception)
    {
        if (__exception is not null) Logger.Error(__exception);
    }

    private static bool Prefix(AttackerDamageHandler __instance, ref DamageHandlerBase.CassieAnnouncement __result)
    {
        DamageHandlerBase.CassieAnnouncement deathAnnouncement = new();

        NineTailedFoxAnnouncer.ConvertSCP(__instance.Attacker.Role, out string withoutSpace, out string withSpace);
        deathAnnouncement.Announcement = "TERMINATED BY SCP " + withSpace;
        deathAnnouncement.SubtitleParts =
        [
            new SubtitlePart(SubtitleType.TerminatedBySCP, new string[1]
            {
                withoutSpace
            })
        ];

        __result = deathAnnouncement;

        return false;
    }
}