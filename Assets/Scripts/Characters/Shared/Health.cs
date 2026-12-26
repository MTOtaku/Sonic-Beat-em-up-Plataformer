using System;
using UnityEngine;

namespace Characters.Shared {
    public class Health : MonoBehaviour {
        [SerializeField] private int maxHealth = 100;

        public int CurrentHealth { get; private set; }
        public int MaxHealth => maxHealth;
        public bool IsDead => CurrentHealth <= 0;
        public float DamageMultiplier { get; private set; } = 1f;

        public event Action<int> Damaged;
        public event Action Died;
        public event Action<int> Healed;

        private void Awake(){
            CurrentHealth = maxHealth;
        }

        public void TakeDamage(int amount){
            if (IsDead) {
                return;
            }

            int finalDamage = Mathf.CeilToInt(amount * DamageMultiplier);
            CurrentHealth = Mathf.Max(CurrentHealth - finalDamage, 0);
            Damaged?.Invoke(finalDamage);

            if (IsDead) {
                Died?.Invoke();
            }
        }

        public void HealFull(){
            if (IsDead) {
                return;
            }

            int healed = maxHealth - CurrentHealth;
            CurrentHealth = maxHealth;
            Healed?.Invoke(healed);
        }

        public void SetDamageMultiplier(float multiplier){
            DamageMultiplier = Mathf.Max(multiplier, 0f);
        }
    }
}