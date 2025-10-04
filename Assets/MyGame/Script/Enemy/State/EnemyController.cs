using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public enum EnemyStates { Idle, Patrol, CombatMovement ,Attack}
public class EnemyController : MonoBehaviour
{
    [field: SerializeField] public float fov { get; set; } = 180f;
    public List<MeeleFight> TagetsInRange { get; set; } = new List<MeeleFight>();
    public StateMachine<EnemyController> stateMachine { get; private set; }

    Dictionary<EnemyStates, State<EnemyController>> stateDict;
    public NavMeshAgent NavAgent { get; set; }
    public MeeleFight Target { get; set; }
    public float CombatMoveTimer { get; set; } = 0f;
    public Animator Animator { get; private set; }
    public MeeleFight Fighter { get; private set; }
    public Transform patrolPointA;
    public Transform patrolPointB;

    private void Start()
    {
        NavAgent = GetComponent<NavMeshAgent>();
        Animator = GetComponent<Animator>();
        Fighter = GetComponent<MeeleFight>();
        stateDict = new Dictionary<EnemyStates, State<EnemyController>>();
        stateDict[EnemyStates.Idle] = GetComponent<IdeState>();
        stateDict[EnemyStates.CombatMovement] = GetComponent<CombatMovementState>();
        stateDict[EnemyStates.Attack] = GetComponent<AttackStat>();
        stateMachine = new StateMachine<EnemyController>(this);
        stateMachine.ChangeState(stateDict[EnemyStates.Idle]);
        if (EnemyManager.i != null)
            EnemyManager.i.RegisterEnemy(this);
    }
    private void OnDisable()
    {
        // 🔥 Hủy đăng ký khi enemy bị disable/die
        if (EnemyManager.i != null)
            EnemyManager.i.UnregisterEnemy(this);
    }

    public void ChangeState(EnemyStates states)
    {
        stateMachine.ChangeState(stateDict[states]);
    }
    public bool IsInState(EnemyStates state)
    {
        return stateMachine.CurrentState == stateDict[state];
    }
    public void Update()
    {
        stateMachine.Execute();

    }
}
