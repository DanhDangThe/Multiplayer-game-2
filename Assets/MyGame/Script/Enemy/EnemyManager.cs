using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] Vector2 timeRangeBetweenAttack = new Vector2(1, 4);

    public static EnemyManager i { get; private set; }

    public List<EnemyController> enemiesInRange = new List<EnemyController>();
    public  List<EnemyController> allEnemies = new List<EnemyController>();
    public float notAttackTimer = 1;
    private void Start()
    {
        allEnemies = FindObjectsOfType<EnemyController>().ToList();
    }
    private void Awake()
    {
        i = this;
    }

    public void addEnemyInRange(EnemyController enemy)
    {
        if (!enemiesInRange.Contains(enemy))
        {
            enemiesInRange.Add(enemy);
        }
    }

    public void removeEnemyInRange(EnemyController enemy)
    {
        enemiesInRange.Remove(enemy);
    }

    public void Update()
    {
        if (enemiesInRange.Count == 0)
            return;

        if (!enemiesInRange.Any(e => e.IsInState(EnemyStates.Attack)))
        {
            notAttackTimer -= Time.deltaTime;
        }

        if (notAttackTimer <= 0)
        {
            var attackingEnemy = selectEnemyForAttack();
            attackingEnemy.ChangeState(EnemyStates.Attack);

            notAttackTimer = Random.Range(timeRangeBetweenAttack.x, timeRangeBetweenAttack.y);
        }
    }

    EnemyController selectEnemyForAttack()
    {
        return enemiesInRange.OrderByDescending(r => r.CombatMoveTimer).FirstOrDefault();
    }
    public void RegisterEnemy(EnemyController enemy)
    {
        if (!allEnemies.Contains(enemy))
            allEnemies.Add(enemy);
    }

    public void UnregisterEnemy(EnemyController enemy)
    {
        allEnemies.Remove(enemy);

        if (allEnemies.Count == 0)
        {
            Debug.Log("Tất cả quái đã bị tiêu diệt!");
        }
    }

    public bool AllEnemiesDefeated()
    {
        return allEnemies.Count == 0;
    }
}
