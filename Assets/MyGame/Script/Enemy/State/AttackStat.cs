using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackStat : State<EnemyController>
{
    [SerializeField] public float attackDistance = 4f;
    bool isAttacKing;
    EnemyController enemy;

    public override void Enter(EnemyController owener)
    {
        enemy = owener;
        enemy.NavAgent.stoppingDistance = 2f; // nhỏ hơn attackDistance
    }

    public override void Execute()
    {
        if (isAttacKing) return;

        enemy.NavAgent.SetDestination(enemy.Target.transform.position);

        if (Vector3.Distance(enemy.Target.transform.position, enemy.transform.position) <= attackDistance)
        {
            enemy.StartCoroutine(Attack());
        }
    }

    IEnumerator Attack()
    {
        isAttacKing = true;
        enemy.NavAgent.isStopped = true;

        enemy.Animator.applyRootMotion = true;
        enemy.Fighter.TryToAttack();

        yield return new WaitUntil(() => enemy.Fighter.attackState == AttackState.idle);

        enemy.Animator.applyRootMotion = false;
        enemy.NavAgent.isStopped = false;
        isAttacKing = false;

        enemy.ChangeState(EnemyStates.CombatMovement);
    }
}
