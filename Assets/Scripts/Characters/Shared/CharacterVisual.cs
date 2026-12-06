using Unity.Mathematics;
using UnityEngine;

namespace Characters.Shared {
    public class CharacterVisual : MonoBehaviour {

        [SerializeField] private Transform visual;

        public int FacingDirection { get; private set; } = 1;   // 1 = direita, -1 = esquerda

        public void FaceDirection(float x){
            if (Mathf.Approximately(x, 0f)) {
                FacingDirection = (int)Mathf.Sign(x);
                
            }
            Vector3 scale = visual.localScale;
            scale.x = Mathf.Abs(x) * FacingDirection;
            visual.localScale = scale;
        }

        public void FaceTarget(Vector3 targetPosition){
            FaceDirection(targetPosition.x - transform.position.x);
        }
    }
}