using System;
using Combat;
using UnityEngine;

namespace Characters.Player {
    [Serializable]
    public class SpecialSet {

        [field: SerializeField] public SpecialAction Neutral { get; private set; }
        [field: SerializeField] public SpecialAction Up { get; private set; }
        [field: SerializeField] public SpecialAction Side { get; private set; }
        [field: SerializeField] public SpecialAction Down { get; private set; }

        public SpecialAction Choose(AttackDirection direction){
            switch (direction) {
                case AttackDirection.Up:
                    return Up;
                case AttackDirection.Forward:
                case AttackDirection.Back:
                    return Side;
                case AttackDirection.Down:
                    return Down;
                default:
                    return Neutral;
            }
        }
    }
}