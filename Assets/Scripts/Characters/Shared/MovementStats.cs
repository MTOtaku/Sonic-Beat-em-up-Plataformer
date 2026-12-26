using UnityEngine;

namespace Characters.Shared {
    [CreateAssetMenu(fileName = "NewMovementStats", menuName = "Characters/Movement Stats")]
    public class MovementStats : ScriptableObject {

        [field: Header("Chão")]
        [field: SerializeField] public float MoveSpeed { get; private set; } = 5f;
        [field: SerializeField] public float JumpHeight { get; private set; } = 1f;

        [field: Header("Ar")]
        [field: SerializeField] public int MaxAirJumps { get; private set; }

        [field: Tooltip("Altura de cada pulo extra no ar")]
        [field: SerializeField] public float AirJumpHeight { get; private set; } = 0.8f;

        [field: Tooltip("Quantos air dodges por pulo (só vale se o MoveSet tiver Can Air Dodge)")]
        [field: SerializeField] public int MaxAirDodges { get; private set; } = 1;
    }
}