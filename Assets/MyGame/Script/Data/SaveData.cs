using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    public int highestLevelUnlocked = 1;

    public List<int> levelIds = new List<int>();
    public List<float> bestTimes = new List<float>();

    [NonSerialized]
    public Dictionary<int, float> levelBestTimes = new Dictionary<int, float>();

    public void SyncToList()
    {
        levelIds.Clear();
        bestTimes.Clear();

        foreach (var kvp in levelBestTimes)
        {
            levelIds.Add(kvp.Key);
            bestTimes.Add(kvp.Value);
        }
    }

    public void SyncFromList()
    {
        levelBestTimes.Clear();

        for (int i = 0; i < levelIds.Count; i++)
        {
            if (i < bestTimes.Count)
                levelBestTimes[levelIds[i]] = bestTimes[i];
        }
    }
}
