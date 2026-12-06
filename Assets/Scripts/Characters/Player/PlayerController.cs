using UnityEngine;
using UnityEngine.InputSystem;
using Characters.Shared;

namespace Characters.Player {
    [RequireComponent(typeof(CharacterMovement))]
    public class PlayerController : MonoBehaviour {
        private CharacterMovement movement;

        private void Awake(){
            movement = GetComponent<CharacterMovement>();
            
        }

        private void Update(){
             
        }
    }
}