using Combat;
using UnityEngine;

namespace Characters.Shared {
    public class Toughness : MonoBehaviour {
        [SerializeField] private int armor = 0;
        [SerializeField] private int throwThreshold = 4;
        [SerializeField] private float wallStunDuration = 1.5f;
        [SerializeField] private float parryStunDuration = 1f;

        [Header("Ar")]
        
        [Tooltip("Peso no ar. 1 = gravidade normal. Maior cai mais rápido (mais difícil de combar), menor flutua mais.")]
        [SerializeField] private float airGravityScale = 1f;
        
        [Tooltip("Pausa no ar depois de cada golpe, em segundos. Precisa ser longa o bastante pro próximo golpe do combo acertar antes do inimigo cair da hitbox.")]
        [SerializeField] private float hangTime = 0.15f;
        // Para achar um hangtime bom: olhe no Animation quanto tempo passa entre o HitboxOn de um golpe aereo para outro
        
        [Tooltip("Gravidade durante a pausa. Baixa segura o inimigo no lugar. Não use 0: um inimigo subindo continuaria subindo.")]
        [SerializeField] private float hangGravityScale = 0.2f;
        
        [Tooltip("Quanto a pausa diminui a cada golpe seguido no ar (anti-combo-infinito). 0.7 = cada pausa tem 70% da anterior. 1 = nunca diminui.")]
        [SerializeField] private float hangDecay = 0.7f;

        [Header("Chão")]
        [Tooltip("Tempo mínimo caído depois de um lançamento, mesmo que o hitstun do golpe já tenha acabado no ar.")]
        [SerializeField] private float minKnockdownTime = 0.6f;
        
        [Header("Quique no chão")]
        [Tooltip("Quanto da velocidade de queda vira quique quando o inimigo arremessado bate no chão. 0 = sem quique.")]
        [SerializeField] private float groundBounceFactor = 0.35f;

        [Tooltip("Quiques mais fracos que isso são ignorados (evita um quique minúsculo em quedas curtas).")]
        [SerializeField] private float minGroundBounceSpeed = 3f;
        
        [Tooltip("Freio horizontal enquanto voa lançado ou quicando. Baixo = voa longe mantendo a velocidade. O padrão do chão é 20.")]
        [SerializeField] private float airDrag = 3f;

        [Tooltip("Quanto da velocidade pra frente sobra a cada quique. 0.7 = perde 30% a cada quique.")]
        [SerializeField] private float bounceHorizontalKeep = 0.7f;

        public float AirDrag => airDrag;
        public float BounceHorizontalKeep => bounceHorizontalKeep;
        public float GroundBounceFactor => groundBounceFactor;
        public float MinGroundBounceSpeed => minGroundBounceSpeed;
        
        private bool hasOverride;
        private int overrideArmor;
        private int overrideThrowThreshold;

        private int Armor => hasOverride ? overrideArmor : armor;
        private int ThrowThreshold => hasOverride ? overrideThrowThreshold : throwThreshold;

        public float ParryStunDuration => parryStunDuration;
        public float WallStunDuration => wallStunDuration;
        public float AirGravityScale => airGravityScale;
        public float HangTime => hangTime;
        public float HangGravityScale => hangGravityScale;
        public float HangDecay => hangDecay;
        public float MinKnockdownTime => minKnockdownTime;

        public HitReaction Evaluate(HitData hit){
            if (hit.Power < Armor) {
                return HitReaction.Armored;
            }

            if (hit.Power >= ThrowThreshold) {
                return HitReaction.Thrown;
            }

            return HitReaction.Hurt;
        }

        public void SetOverride(int newArmor, int newThrowThreshold){
            overrideArmor = newArmor;
            overrideThrowThreshold = newThrowThreshold;
            hasOverride = true;
        }

        public void ClearOverride(){
            hasOverride = false;
        }
    }
}