using System;
using UnityEngine;

namespace Characters.Shared {
    public class Health : MonoBehaviour {

        [SerializeField] private int maxHealth = 100;

        public int CurrentHealth { get; private set; }
        public int MaxHealth => maxHealth;
        public bool IsDead => CurrentHealth <= 0;

        public event Action<int> Damaged;
        public event Action Died;

        private void Awake(){
            CurrentHealth = maxHealth;
        }

        public void TakeDamage(int amount){
            if (IsDead) {
                return;
            }

            CurrentHealth = Mathf.Max(CurrentHealth - amount, 0);
            Damaged?.Invoke(amount);

            if (IsDead) {
                Died?.Invoke();
            }
        }
    }
}