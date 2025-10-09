using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public static Timer Instance; // Singleton để nơi khác gọi nhanh

    [SerializeField] private TextMeshProUGUI timerText;
    private float elapsedTime;
    private bool isRunning = true;

    public float ElapsedTime => elapsedTime;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    void Start()
    {
        ResetTimer();
    }

    void Update()
    {
        if (!isRunning) return;

        elapsedTime += Time.deltaTime;
        int minutes = Mathf.FloorToInt(elapsedTime / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    public void ResetTimer()
    {
        elapsedTime = 0f;
        isRunning = true;
    }
}
