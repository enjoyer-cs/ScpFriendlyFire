using HarmonyLib;
using LabApi.Features.Console;
using PlayerRoles.PlayableScps.Scp173;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using UnityEngine.Pool;
using Utils.Networking;
using static HarmonyLib.AccessTools;

namespace ScpFriendlyFire.Patches.IndividualPatches;

[HarmonyPatch(typeof(Scp173TeleportAbility), nameof(Scp173TeleportAbility.ServerProcessCmd))]
internal static class Scp173TeleportPatch
{
    private static void Finalizer(Exception? __exception)
    {
        if (__exception != null) Logger.Error(__exception);
    }

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        ListPool<CodeInstruction>.Get(out List<CodeInstruction> newInstructions);
        newInstructions.AddRange(instructions);

        int removeToIndex = newInstructions.FindIndex(i =>
            i.Calls(Method(typeof(ReferenceHubReaderWriter), nameof(ReferenceHubReaderWriter.ReadReferenceHub))));

        // Index, after load TargetHub in stack
        int targetIndex = removeToIndex - 1;

        newInstructions.RemoveRange(targetIndex, removeToIndex + 1 - targetIndex);

        newInstructions.InsertRange(targetIndex, new List<CodeInstruction>
        {
            new(OpCodes.Ldarg_0),
            new(OpCodes.Callvirt, PropertyGetter(typeof(Scp173TeleportAbility), nameof(Scp173TeleportAbility.BestTarget)))
        });

        foreach (CodeInstruction instruction in newInstructions)
            yield return instruction;

        ListPool<CodeInstruction>.Release(newInstructions);
    }
}