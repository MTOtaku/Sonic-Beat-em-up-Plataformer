using UnityEngine;

namespace Characters.Player {
    [RequireComponent(typeof(LockOn))]
    public class LockOnMarker : MonoBehaviour {

        [SerializeField] private GameObject markerPrefab;
        [SerializeField] private Vector3 offset = new Vector3(0f, 1.2f, 0f);

        private LockOn lockOn;
        private GameObject marker;

        private void Awake(){
            lockOn = GetComponent<LockOn>();

            if (markerPrefab != null) {
                marker = Instantiate(markerPrefab);
                marker.SetActive(false);
            }
        }

        private void LateUpdate(){
            if (marker == null) {
                return;
            }

            bool hasTarget = lockOn.IsLocked;
            marker.SetActive(hasTarget);

            if (hasTarget) {
                marker.transform.position = lockOn.CurrentTarget.transform.position + offset;
            }
        }

        private void OnDestroy(){
            if (marker != null) {
                Destroy(marker);
            }
        }
    }
}