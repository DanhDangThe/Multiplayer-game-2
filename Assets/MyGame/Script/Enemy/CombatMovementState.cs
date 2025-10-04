using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum AICombatstates { Idle, Chase, Circling }
public class CombatMovementState : State<EnemyController>
{
    AICombatstates state;
    EnemyController enemy;
    [SerializeField] float circlingSpeed = 20f;
    [SerializeField] float distanToStand = 3f;
    [SerializeField] float abjustDistanceTheshold = 1f;
    [SerializeField] Vector2 IdleTimeRange = new Vector2(2, 5);
    [SerializeField] Vector2 CirclingTimeRange = new Vector2(3, 6);
    int circlingDir = 1;
    float timer = 0f;
    public override void Enter(EnemyController owener)
    {
        Debug.Log("Enter chase State");
        enemy = owener;
        enemy.NavAgent.stoppingDistance = distanToStand;
        enemy.CombatMoveTimer = 0f;
    }
    public override void Execute()
    {

        if (Vector3.Distance(enemy.Target.transform.position, enemy.transform.position) > distanToStand + abjustDistanceTheshold)
            StartChase();
        if (state == AICombatstates.Idle)
        {
            if (timer <= 0)
            {
              
                    StartIdle();
            }
        }
        else if (state == AICombatstates.Chase)
        {
            if (Vector3.Distance(enemy.Target.transform.position, enemy.transform.position) <= distanToStand + 0.03f)
            {
                StartIdle();
                return;
            }
            enemy.NavAgent.SetDestination(enemy.Target.transform.position);
        }
        enemy.NavAgent.SetDestination(enemy.Target.transform.position);
        enemy.Animator.SetFloat("moveAmount", enemy.NavAgent.velocity.magnitude / enemy.NavAgent.speed);

        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
        enemy.CombatMoveTimer += Time.deltaTime;
    }
    void StartChase()
    {
        state = AICombatstates.Chase;
        enemy.Animator.SetBool("CombatMode", false);
    }
    void StartIdle()
    {
        state = AICombatstates.Idle;
        timer = Random.Range(IdleTimeRange.x, IdleTimeRange.y);
        enemy.Animator.SetBool("CombatMode", true);
       
    }
   
    public override void Exit()
    {
        Debug.Log("Exiting chase State");
        enemy.CombatMoveTimer = 0f;
    }

}
