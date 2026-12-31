using UnityEngine;

namespace Combat {
    [CreateAssetMenu(fileName = "NewComboAction", menuName = "Combat/Combo Action")]
    public class ComboAction : ScriptableObject {
        [field: SerializeField] public int Damage { get; private set; } = 10;
        [field: SerializeField] public float HitstunDuration { get; private set; } = 0.4f;
        [field: Tooltip("Tempo que o atacante e o atingido congelam no acerto, em segundos. Fraco ~0.05, médio ~0.08, forte ~0.12. 0 = sem hitstop.")]
        [field: SerializeField] public float HitstopDuration { get; private set; } = 0.06f;
        [field: SerializeField] public Vector2 Knockback { get; private set; } = Vector2.zero;
        [field: SerializeField] public int KnockbackPower { get; private set; } = 1;
        [field: SerializeField] public AnimationClip Animation { get; private set; }
        [field: SerializeField] public bool IsGrab { get; private set; }
        [field: SerializeField] public bool IsLauncher { get; private set; }
        [field: SerializeField] public Vector2 SelfImpulse { get; private set; } = Vector2.zero;
        [field: SerializeField] public bool ImpulseOnDashEvent { get; private set; }
        [field: SerializeField] public float GravityScale { get; private set; } = 1f;
        [field: SerializeField] public bool LastsUntilLanding { get; private set; }
        [field: SerializeField] public float LandingTimeout { get; private set; } = 3f;
        [field: SerializeField] public ComboAction LandingFollowUp { get; private set; }
        [field: SerializeField] public float MeterGain { get; private set; } = 5f;
        [field: Tooltip("Ao acertar, o atacante perde o momentum e para de deslizar. Bom pra golpes multi-hit que avançam.")]
        [field: SerializeField] public bool StopOnHit { get; private set; }
        
        public float Duration => Animation.length;
    }
}