using ScpFriendlyFire.Configs.Enums;
using System.Collections.Generic;
using System.ComponentModel;

namespace ScpFriendlyFire.Configs;

public sealed class ScpFfConfig
{
    public bool EnableFfOnRoundEnd { get; set; } = false;

    [Description("Configures who can deal damage to which role")]
    public SortedSet<FfPair> FriendlyFirePairs { get; set; } =
    [
        new(FfRole.Scp173, FfRole.Scp096)
    ];

    public bool FfPairsBlackListMode { get; set; } = false;
}