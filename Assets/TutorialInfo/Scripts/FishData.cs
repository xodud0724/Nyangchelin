using System.Collections.Generic;
using UnityEngine;

public class FishData : MonoBehaviour
{
    [System.Serializable]
    public class FishInfo
    {
        public TapGrade grade;
        public string fishName;
        public int score;
        public int coin;
        public string description;
        public Sprite sprite;
    }

    public FishInfo[] fishList;

    public FishInfo GetRandomInfo(TapGrade grade)
    {
        List<FishInfo> candidates = new List<FishInfo>();
        foreach (FishInfo fish in fishList)
        {
            if (fish.grade == grade)
            {
                candidates.Add(fish);
            }
        }

        int randomIndex = Random.Range(0, candidates.Count);
        
        return candidates[randomIndex];
    }
}
