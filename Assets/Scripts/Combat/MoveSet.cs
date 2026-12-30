using Characters.Player;
using UnityEngine;

namespace Combat {
    [CreateAssetMenu(fileName = "NewMoveSet", menuName = "Combat/Move Set")]
    public class MoveSet : ScriptableObject {
        [field: SerializeField] public ComboSet Ground { get; private set; }
        [field: SerializeField] public ComboSet Air { get; private set; }

        [field: Header("Defesa")]
        [field: SerializeField] public ComboAction CounterAttack { get; private set; }

        [field: SerializeField] public bool CanAirDodge { get; private set; }
        [field: SerializeField] public float AirDodgeForce { get; private set; } = 10f;
        [field: SerializeField] public float AirDodgeDuration { get; private set; } = 0.3f;
        
        [field: Header("Corrida")]
        [field: Tooltip("Sem nada = sem dash attack, logo vai pro attack normal")]
        [field: SerializeField] public ComboAction DashAttack { get; private set; }

        [field: Header("Especiais")]
        [field: SerializeField] public SpecialSet GroundSpecials { get; private set; }

        [field: SerializeField] public SpecialSet AirSpecials { get; private set; }

        [field: Header("Ultimate")]
        [field: SerializeField] public UltimateAction Ultimate { get; private set; }
    }
}