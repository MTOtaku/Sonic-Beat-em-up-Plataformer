using Characters.Player;
using UnityEngine;
using UnityEngine.UI;

namespace UI {
    public class UltimateBar : MonoBehaviour {
        [SerializeField] private UltimateMeter meter;
        [SerializeField] private Image fill;
        [SerializeField] private float fillSpeed = 2f;
        [SerializeField] private Color normalColor = Color.cyan; // Somente se não houver sprites
        [SerializeField] private Color readyColor = Color.yellow; // Somente se não tiver sprites
        [SerializeField] private FormHandler formHandler;
        [SerializeField] private Sprite transformedSprite;

        private float targetFill;
        private Sprite normalSprite;
        
        private void Awake(){
            normalSprite = fill.sprite;
        }
        
        private void OnEnable(){
            meter.Changed += OnMeterChanged;
            formHandler.FormChanged += OnFormChanged;
            targetFill = meter.Normalized;
            fill.fillAmount = targetFill;
        }

        private void OnDisable(){
            meter.Changed -= OnMeterChanged;
            formHandler.FormChanged -= OnFormChanged;
        }

        private void OnMeterChanged(float normalized){
            targetFill = normalized;
            fill.color = meter.CanUseUltimate ? readyColor : normalColor;
        }
        
        private void OnFormChanged(TransformationUltimate form){
            bool transformed = form != null && transformedSprite != null;
            fill.sprite = transformed ? transformedSprite : normalSprite;
        }
        
        private void Update(){
            fill.fillAmount = Mathf.MoveTowards(fill.fillAmount, targetFill, fillSpeed * Time.deltaTime);
        }
    }
}