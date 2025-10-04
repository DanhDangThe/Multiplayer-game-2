using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    private bool isMenuOpen = false;

    private void Start()
    {
        settingsPanel.SetActive(false);
    }

    private void Update()
    {
       
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isMenuOpen) CloseSettings();
            else OpenSettings();
        }
    }


    public void OpenSettings()
    {
        Debug.Log("Gear button clicked!");
        settingsPanel.SetActive(true);
        Time.timeScale = 0f;
        isMenuOpen = true;
    }

    public void CloseSettings()
    {
        Debug.Log("Continue clicked!");
        settingsPanel.SetActive(false);
        Time.timeScale = 1f; 
        isMenuOpen = false;
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; 
#else
        Application.Quit(); // Thoát khi build
#endif
    }
}
