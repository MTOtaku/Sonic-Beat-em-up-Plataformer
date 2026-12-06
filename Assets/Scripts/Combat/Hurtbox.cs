using Characters.Shared;
using UnityEngine;

namespace Combat {
    [RequireComponent(typeof(Health))]
    public class Hurtbox : MonoBehaviour {
        
        private Health health;
        
        private void Awake(){
            health = GetComponentInParent<Health>();
            if (health == null){
                Debug.LogWarning($"{name} tem Hurtbox mas sem Health nele ou nos pais", this);
            }
        }

        public void TakeHit(int damage){
            health?.TakeDamage(damage);
        }
    }
}