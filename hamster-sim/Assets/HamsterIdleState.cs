
using System;
using UnityEngine;
public class HamsterIdleState : HamsterState
{
    public HamsterIdleState(StateMachine stateMachine,HamsterController owner) : base(stateMachine,owner)
    {
    }

    public override void Enter()
    {
        Debug.Log("Idle State Enter");
    }
    public override void Exit()
    {
        Debug.Log("Idle State Exit");
    }
    public override void Update()
    {
        Debug.Log("Idle State Update");
    }

}
