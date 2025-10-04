using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class StarManager : MonoBehaviour
{
    public static StarManager Instance;
    [SerializeField] private TextMeshProUGUI starText;

    private int starCount = 0;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }   

    public void AddStar(int amount)
    {
        starCount += amount;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (starText != null)
            starText.text = "" + starCount;
    }
}
