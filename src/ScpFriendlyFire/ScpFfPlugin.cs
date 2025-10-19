using HarmonyLib;
using LabApi.Loader.Features.Plugins;
using ScpFriendlyFire.Configs;
using System;

namespace ScpFriendlyFire;

public class ScpFfPlugin : Plugin<ScpFfConfig>
{
    public const string VERSION = "0.1.0";

    private Harmony _harmony { get; } = new Harmony("scpfriendlyfire.enjoyer-cs");

    public override string Name => "ScpFriendlyFire";

    public override string Description => "Adds the ability to customize damage dealing between SCPs.";

    public override string Author => "enjoyer-cs";

    public override Version Version { get; } = new(VERSION);

    public override Version RequiredApiVersion { get; } = new Version("1.1.3");

    public override void Enable()
    {
        _harmony.PatchAll();
    }

    public override void Disable()
    {
        _harmony.UnpatchAll();
    }
}
