using UnityEngine;
using UnityEngine.SceneManagement;

public class WinManager : MonoBehaviour
{
    public static WinManager Instance;

    [SerializeField] private GameObject winPanel;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public void ShowWin(float timeTaken)
    {
        winPanel.SetActive(true);
        Time.timeScale = 0f;

        int currentIndex = SceneManager.GetActiveScene().buildIndex;

        // Load dữ liệu cũ
        var data = SaveSystem.Load();

        // Bổ sung mảng nếu chưa đủ level
        while (data.bestTimes.Count <= currentIndex) data.bestTimes.Add(float.MaxValue);
        while (data.completedLevels.Count <= currentIndex) data.completedLevels.Add(false);

        // Cập nhật best time
        if (timeTaken < data.bestTimes[currentIndex])
            data.bestTimes[currentIndex] = timeTaken;

        // Đánh dấu level đã hoàn thành
        data.completedLevels[currentIndex] = true;

        // Lưu lại
        SaveSystem.Save(data);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentIndex + 1);
    }
}
