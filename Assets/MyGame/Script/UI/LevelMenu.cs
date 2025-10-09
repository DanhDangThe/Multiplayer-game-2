using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;

public class LevelMenu : MonoBehaviour
{
    [Header("UI References")]
    public GameObject levelButtonsParent;   // Chứa các Button con
    public Text[] bestTimeTexts;            // Hiển thị best time (tùy chọn)
    public GameObject[] Lock;               // Hình khóa
    public GameObject[] UnLock;             // Hình ngôi sao hoặc mở khóa

    private Button[] buttons;

    private void Awake()
    {
        ButtonsToArray();

        // 🔹 Load dữ liệu từ SaveSystem
        SaveData data = SaveSystem.LoadData();

        if (data == null)
        {
            data = new SaveData
            {
                highestLevelUnlocked = 1,
                levelBestTimes = new Dictionary<int, float>()
            };
        }

        int unlockedLevel = Mathf.Max(1, data.highestLevelUnlocked);

        // 🔹 Vô hiệu hóa tất cả nút
        foreach (Button b in buttons)
            b.interactable = false;

        // 🔹 Cập nhật trạng thái từng level
        for (int i = 0; i < buttons.Length; i++)
        {
            int levelNumber = i + 1;
            bool isUnlocked = (i < unlockedLevel);
            bool hasBestTime = data.levelBestTimes.ContainsKey(levelNumber);

            // 🔸 Level 1 luôn bấm được
            if (i == 0)
                buttons[i].interactable = true;
            else
                buttons[i].interactable = isUnlocked;

            // 🔸 Cập nhật icon Lock/Unlock
            if (Lock != null && i < Lock.Length)
            {
                // Hiện khóa nếu chưa mở
                Lock[i].SetActive(!isUnlocked);
            }

            if (UnLock != null && i < UnLock.Length)
            {
                // Hiện unlock chỉ khi có best time
                UnLock[i].SetActive(hasBestTime);
            }
        }

        // 🔹 Hiển thị best time
        if (bestTimeTexts != null && bestTimeTexts.Length == buttons.Length)
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                int levelNumber = i + 1;

                if (data.levelBestTimes.ContainsKey(levelNumber))
                {
                    float t = data.levelBestTimes[levelNumber];
                    bestTimeTexts[i].text = $"Best: {t:F2}s";
                }
                else
                {
                    bestTimeTexts[i].text = "Best: -";
                }
            }
        }
    }

    public void OpenLevel(int levelId)
    {
        string sceneName = "Level " + levelId;
        SceneManager.LoadScene(sceneName);
    }

    private void ButtonsToArray()
    {
        int count = levelButtonsParent.transform.childCount;
        buttons = new Button[count];

        for (int i = 0; i < count; i++)
        {
            buttons[i] = levelButtonsParent.transform.GetChild(i).GetComponent<Button>();
        }
    }
}
