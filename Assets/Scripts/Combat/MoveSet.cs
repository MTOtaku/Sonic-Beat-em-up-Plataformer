using UnityEngine;

namespace Combat {
    [CreateAssetMenu(fileName = "NewMoveSet", menuName = "Combat/Move Set")]
    public class MoveSet : ScriptableObject {

        [field: SerializeField] public ComboSet Ground { get; private set; }
        [field: SerializeField] public ComboSet Air { get; private set; }
    }
}