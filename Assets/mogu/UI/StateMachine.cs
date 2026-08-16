using System;
using System.Collections;
using System.Collections.Generic;
using Tools.Core;
using UnityEngine;

public interface IState
{
        void OnEnter();
        void OnExit();
        void OnUpdate();
}

public abstract  class StateBase : IState
{
    public virtual void OnEnter()
    {
        
    }

    public virtual void OnExit()
    {
        
    }

    public virtual void OnUpdate()
    {
        
    }
}
public class StateMachine : MonoBehaviour
{
    public StateBase currentState;


    private void Awake()
    {
        Services.Register(this);
    }

    public void ChangeState(StateBase newState)
        {
            if (currentState != null)
            {
                currentState.OnExit();
            }
            currentState = newState;
            if (currentState != null)
            {
                currentState.OnEnter();
            }
        }
    
        private void Update()
        {
            if (currentState != null)
            {
                currentState.OnUpdate();
            }
        }
}
