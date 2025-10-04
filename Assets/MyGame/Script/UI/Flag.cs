using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Flag : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (EnemyManager.i.AllEnemiesDefeated())
            {
                Debug.Log("Qua màn thành công!");
                Timer timer = FindObjectOfType<Timer>();
                float timeTaken = timer != null ? timer.ElapsedTime : 0f;

                WinManager.Instance.ShowWin(timeTaken);
            }
            else
            {
                Debug.Log("Còn quái, chưa thể qua màn!");
            }
        }
    }
}
