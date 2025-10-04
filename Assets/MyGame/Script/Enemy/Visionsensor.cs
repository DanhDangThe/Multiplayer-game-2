using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Visionsensor : MonoBehaviour
{
    [SerializeField] EnemyController enemy;
    // Start is called before the first frame update
    private void OnTriggerEnter(Collider other)
    {
        var fighter = other.GetComponent<MeeleFight>();
        if (fighter != null && fighter.gameObject != enemy.gameObject) // tránh self
        {
            enemy.TagetsInRange.Add(fighter);
            EnemyManager.i.addEnemyInRange(enemy);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        var figher = other.GetComponent<MeeleFight>();
        if (figher != null)
        {
            enemy.TagetsInRange.Remove(figher);
            EnemyManager.i.removeEnemyInRange(enemy);
        }
    }
}
