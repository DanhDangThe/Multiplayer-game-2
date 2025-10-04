using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class CharacterDatabase : ScriptableObject
{
    public Character[] Character;
  public int CharacterCout
    {
        get
        {
            return Character.Length;
        }
    }
    public Character GetCharacter(int index)
    {
        return Character[index];
    }
}
