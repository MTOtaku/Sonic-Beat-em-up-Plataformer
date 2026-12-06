using UnityEngine;
using Characters.Shared;

namespace Characters.Player {
    [RequireComponent(typeof(CharacterMovement))]
    [RequireComponent(typeof(PlayerInputReader))]
    [RequireComponent(typeof(CharacterVisual))]
    public class PlayerController : MonoBehaviour {
        private CharacterMovement movement;
        private PlayerInputReader reader;
        private CharacterVisual visual;
        private void Awake(){
            movement = GetComponent<CharacterMovement>();
            reader = GetComponent<PlayerInputReader>();
            visual = GetComponent<CharacterVisual>();
        }

        private void Update(){
            reader.ReadInput();
            visual.FaceDirection(reader.MoveInput.x);
            // Temporário: depois isso vai para os estados
            movement.Move(reader.MoveInput);

            if (reader.JumpPressed) {
                movement.Jump();
            }
        }
    }
}