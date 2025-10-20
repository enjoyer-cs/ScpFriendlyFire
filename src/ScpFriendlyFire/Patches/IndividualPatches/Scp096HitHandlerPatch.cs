using HarmonyLib;
using LabApi.Features.Console;
using PlayerRoles;
using PlayerRoles.PlayableScps.Scp096;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using UnityEngine.Pool;
using static HarmonyLib.AccessTools;

namespace ScpFriendlyFire.Patches.IndividualPatches;

[HarmonyPatch(typeof(Scp096HitHandler), nameof(Scp096HitHandler.ProcessHits))]
internal static class Scp096HitHandlerPatch
{
    private static void Finalizer(Exception? __exception)
    {
        if (__exception != null) Logger.Error(__exception);
    }

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        ListPool<CodeInstruction>.Get(out List<CodeInstruction> newInstructions);
        newInstructions.AddRange(instructions);

        CodeInstruction ldLocTarget = newInstructions.First(i =>
            i.opcode == OpCodes.Ldloc_S && i.operand is LocalBuilder builder && builder.LocalType == typeof(HitboxIdentity));

        // Index, after load TargetHub in stack
        int targetIndex = newInstructions.FindIndex(i =>
            i.Calls(PropertyGetter(typeof(HitboxIdentity), nameof(HitboxIdentity.TargetHub)))) - 2;

        // Index before brfalse
        int removeToIndex = newInstructions.FindIndex(i =>
            i.Calls(Method(typeof(HitboxIdentity), nameof(HitboxIdentity.IsEnemy), [typeof(Team), typeof(Team)])));

        newInstructions.RemoveRange(targetIndex, removeToIndex + 1 - targetIndex);

        newInstructions.InsertRange(targetIndex, new List<CodeInstruction>
        {
            new(OpCodes.Ldarg_0), ldLocTarget.Clone(), new(OpCodes.Call, Method(typeof(Scp096HitHandlerPatch), nameof(IsTargetEnemy)))
        });

        foreach (CodeInstruction instruction in newInstructions)
            yield return instruction;

        ListPool<CodeInstruction>.Release(newInstructions);
    }

    private static bool IsTargetEnemy(Scp096HitHandler hitHandler, HitboxIdentity target) =>
        hitHandler._scpRole.TryGetOwner(out ReferenceHub owner) && HitboxIdentity.IsEnemy(owner, target.TargetHub);
}