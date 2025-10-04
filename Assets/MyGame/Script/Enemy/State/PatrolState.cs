using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatrolState : State<EnemyController>
{
    private Transform pointA;
    private Transform pointB;
    private Transform currentTarget;

    public override void Enter(EnemyController owner)
    {
        // Lấy 2 điểm tuần tra từ EnemyController
        pointA = owner.patrolPointA;
        pointB = owner.patrolPointB;

        currentTarget = pointA;
        MoveToTarget(owner);
    }

    public override void Execute()
    {
        EnemyController owner = GetComponent<EnemyController>();
        if (owner == null || owner.NavAgent == null) return;

        if (!owner.NavAgent.pathPending && owner.NavAgent.remainingDistance <= owner.NavAgent.stoppingDistance)
        {
            // Đổi điểm khi đến nơi
            currentTarget = (currentTarget == pointA) ? pointB : pointA;
            MoveToTarget(owner);
        }
    }

    public override void Exit()
    {
        EnemyController owner = GetComponent<EnemyController>();
        if (owner != null && owner.NavAgent != null)
            owner.NavAgent.ResetPath();
    }

    private void MoveToTarget(EnemyController owner)
    {
        if (currentTarget != null)
        {
            owner.NavAgent.isStopped = false;
            owner.NavAgent.SetDestination(currentTarget.position);
        }
    }
}