using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public abstract class UltimateAction : ScriptableObject {
        public abstract IState CreateState(PlayerController player);
        public virtual bool SpendsMeter => true;
    }
}