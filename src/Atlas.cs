using System.Drawing;

namespace MikanWindows;

internal enum PetState
{
    Idle,
    RunningRight,
    RunningLeft,
    Waving,
    Jumping,
    Failed,
    Waiting,
    Working,
    Review,
}

internal static class Atlas
{
    public const int CellWidth = 192;
    public const int CellHeight = 208;
    public const int Columns = 8;

    public static readonly int[] IdleBlinkFrames = [1, 2, 3, 0];

    public static int Row(PetState state) => state switch
    {
        PetState.Idle => 0,
        PetState.RunningRight => 1,
        PetState.RunningLeft => 2,
        PetState.Waving => 3,
        PetState.Jumping => 4,
        PetState.Failed => 5,
        PetState.Waiting => 6,
        PetState.Working => 7,
        PetState.Review => 8,
        _ => 0,
    };

    public static int FrameCount(PetState state) => state switch
    {
        PetState.Idle or PetState.Waiting or PetState.Working or PetState.Review => 6,
        PetState.RunningRight or PetState.RunningLeft or PetState.Failed => 8,
        PetState.Waving => 4,
        PetState.Jumping => 5,
        _ => 6,
    };

    public static Rectangle Cell(PetState state, int frame) =>
        new((frame % FrameCount(state)) * CellWidth, Row(state) * CellHeight, CellWidth, CellHeight);

    public static Rectangle LookCell(int directionIndex)
    {
        var normalized = ((directionIndex % 16) + 16) % 16;
        return normalized < 8
            ? new Rectangle(normalized * CellWidth, 9 * CellHeight, CellWidth, CellHeight)
            : new Rectangle((normalized - 8) * CellWidth, 10 * CellHeight, CellWidth, CellHeight);
    }

    // 0° means up, 90° means screen-right, then clockwise.
    public static int LookDirectionIndex(double dx, double dy)
    {
        var degrees = Math.Atan2(dx, -dy) * 180 / Math.PI;
        if (degrees < 0) degrees += 360;
        return (int)Math.Floor((degrees + 11.25) / 22.5) % 16;
    }
}
