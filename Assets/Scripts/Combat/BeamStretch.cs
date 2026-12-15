using UnityEngine;

namespace Combat {
    [RequireComponent(typeof(AttackArea))]
    public class BeamStretch : MonoBehaviour {
        [SerializeField] private SpriteRenderer beamRenderer;
        [SerializeField] private BoxCollider box;
        [SerializeField] private float length = 14f;
        [SerializeField] private float growDuration = 0.25f;
        [SerializeField] private float shrinkDuration = 0.25f;

        private AttackArea area;

        private void Awake(){
            area = GetComponent<AttackArea>();
            Apply(0f, 0f);
        }

        private void LateUpdate(){
            float elapsed = area.Elapsed;
            float start = 0f;
            float end = length;

            if (elapsed < growDuration) {
                end = length * (elapsed / growDuration);
            }

            float shrinkStart = area.Lifetime - shrinkDuration;

            if (elapsed > shrinkStart) {
                start = length * Mathf.Clamp01((elapsed - shrinkStart) / shrinkDuration);
            }

            Apply(start, end);
        }

        private void Apply(float start, float end){
            float size = Mathf.Max(end - start, 0f);
            float center = (start + end) * 0.5f;

            box.center = new Vector3(center, box.center.y, box.center.z);
            box.size = new Vector3(size, box.size.y, box.size.z);

            Transform visual = beamRenderer.transform;
            // O sprite do raio precisa ter o pivô na esquerda
            visual.localPosition = new Vector3(start, visual.localPosition.y, visual.localPosition.z);
            beamRenderer.size = new Vector2(size, beamRenderer.size.y);
        }
    }
}