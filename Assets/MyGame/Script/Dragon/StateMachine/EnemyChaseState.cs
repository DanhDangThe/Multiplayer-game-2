using UnityEngine;

public class EnemyChaseState : StateMachineBehaviour
{
    private DragonController enemy;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (enemy == null) enemy = animator.GetComponent<DragonController>();
        enemy.agent.speed = enemy.chaseSpeed;
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        enemy.agent.destination = enemy.player.position;

        if (enemy.InAttackRange())
        {
            animator.SetTrigger("Attack");
        }
        else if (!enemy.CanSeePlayer())
        {
            animator.SetTrigger("Patrol");
        }
    }
}
