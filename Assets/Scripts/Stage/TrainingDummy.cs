using UnityEngine;
using Characters.Shared;

namespace Stage {
    [RequireComponent(typeof(Health))]
    public class TrainingDummy : MonoBehaviour {
        private Health health;

        private void Awake(){
            health = GetComponent<Health>();
            
            if (health == null){
                Debug.LogWarning($"{name} tem Hurtbox mas sem Health nele ou nos pais", this);
            }
        }
        
        private void OnEnable(){
            health.Damaged += OnDamaged;
            health.Died += OnDied;
        }

        private void OnDisable(){
            health.Damaged -= OnDamaged;
            health.Died -= OnDied;
        }

        private void OnDamaged(int amount){
            Debug.Log($"Boneco levou {amount} dano, Vida: {health.CurrentHealth}");
        }

        private void OnDied(){
            Debug.Log("Boneco derrotado!");
            gameObject.SetActive(false);
        }
    }
}