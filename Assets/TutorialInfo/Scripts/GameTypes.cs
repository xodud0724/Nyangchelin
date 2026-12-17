public static class GameConfiguration
{
    public const int MaxBait = 5;
    public const int MaxHp = 7;
    public const int StartCoin = 1000;
    public const int StartScore = 0;
}

public enum TapGrade
{
    Miss = 0,
    Bad = 1,
    Good = 2,
    Perfect = 3
}

public enum ItemType
{
    RareBait = 0,
    HpPotion = 1,
    FishingRod = 2
}

public enum FishingRodGrade
{
    Normal = 0,
    Rare = 1,
    Epic = 2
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
