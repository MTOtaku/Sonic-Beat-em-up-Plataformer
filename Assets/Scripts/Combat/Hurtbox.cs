using UnityEngine;

namespace Combat {
    public class Hurtbox : MonoBehaviour {
        public void TakeHit(int damage){
            Debug.Log($"{name} levou {damage} de dano");
        }
        
    }
}