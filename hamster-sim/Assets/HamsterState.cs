using UnityEngine;

public class HamsterState
{
    public StateMachine StateMachine;
    public HamsterController Owner;
    public HamsterState(StateMachine stateMachine, HamsterController owner)
    {
        StateMachine = stateMachine;
        Owner = owner;
    }
    public virtual void Enter()
    {

    }
    public virtual void Update()
    {

    }
    public virtual void FixedUpdate()
    {
        
    }
    public virtual void Exit()
    {

    }
    public void OnNewFeed(Vector3 pos)
    {
        Owner.MoveState.SetDestination(pos);
        StateMachine.ChangeState(Owner.MoveState);
    }

}





