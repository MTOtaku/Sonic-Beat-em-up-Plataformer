using UnityEngine;
using Core.Statemachine;

namespace Core.StateMachine {
    public class StateMachine {

        public IState CurrentState { get; private set; }

        public void ChangeState(IState newState){
            CurrentState?.Exit();    
            CurrentState = newState;
            CurrentState.Enter();
        }

        public void Tick(){
            CurrentState?.Tick();
        }
    }
}