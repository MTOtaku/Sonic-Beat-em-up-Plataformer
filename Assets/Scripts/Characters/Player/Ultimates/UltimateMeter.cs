using System;
using UnityEngine;

namespace Characters.Player {
    public class UltimateMeter : MonoBehaviour {
        [SerializeField] private float maxMeter = 100f;
        [SerializeField] private float ultimateCost = 100f;

        public float Current { get; private set; }
        public float Max => maxMeter;
        public float Normalized => Current / maxMeter;
        public bool CanUseUltimate => Current >= ultimateCost;
        public bool CanGain { get; private set; } = true;
        public bool IsEmpty => Current <= 0f;

        public event Action<float> Changed;

        public void Add(float amount){
            if (!CanGain || amount <= 0f) {
                return;
            }

            SetMeter(Current + amount);
        }

        public void Drain(float amount){
            if (amount <= 0f) {
                return;
            }

            SetMeter(Current - amount);
        }

        public void SetCanGain(bool value){
            CanGain = value;
        }

        public bool TrySpendUltimate(){
            if (!CanUseUltimate) {
                return false;
            }

            SetMeter(Current - ultimateCost);
            return true;
        }

        private void SetMeter(float value){
            float clamped = Mathf.Clamp(value, 0f, maxMeter);

            if (Mathf.Approximately(clamped, Current)) {
                return;
            }

            Current = clamped;
            Changed?.Invoke(Normalized);
        }
    }
}