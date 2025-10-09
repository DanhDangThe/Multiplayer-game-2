using UnityEngine;
using UnityEngine.SceneManagement;

public class Flag : MonoBehaviour
{
    private int currentLevel;

    private void Start()
    {
        currentLevel = SceneManager.GetActiveScene().buildIndex;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (EnemyManager.i.AllEnemiesDefeated())
        {
            Debug.Log("Qua màn thành công!");

            // Dừng đếm giờ
            if (Timer.Instance != null)
                Timer.Instance.StopTimer();

            // Lấy thời gian hiện tại
            float timeTaken = Timer.Instance != null ? Timer.Instance.ElapsedTime : 0f;

            // Load dữ liệu cũ
            SaveData data = SaveSystem.LoadData();
            if (data == null)
            {
                data = new SaveData
                {
                    highestLevelUnlocked = 1,
                    levelBestTimes = new System.Collections.Generic.Dictionary<int, float>()
                };
            }

            // Cập nhật best time
            if (!data.levelBestTimes.ContainsKey(currentLevel) ||
                timeTaken < data.levelBestTimes[currentLevel])
            {
                data.levelBestTimes[currentLevel] = timeTaken;
            }

            // Mở khóa màn tiếp theo
            if (data.highestLevelUnlocked < currentLevel + 1)
                data.highestLevelUnlocked = currentLevel + 1;

            // Lưu lại
            SaveSystem.SaveData(data);
            Debug.Log($"✅ Saved level {currentLevel} - time: {timeTaken:F2}s");

            // Gọi Win màn hình
            WinManager.Instance.ShowWin(timeTaken);
        }
        else
        {
            Debug.Log("❌ Còn quái, chưa thể qua màn!");
        }
    }
}
