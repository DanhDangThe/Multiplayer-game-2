using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject[] Characters;   // prefab các nhân vật
    public Transform spawnPoint;      // vị trí spawn nhân vật
    public CamaraController camController; // tham chiếu tới CameraController

    void Start()
    {
        int selectedIndex = PlayerPrefs.GetInt("SelectedCharacter", 0);

        if (selectedIndex >= 0 && selectedIndex < Characters.Length)
        {
            // Sinh nhân vật được chọn
            GameObject player = Instantiate(
                Characters[selectedIndex],
                spawnPoint.position,
                spawnPoint.rotation
            );

            // Gán camera follow nhân vật này
            player.SetActive(true);
            camController.target = player.transform;
        }
    }
}
