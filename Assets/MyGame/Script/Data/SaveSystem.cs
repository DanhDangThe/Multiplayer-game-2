using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private static string path = Application.persistentDataPath + "/save.json";

    public static void SaveData(SaveData data)
    {
        data.SyncToList();
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
    }

    public static SaveData LoadData()
    {
        if (!File.Exists(path))
        {
            Debug.Log("🆕 No save file found, creating default data...");
            SaveData newData = new SaveData { highestLevelUnlocked = 1 };
            SaveData(newData);
            return newData;
        }

        string json = File.ReadAllText(path);
        if (string.IsNullOrEmpty(json))
        {
            Debug.LogWarning("⚠ Save file empty, creating new default data...");
            SaveData newData = new SaveData { highestLevelUnlocked = 1 };
            SaveData(newData);
            return newData;
        }

        SaveData data = JsonUtility.FromJson<SaveData>(json);
        if (data == null)
        {
            Debug.LogError("❌ Save file corrupt, resetting...");
            data = new SaveData { highestLevelUnlocked = 1 };
            SaveData(data);
            return data;
        }

        data.SyncFromList();
        return data;
    }
}
