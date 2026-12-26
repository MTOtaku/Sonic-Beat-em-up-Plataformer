using Characters.Player;
using UnityEngine;
using UnityEngine.UI;

namespace UI {
    public class UltimateBar : MonoBehaviour {
        private static readonly int TransformedHash = Animator.StringToHash("Transformed");
        [SerializeField] private UltimateMeter meter;
        [SerializeField] private Image fill;
        [SerializeField] private float fillSpeed = 2f;
        [SerializeField] private Color normalColor = Color.cyan; // Somente se não houver sprites
        [SerializeField] private Color readyColor = Color.yellow; // Somente se não tiver sprites
        [SerializeField] private FormHandler formHandler;
        [SerializeField] private Sprite transformedSprite;
        [SerializeField] private Image background;
        [SerializeField] private Sprite transformedBackgroundSprite;
        [SerializeField] private Animator barAnimator;

        private float targetFill;
        private Sprite normalSprite;
        private Sprite normalBackgroundSprite;

        private void Awake(){
            normalSprite = fill.sprite;
            normalBackgroundSprite = background.sprite;
        }
        
        private void OnEnable(){
            meter.Changed += OnMeterChanged;
            formHandler.FormChanged += OnFormChanged;
            targetFill = meter.Normalized;
            fill.fillAmount = targetFill;
        }
        
        private void Update(){
            fill.fillAmount = Mathf.MoveTowards(fill.fillAmount, targetFill, fillSpeed * Time.deltaTime);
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
            bool transformed = form != null;

            fill.sprite = transformed && transformedSprite != null ? transformedSprite : normalSprite;
            background.sprite = transformed && transformedBackgroundSprite != null
                ? transformedBackgroundSprite
                : normalBackgroundSprite;
            if (barAnimator != null)
                barAnimator.SetBool(TransformedHash, form != null);
        }
    }
}