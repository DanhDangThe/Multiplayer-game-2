using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinManager : MonoBehaviour
{
    public static WinManager Instance;

    [SerializeField] private GameObject winPanel;
    [SerializeField] private TextMeshProUGUI bestTimeText;
    [SerializeField] private TextMeshProUGUI yourTimeText;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    public void ShowWin(float timeTaken)
    {
        winPanel.SetActive(true);
        Time.timeScale = 0f;

        int currentLevel = SceneManager.GetActiveScene().buildIndex;
        yourTimeText.text = $"Your Time: {timeTaken:F2}s";

        var data = SaveSystem.LoadData();
        if (data.levelBestTimes.ContainsKey(currentLevel))
        {
            float bestTime = data.levelBestTimes[currentLevel];
            bestTimeText.text = $"Best Time: {bestTime:F2}s";

            // Nếu là kỷ lục mới
            if (Mathf.Approximately(bestTime, timeTaken))
            {
                bestTimeText.text += "  NEW RECORD!";
            }
        }
        else
        {
            bestTimeText.text = "Best Time: -";
        }
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        int nextLevel = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(nextLevel);
    }
}
