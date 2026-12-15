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
