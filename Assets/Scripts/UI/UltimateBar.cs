using Characters.Player;
using UnityEngine;
using UnityEngine.UI;

namespace UI {
    public class UltimateBar : MonoBehaviour {
        [SerializeField] private UltimateMeter meter;
        [SerializeField] private Image fill;
        [SerializeField] private float fillSpeed = 2f;
        [SerializeField] private Color normalColor = Color.cyan;
        [SerializeField] private Color readyColor = Color.yellow;

        private float targetFill;

        private void OnEnable(){
            meter.Changed += OnMeterChanged;
            targetFill = meter.Normalized;
            fill.fillAmount = targetFill;
        }

        private void OnDisable(){
            meter.Changed -= OnMeterChanged;
        }

        private void OnMeterChanged(float normalized){
            targetFill = normalized;
            fill.color = meter.CanUseUltimate ? readyColor : normalColor;
        }

        private void Update(){
            fill.fillAmount = Mathf.MoveTowards(fill.fillAmount, targetFill, fillSpeed * Time.deltaTime);
        }
    }
}