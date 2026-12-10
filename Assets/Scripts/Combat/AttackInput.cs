using UnityEngine;

namespace Combat {
    public static class AttackInput {

        public static AttackDirection ReadDirection(Vector2 input, int facingDirection){
            if (input.sqrMagnitude < 0.25f) {
                return AttackDirection.Neutral;
            }

            if (Mathf.Abs(input.y) > Mathf.Abs(input.x)) {
                return input.y > 0 ? AttackDirection.Up : AttackDirection.Down;
            }

            bool holdingForward = input.x * facingDirection > 0f;
            return holdingForward ? AttackDirection.Forward : AttackDirection.Back;
        }
    }
}