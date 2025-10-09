using UnityEngine;

public class EnemyPatrolState : StateMachineBehaviour
{
    private DragonController enemy;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (enemy == null) enemy = animator.GetComponent<DragonController>();
        enemy.agent.speed = enemy.patrolSpeed;

        if (enemy.patrolPoints.Length > 0)
        {
            enemy.currentPatrolIndex = 0;
            enemy.agent.destination = enemy.patrolPoints[enemy.currentPatrolIndex].position;
        }
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (enemy.CanSeePlayer())
        {
            animator.SetTrigger("Chase");
            return;
        }

        if (!enemy.agent.pathPending &&
            enemy.agent.remainingDistance <= enemy.agent.stoppingDistance + 0.1f)
        {
            enemy.currentPatrolIndex = (enemy.currentPatrolIndex + 1) % enemy.patrolPoints.Length;
            enemy.agent.destination = enemy.patrolPoints[enemy.currentPatrolIndex].position;
        }
       
    }
}
