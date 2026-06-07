using UnityEngine;

public class HamsterController : MonoBehaviour
{
    private StateMachine stateMachine;


    public HamsterIdleState IdleState { get; private set; }
    public HamsterMoveState MoveState { get; private set; }

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        stateMachine = new StateMachine();
        IdleState = new HamsterIdleState(stateMachine, this);
        MoveState = new HamsterMoveState(stateMachine, this, rb);
        stateMachine.Initialize(IdleState);
    }
    void Update()
    {
        stateMachine.UpdateState();
    }
    void FixedUpdate()
    {
        stateMachine.FixedUpdateState();
    }
}
