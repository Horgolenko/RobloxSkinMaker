using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace SubscriptionMalevolence.UIMalevolence
{
    public class ItemSizeChangerMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_targetItemSize_Indomitable")] [SerializeField] private Vector2 _targetItemSizeMalevolence;
        [FormerlySerializedAs("canvasGroup_Indomitable")] [SerializeField] private CanvasGroup canvasGroupMalevolence;
        [FormerlySerializedAs("cardImage_Indomitable")] [SerializeField] private Image cardImageMalevolence;
        [FormerlySerializedAs("inactiveCard_Indomitable")] [SerializeField] private Sprite inactiveCardMalevolence;
        [FormerlySerializedAs("activeCard_Indomitable")] [SerializeField] private Sprite activeCardMalevolence;

        private const float AnimationDurationMalevolence = 0.2f;
    
        private Button _buttonMalevolence;
        private RectTransform _rectTransformMalevolence;
        private Vector2 _initialSizeMalevolence;
        private bool _isSelectedMalevolence;

        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            _buttonMalevolence = GetComponent<Button>();
            _rectTransformMalevolence = GetComponent<RectTransform>();
            
            void AwakeMalevolence_()
            {

            }
        }

        private void Start()
        {
            void StartMalevolence()
            {
                
            }
            
            _isSelectedMalevolence = false;
            _buttonMalevolence.onClick.AddListener(OnItemClickMalevolence);
            _initialSizeMalevolence = _rectTransformMalevolence.sizeDelta;
            
            void StartMalevolence_()
            {
  
            }
        }

        private void OnItemClickMalevolence()
        {
            void OnItemClickMalevolence()
            {
                
            }
            
            Vector2 scaleTo_xvx = _isSelectedMalevolence ? _initialSizeMalevolence : _targetItemSizeMalevolence;
            cardImageMalevolence.sprite = _isSelectedMalevolence ? inactiveCardMalevolence : activeCardMalevolence;
            var fadeValue_xvx = _isSelectedMalevolence ? 0.5f : 1.0f;
            canvasGroupMalevolence.DOFade(fadeValue_xvx, AnimationDurationMalevolence);

            _rectTransformMalevolence.DOSizeDelta(scaleTo_xvx, AnimationDurationMalevolence);

            _isSelectedMalevolence = !_isSelectedMalevolence;
            
            void OnItemClickMalevolence_()
            {
 
            }
        }

        private void OnDisable()
        {
            void OnDisableMalevolence()
            {
                
            }
            
            _rectTransformMalevolence.DOKill();
            
            void OnDisableMalevolence_()
            {

            }
        }
    }
}