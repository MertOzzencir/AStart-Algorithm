using UnityEngine;
using UnityEngine.Rendering.RenderGraphModule;

public class HamsterMoveState : HamsterState
{
    private Rigidbody rb;
    private Vector3 destination;
    public HamsterMoveState(StateMachine stateMachine, HamsterController owner, Rigidbody rigidbody) : base(stateMachine, owner)
    {
        rb = rigidbody;
    }
    public void SetDestination(Vector3 newDestination)
    {
        destination = newDestination;
        destination.y = 0;
    }
    public override void Enter()
    {
    }
    public override void Exit()
    {
    }
    public override void Update()
    {
        if (Vector3.Distance(Owner.transform.position, destination) < 1.5f)
        {
            StateMachine.ChangeState(Owner.IdleState);
        }
    }
    public override void FixedUpdate()
    {
        rb.linearVelocity = (destination - Owner.transform.position).normalized * 2f;
    }
}