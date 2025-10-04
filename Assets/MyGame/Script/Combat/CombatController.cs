using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatController : MonoBehaviour
{
    // Start is called before the first frame update
    MeeleFight meeleFight;
    private void Awake()
    {
        meeleFight = GetComponent<MeeleFight>();
    }
    private void Update()
    {
        if (Input.GetButtonDown("Attack"))
        {
           
            meeleFight.TryToAttack();
        }
    }
}
