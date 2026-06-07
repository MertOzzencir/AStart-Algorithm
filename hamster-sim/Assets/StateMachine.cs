using System;
using UnityEngine;
[Serializable]
public class StateMachine
{

    private HamsterState currentState;
    public void Initialize(HamsterState startedState)
    {
        currentState = startedState;
        currentState.Enter();
    }
    public void UpdateState()
    {
        currentState.Update();
    }
    public void FixedUpdateState()
    {
        currentState.FixedUpdate();
    }
    public void ChangeState(HamsterState nextState)
    {
        currentState.Exit();
        currentState = nextState;
        Debug.Log("New State: " + currentState);
        currentState.Enter();
    }
}
