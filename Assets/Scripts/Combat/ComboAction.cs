using UnityEngine;

namespace Combat {
    [CreateAssetMenu(fileName = "NewComboAction", menuName = "Combat/Combo Action")]
    public class ComboAction : ScriptableObject {
        
        [field: SerializeField] public int Damage { get; private set; } = 10;
        [field: SerializeField] public float HitstunDuration { get; private set; } = 0.4f;
        [field: SerializeField] public float KnockbackForce { get; private set; } = 2f;
        [field: SerializeField] public AnimationClip Animation { get; private set; }

        public float Duration => Animation.length;
    }
}