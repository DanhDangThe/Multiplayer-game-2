using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class CharacterManager : MonoBehaviour
{
    public CharacterDatabase CharacterDB;
    public Text nameText;
    public GameObject atworkSprire;
    private int selectedOption = 0;
    void Start()
    {
        
    }
    public void NextOpiton()
    {
        selectedOption++;
        if(selectedOption>=CharacterDB.CharacterCout)
        {
            selectedOption = 0;
        }

    }
    public void BackOption()
    {
        selectedOption--;
        if(selectedOption<0)
        {
            selectedOption = CharacterDB.CharacterCout - 1;

        }
        UpdateCharacter(selectedOption);
    }
    private void UpdateCharacter(int SelectedOtion)
    {
        Character character = CharacterDB.GetCharacter(SelectedOtion);
        //atworkSprire.gameObject = character.CharacterPrefab;
        nameText.text = character.CharacterName;
     }
   
}

