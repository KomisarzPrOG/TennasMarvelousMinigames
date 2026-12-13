public static class PointsTable
{
    #region
    // Cooking Show points table
    private static readonly int[] ThrowPoints = { 0, 3, 7, 12, 18, 24 };

    private static readonly int[] BonusPoints = { 0, 44, 49, 55, 62, 70 };

    public static int GetThrowPoints(int stackSize)
    {
        if (stackSize <= 0) return 0;
        if (stackSize <= 5) return ThrowPoints[stackSize];
        return stackSize * 8 - 16;
    }

    public static int GetBonusPoints(int stackSize)
    {
        if (stackSize <= 0) return 0;
        if (stackSize <= 5) return BonusPoints[stackSize];
        return stackSize * 10 + 20;
    }

    public static int GetFireHitPenalty(int stackSize)
    {
        return -(stackSize + 3);
    }

    public const int JumpCatchPoints = 1;
    public const int JumpOverFirePoints = 2;
    #endregion
}