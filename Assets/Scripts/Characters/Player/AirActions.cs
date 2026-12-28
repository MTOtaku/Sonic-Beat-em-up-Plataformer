using System.Collections.Generic;
using Characters.Shared;
using UnityEngine;

namespace Characters.Player {
    [RequireComponent(typeof(CharacterMovement))]
    public class AirActions : MonoBehaviour {
        public bool CanAttack { get; private set; } = true;
        public bool HasJump => jumpsUsed < Stats.MaxAirJumps;
        public bool HasDodge => dodgesUsed < Stats.MaxAirDodges;
        public bool HasFlightTime => Stats.MaxFlightTime <= 0f || flightTimeUsed < Stats.MaxFlightTime;

        public bool HasCoyote => hasCoyote
                                 && movement.VerticalVelocity <= 0f
                                 && Time.time - lastGroundedTime <= Stats.CoyoteTime;

        private MovementStats Stats => movement.Stats;

        private CharacterMovement movement;
        private int jumpsUsed;
        private int dodgesUsed;
        private float flightTimeUsed;
        private readonly Dictionary<SpecialAction, int> specialsUsed = new Dictionary<SpecialAction, int>();

        private float lastGroundedTime = float.NegativeInfinity;
        private bool hasCoyote;

        private void Awake(){
            movement = GetComponent<CharacterMovement>();
        }

        public void ConsumeAttack(){
            CanAttack = false;
        }

        public void ConsumeJump(){
            jumpsUsed++;
        }

        public void ConsumeDodge(){
            dodgesUsed++;
        }

        public bool ConsumeFlightTime(float time){
            flightTimeUsed += time;
            return !HasFlightTime;
        }

        public bool TryUseSpecial(SpecialAction special){
            specialsUsed.TryGetValue(special, out int used);

            if (used >= special.MaxAirUses) {
                return false;
            }

            specialsUsed[special] = used + 1;
            return true;
        }

        public void Restore(){
            CanAttack = true;
            jumpsUsed = 0;
            dodgesUsed = 0;
            flightTimeUsed = 0f;
            specialsUsed.Clear();
            lastGroundedTime = Time.time;
            hasCoyote = true;
        }

        public void ConsumeCoyote(){
            hasCoyote = false;
        }
    }
}