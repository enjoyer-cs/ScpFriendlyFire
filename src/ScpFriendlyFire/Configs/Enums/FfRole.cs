using System;

namespace ScpFriendlyFire.Configs.Enums;

[Flags]
public enum FfRole
{
    None = 0,
    Scp049 = 1,
    Scp0492 = 2,
    Scp096 = 2 << 1,
    Scp106 = 2 << 2,
    Scp173 = 2 << 3,
    Scp3114 = 2 << 4,
    Scp939 = 2 << 5,
    All = Scp049 | Scp0492 | Scp096 | Scp106 | Scp173 | Scp3114 | Scp939
}