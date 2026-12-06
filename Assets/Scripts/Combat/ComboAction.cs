using UnityEngine;

namespace Combat {
    [CreateAssetMenu(fileName = "NewComboAction", menuName = "Combat/Combo Action")]
    public class ComboAction : ScriptableObject {

        [field: SerializeField] public float Duration { get; private set; } = 0.3f;
        [field: SerializeField] public int Damage { get; private set; } = 10;

    }
}