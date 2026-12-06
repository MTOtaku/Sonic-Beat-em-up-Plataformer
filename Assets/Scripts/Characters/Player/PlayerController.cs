using UnityEngine;
using Characters.Shared;

namespace Characters.Player {
    [RequireComponent(typeof(CharacterMovement))]
    [RequireComponent(typeof(PlayerInputReader))]
    public class PlayerController : MonoBehaviour {
        private CharacterMovement movement;
        private PlayerInputReader reader;

        private void Awake(){
            movement = GetComponent<CharacterMovement>();
            reader = GetComponent<PlayerInputReader>();
        }

        private void Update(){
            reader.ReadInput();

            // Temporário: depois isso vai para os estados
            movement.Move(reader.MoveInput);

            if (reader.JumpPressed) {
                movement.Jump();
            }
        }
    }
}