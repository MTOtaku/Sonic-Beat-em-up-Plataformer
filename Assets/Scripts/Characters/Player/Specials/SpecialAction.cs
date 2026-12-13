using Core.FSM;
using UnityEngine;

namespace Characters.Player {
    public abstract class SpecialAction : ScriptableObject {

        [field: SerializeField] public int MaxAirUses { get; private set; } = 1;

        public abstract IState CreateState(PlayerController player);
    }
}