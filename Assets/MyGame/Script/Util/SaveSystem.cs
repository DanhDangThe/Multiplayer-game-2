using System.IO;
using System.Collections.Generic; // <<< quan trọng
using UnityEngine;
[System.Serializable]
public class SaveData
{
    public List<float> bestTimes = new List<float>();
    public List<bool> completedLevels = new List<bool>();
}
public static class SaveSystem
{
    private static string path = Application.persistentDataPath + "/save.json";

    public static void Save(SaveData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
        Debug.Log("Dữ liệu đã được lưu: " + path);
    }

    public static SaveData Load()
    {
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<SaveData>(json);
        }
        return new SaveData();
    }
}
