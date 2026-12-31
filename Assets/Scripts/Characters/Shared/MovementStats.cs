using UnityEngine;

namespace Characters.Shared {
    [CreateAssetMenu(fileName = "NewMovementStats", menuName = "Characters/Movement Stats")]
    public class MovementStats : ScriptableObject {
        [field: Header("Chão")]
        [field: SerializeField] public float MoveSpeed { get; private set; } = 5f;

        [field: SerializeField] public float JumpHeight { get; private set; } = 1f;

        [field: Tooltip("Velocidade no eixo Z (profundidade) em relação ao X. 0.6 = anda a 60% da velocidade pra cima e pra baixo.")]
        [field: SerializeField] public float DepthSpeedMultiplier { get; private set; } = 0.6f;

        [field: Tooltip("Quão rápido chega na velocidade máxima no chão. Alto = resposta quase instantânea.")]
        [field: SerializeField] public float Acceleration { get; private set; } = 60f;

        [field: Tooltip("Quão rápido para no chão ao soltar o direcional. Alto = para quase na hora.")]
        [field: SerializeField] public float Deceleration { get; private set; } = 50f;

        [field: Header("Ar")]
        [field: Tooltip("Controle no ar: quão rápido acelera, freia e muda de direção durante um pulo. Menor = pulo mais 'comprometido'.")]
        [field: SerializeField] public float AirAcceleration { get; private set; } = 25f;

        [field: SerializeField] public int MaxAirJumps { get; private set; }

        [field: Tooltip("Altura de cada pulo extra no ar")]
        [field: SerializeField] public float AirJumpHeight { get; private set; } = 0.8f;

        [field: Tooltip("Quantos air dodges por pulo (só vale se o MoveSet tiver Can Air Dodge)")]
        [field: SerializeField] public int MaxAirDodges { get; private set; } = 1;

        [field: Tooltip("Quanto da velocidade de subida sobra ao soltar o pulo cedo. 0.5 = corta pela metade (pulo baixo). 1 = sem pulo variável.")]
        [field: SerializeField] public float JumpCutMultiplier { get; private set; } = 0.5f;

        [field: Tooltip("Tempo pra ainda conseguir pular depois de sair de uma borda andando, em segundos")]
        [field: SerializeField] public float CoyoteTime { get; private set; } = 0.1f;

        [field: Header("Quick Step e Corrida")]
        [field: Tooltip("Velocidade do passo rápido")]
        [field: SerializeField] public float QuickStepSpeed { get; private set; } = 12f;

        [field: Tooltip("Duração do passo, em segundos")]
        [field: SerializeField] public float QuickStepDuration { get; private set; } = 0.2f;

        [field: Tooltip("Tempo invulnerável no começo do passo, em segundos (0 = sem invulnerabilidade)")]
        [field: SerializeField] public float QuickStepInvulnerability { get; private set; } = 0.12f;
        
        [field: Tooltip("Tempo depois do fim do passo até poder dar outro, em segundos")]
        [field: SerializeField] public float QuickStepCooldown { get; private set; } = 0.35f;
        
        [field: Tooltip("Velocidade máxima correndo")]
        [field: SerializeField] public float RunSpeed { get; private set; } = 9f;

        [field: Tooltip("Quão rápido para ao frear a corrida. Menor que a Deceleration do chão, pra a freada durar o bastante pra animação de freio aparecer.")]
        [field: SerializeField] public float RunBrakeDeceleration { get; private set; } = 20f;
        
        [field: Tooltip("Velocidade mínima pra o ataque correndo virar Dash Attack. Abaixo disso, sai o combo normal.")]
        [field: SerializeField] public float DashAttackMinSpeed { get; private set; } = 6f;
        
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