using UnityEngine;

namespace Characters.Shared {
    public class CharacterVisual : MonoBehaviour {

        [SerializeField] private Transform visual;

        public int FacingDirection { get; private set; } = 1;   // 1 = direita, -1 = esquerda

        public void FaceDirection(float x){
            if (Mathf.Approximately(x, 0f)) {
                return;
            }
            FacingDirection = (int)Mathf.Sign(x);
            float yRotation = FacingDirection == 1 ? 0f : 180f;
            visual.localRotation = Quaternion.Euler(0f, yRotation, 0f);
        }

        public void FaceTarget(Vector3 targetPosition){
            FaceDirection(targetPosition.x - transform.position.x);
        }
    }
}