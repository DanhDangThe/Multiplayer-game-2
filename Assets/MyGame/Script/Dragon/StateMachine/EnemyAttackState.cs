using UnityEngine;

public class EnemyAttackState : StateMachineBehaviour
{
    private DragonController enemy;
    private float attackCooldown = 1.5f;
    private float lastAttackTime;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (enemy == null) enemy = animator.GetComponent<DragonController>();
        enemy.agent.ResetPath();
        lastAttackTime = Time.time;
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (!enemy.InAttackRange())
        {
            animator.SetTrigger("Chase");
            return;
        }

        // Xoay mặt về player
        Vector3 direction = (enemy.player.position - enemy.transform.position).normalized;
        direction.y = 0; // giữ không xoay lên xuống
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            enemy.transform.rotation = Quaternion.Slerp(
                enemy.transform.rotation,
                lookRotation,
                Time.deltaTime * 5f // tốc độ xoay
            );
        }

        // Gây damage
        if (Time.time >= lastAttackTime + attackCooldown)
        {
            Debug.Log("Enemy Attack!");
            // TODO: gọi hàm gây damage cho Player
            lastAttackTime = Time.time;
        }
    }

}
