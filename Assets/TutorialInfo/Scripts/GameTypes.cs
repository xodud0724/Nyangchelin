public static class GameConfiguration
{
    public const int MaxBait = 5;
    public const int MaxHp = 10;
    public const int StartCoin = 0;
    public const int StartScore = 0;

    // 임시: TapGrade(Bad=1, Good=2, Perfect=3) 인덱스로 코인 지급 (등급 산출 단계에서 교체)
    public static readonly int[] CoinByGrade = { 0, 200, 350, 600 };
}

public enum TapGrade
{
    Miss = 0,
    Bad = 1,
    Good = 2,
    Perfect = 3
}

public enum FishingRodGrade
{
    Normal = 0,
    Rare = 1,
    Epic = 2
}

public enum ItemType
{
    NormalBait = 0,
    RareBait = 1,
    FishingRod = 2
}

[System.Serializable]
public struct Item
{
    public ItemType type;
    public string name;
    public int price;
}

public enum GameEndReason
{
    OutOfBait = 0,
    OutOfHp = 1,
    VoluntaryExit = 2
}
