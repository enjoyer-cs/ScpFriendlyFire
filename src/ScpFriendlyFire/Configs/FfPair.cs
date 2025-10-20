using ScpFriendlyFire.Configs.Enums;

namespace ScpFriendlyFire.Configs;

public struct FfPair
{
    public FfRole Left { get; set; }
    public FfRole Right { get; set; }

    public FfPair()
    {
    }

    public FfPair(FfRole left, FfRole right)
    {
        Left = left;
        Right = right;
    }
}