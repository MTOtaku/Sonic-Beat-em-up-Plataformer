using System;
using UnityEngine;

namespace Combat {
    [Serializable]
    public class ComboSet {

        [field: SerializeField] public ComboAction[] Combo { get; private set; }

        [field: Header("Finalizadores (substituem o último golpe)")]
        [field: SerializeField] public ComboAction UpFinisher { get; private set; }
        [field: SerializeField] public ComboAction ForwardFinisher { get; private set; }
        [field: SerializeField] public ComboAction BackFinisher { get; private set; }
        [field: SerializeField] public ComboAction DownFinisher { get; private set; }

        public int Length => Combo.Length;
        public bool HasNextHit(int hitIndex) => hitIndex < Combo.Length - 1;

        public ComboAction Choose(int hitIndex, AttackDirection direction){
            bool isLastHit = hitIndex == Combo.Length - 1;

            if (!isLastHit) {
                return Combo[hitIndex];
            }

            ComboAction finisher = null;

            switch (direction) {
                case AttackDirection.Up:
                    finisher = UpFinisher;
                    break;
                case AttackDirection.Forward:
                    finisher = ForwardFinisher;
                    break;
                case AttackDirection.Back:
                    finisher = BackFinisher;
                    break;
                case AttackDirection.Down:
                    finisher = DownFinisher;
                    break;
            }

            return finisher != null ? finisher : Combo[hitIndex];
        }
    }
}