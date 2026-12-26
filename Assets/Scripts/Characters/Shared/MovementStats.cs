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
        
        [field: Header("Voo")]
        [field: Tooltip("Pode voar. No ar, sem pulos extras sobrando, apertar o pulo começa o voo.")]
        [field: SerializeField] public bool CanFly { get; private set; }

        [field: Tooltip("Velocidade subindo enquanto segura o pulo")]
        [field: SerializeField] public float FlyRiseSpeed { get; private set; } = 4f;

        [field: Tooltip("Velocidade descendo sem segurar o pulo (planando)")]
        [field: SerializeField] public float FlyFallSpeed { get; private set; } = 1.5f;

        [field: Tooltip("Tempo total de voo por pulo, em segundos. 0 = sem limite.")]
        [field: SerializeField] public float MaxFlightTime { get; private set; } = 3f;

        [field: Tooltip("Tempo entre dois toques no pulo pra contar como toque duplo (cancela o voo)")]
        [field: SerializeField] public float DoubleTapWindow { get; private set; } = 0.3f;
    }
}