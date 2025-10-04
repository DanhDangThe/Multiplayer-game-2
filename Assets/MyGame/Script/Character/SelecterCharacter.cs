using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class SelecterCharacter : MonoBehaviour
{
    public GameObject[] Characters;
    public int Number = 0;

    void Start()
    {
        // Khởi tạo: bật nhân vật đầu tiên
        for (int i = 0; i < Characters.Length; i++)
        {
            if (Characters[i] != null)
                Characters[i].SetActive(false);
        }
        if (Characters.Length > 0 && Characters[0] != null)
            Characters[0].SetActive(true);
    }

    public void NextCharacter()
    {
        ChangeCharacter(Number + 1);
    }

    public void PreviousCharacter()
    {
        ChangeCharacter(Number - 1);
    }

    private void ChangeCharacter(int num)
    {
        // Tắt hết
        for (int i = 0; i < Characters.Length; i++)
        {
            if (Characters[i] != null)
                Characters[i].SetActive(false);
        }

        // Cập nhật index
        Number = num;

        if (Number >= Characters.Length)
            Number = 0;
        if (Number < 0)
            Number = Characters.Length - 1;

        // Bật nhân vật chọn
        if (Characters[Number] != null)
            Characters[Number].SetActive(true);
    }
    public void ConfirmSelection()
    {
        PlayerPrefs.SetInt("SelectedCharacter", Number);
        PlayerPrefs.Save();
        SceneManager.LoadScene("Level 1");
    }
}
