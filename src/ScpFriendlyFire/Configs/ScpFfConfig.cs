using ScpFriendlyFire.Configs.Enums;
using System.Collections.Generic;
using System.ComponentModel;

namespace ScpFriendlyFire.Configs;

public sealed class ScpFfConfig
{
    public bool EnableFfOnRoundEnd { get; set; } = false;

    [Description("Configures who can deal damage to which role, All applies to all roles that are not in the dictionary")]
    public Dictionary<FfRole, FfRole> SettingsForRoles { get; set; } = new()
    {
        {
            FfRole.All, FfRole.All
        },
        {
            FfRole.Scp173, FfRole.None
        },
        {
            FfRole.Scp049, FfRole.All ^ FfRole.Scp0492 ^ FfRole.Scp049
        },
        {
            FfRole.Scp0492, FfRole.All ^ FfRole.Scp0492 ^ FfRole.Scp049
        }
    };
}