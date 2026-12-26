using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public abstract class UltimateAction : ScriptableObject {
        public virtual bool SpendsMeter => true;
        public abstract IState CreateState(PlayerController player);
    }
}