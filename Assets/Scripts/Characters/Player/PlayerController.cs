using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Characters.Player {
    [RequireComponent(typeof(CharacterMovement))]
    public class PlayerController : MonoBehaviour {
        [SerializeField] private CharacterMovement movement;

        private void Awake(){
            movement = GetComponent<CharacterMovement>();
            
        }

        private void Update(){
             
        }
    }
}