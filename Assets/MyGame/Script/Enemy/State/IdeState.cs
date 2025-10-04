using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdeState : State<EnemyController>
{
    EnemyController enemy;
    public override void Enter(EnemyController owener)
    {
        enemy = owener;
        Debug.Log("Enter idel State");
    }
    public override void Execute()
    {

        foreach (var target in enemy.TagetsInRange)
        {
            var vecToTarget = target.transform.position - transform.position;
            float angle = Vector3.Angle(transform.forward, vecToTarget);
            if (angle <= enemy.fov / 2)
            {
                enemy.Target = target;
                enemy.ChangeState(EnemyStates.CombatMovement);
                break;
            }
        }
    }
    public override void Exit()
    {
        Debug.Log("Exiting idle State");
    }


}
