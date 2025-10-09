using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSence : MonoBehaviour
{
    public void PlayGame()
    {
        // Load Scene có tên "Choose Level"
        SceneManager.LoadScene("Choose Level");
    }
}
