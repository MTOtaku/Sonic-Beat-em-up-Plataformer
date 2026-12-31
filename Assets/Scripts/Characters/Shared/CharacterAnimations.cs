using System;
using UnityEngine;

namespace Characters.Shared {
    [CreateAssetMenu(fileName = "NewCharacterAnimations", menuName = "Characters/Character Animations")]
    public class CharacterAnimations : ScriptableObject {
        [Header("Chão")]
        [SerializeField] private AnimationClip idle;

        [SerializeField] private AnimationClip idleLockOn;
        [SerializeField] private AnimationClip walk;
        [SerializeField] private AnimationClip turn;
        [SerializeField] private AnimationClip run;
        [SerializeField] private AnimationClip runBrake;
        [SerializeField] private AnimationClip quickStep;

        [Header("Ar")]
        [SerializeField] private AnimationClip jump;

        [SerializeField] private AnimationClip airJump;
        [SerializeField] private AnimationClip fly;
        [SerializeField] private AnimationClip fall;
        [SerializeField] private AnimationClip airDodge;
        [SerializeField] private AnimationClip wallSlide;
        [SerializeField] private AnimationClip wallJump;

        [Header("Defesa")]
        [SerializeField] private AnimationClip groundBlockHold;

        [SerializeField] private AnimationClip groundBlockHit;
        [SerializeField] private AnimationClip airBlockHold;
        [SerializeField] private AnimationClip airBlockHit;
        [SerializeField] private AnimationClip parry;

        [Header("Reações")]
        [SerializeField] private AnimationClip hurt;

        [SerializeField] private AnimationClip hurtAirRise;
        [SerializeField] private AnimationClip hurtAirFall;
        [SerializeField] private AnimationClip hurtAirFallLoop;
        [SerializeField] private AnimationClip hurtHighKnockback;
        [SerializeField] private AnimationClip stunGround;
        [SerializeField] private AnimationClip stunAir;
        [SerializeField] private AnimationClip grabbed;
        [SerializeField] private AnimationClip knockdown;
        [SerializeField] private AnimationClip groundBounce;
        [SerializeField] private AnimationClip getUp;

        [Header("Extras (chamadas por nome, ex: animações de agarrado da Ultimate)")]
        [SerializeField] private NamedAnimation[] extras;

        public AnimationClip Idle => idle;
        public AnimationClip IdleLockOn => idleLockOn != null ? idleLockOn : idle;
        public AnimationClip Walk => walk;
        public AnimationClip Turn => turn;
        public AnimationClip QuickStep => quickStep != null ? quickStep : walk;
        public AnimationClip Run => run != null ? run : walk;
        public AnimationClip RunBrake => runBrake != null ? runBrake : idle;

        public AnimationClip Jump => jump;
        public AnimationClip AirJump => airJump != null ? airJump : jump;
        public AnimationClip Fly => fly != null ? fly : fall;
        public AnimationClip Fall => fall;
        public AnimationClip AirDodge => airDodge;
        public AnimationClip WallSlide => wallSlide;
        public AnimationClip WallJump => wallJump;

        public AnimationClip GroundBlockHold => groundBlockHold;
        public AnimationClip GroundBlockHit => groundBlockHit != null ? groundBlockHit : groundBlockHold;
        public AnimationClip AirBlockHold => airBlockHold != null ? airBlockHold : groundBlockHold;
        public AnimationClip AirBlockHit => airBlockHit != null ? airBlockHit : AirBlockHold;
        public AnimationClip Parry => parry;

        public AnimationClip Hurt => hurt;
        public AnimationClip HurtAirRise => hurtAirRise != null ? hurtAirRise : hurt;
        public AnimationClip HurtAirFall => hurtAirFall != null ? hurtAirFall : hurt;
        public AnimationClip HurtAirFallLoop => hurtAirFallLoop;
        public AnimationClip HurtHighKnockback => hurtHighKnockback != null ? hurtHighKnockback : hurt;
        public AnimationClip StunGround => stunGround != null ? stunGround : hurt;
        public AnimationClip StunAir => stunAir != null ? stunAir : hurt;
        public AnimationClip Grabbed => grabbed != null ? grabbed : hurt;
        public AnimationClip Knockdown => knockdown != null ? knockdown : StunGround;
        public AnimationClip GroundBounce => groundBounce != null ? groundBounce : Knockdown;
        public AnimationClip GetUp => getUp;

        // Procura pelo nome: primeiro nos extras, depois nas animações padrão da ficha
        public bool TryGetClip(string clipName, out AnimationClip clip){
            if (TryGetExtra(clipName, out clip)) {
                return true;
            }

            clip = clipName switch {
                nameof(Idle) => Idle,
                nameof(IdleLockOn) => IdleLockOn,
                nameof(Walk) => Walk,
                nameof(Turn) => Turn,
                nameof(Run) => Run,
                nameof(RunBrake) => RunBrake,
                nameof(QuickStep) => QuickStep,
                nameof(Jump) => Jump,
                nameof(AirJump) => AirJump,
                nameof(Fly) => Fly,
                nameof(Fall) => Fall,
                nameof(AirDodge) => AirDodge,
                nameof(WallSlide) => WallSlide,
                nameof(WallJump) => WallJump,
                nameof(GroundBlockHold) => GroundBlockHold,
                nameof(GroundBlockHit) => GroundBlockHit,
                nameof(AirBlockHold) => AirBlockHold,
                nameof(AirBlockHit) => AirBlockHit,
                nameof(Parry) => Parry,
                nameof(Hurt) => Hurt,
                nameof(HurtAirRise) => HurtAirRise,
                nameof(HurtAirFall) => HurtAirFall,
                nameof(HurtAirFallLoop) => HurtAirFallLoop,
                nameof(HurtHighKnockback) => HurtHighKnockback,
                nameof(StunGround) => StunGround,
                nameof(StunAir) => StunAir,
                nameof(Grabbed) => Grabbed,
                nameof(Knockdown) => Knockdown,
                nameof(GroundBounce) => GroundBounce,
                nameof(GetUp) => GetUp,
                _ => null,
            };

            return clip != null;
        }

        private bool TryGetExtra(string extraName, out AnimationClip clip){
            foreach (NamedAnimation extra in extras) {
                if (extra.Name == extraName) {
                    clip = extra.Clip;
                    return clip != null;
                }
            }

            clip = null;
            return false;
        }

        [Serializable]
        public struct NamedAnimation {
            public string Name;
            public AnimationClip Clip;
        }
    }
}