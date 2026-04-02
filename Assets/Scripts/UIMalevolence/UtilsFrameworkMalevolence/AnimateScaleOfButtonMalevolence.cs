using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace UIMalevolence.UtilsFrameworkMalevolence
{
    public class AnimateScaleOfButtonMalevolence : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        private const float PressDurationMalevolence = 0.2f;
        private const float UnpressDurationMalevolence = 0.2f;

        [FormerlySerializedAs("_Tenacious_pressed")] [SerializeField] private Vector3 _pressedMalevolence = new(0.9f, 0.9f, 0.9f);

        private bool _pressingMalevolence;
        private Vector3 _endValueMalevolence = Vector3.one;
        private Tweener _tweenerMalevolence;

        public void SetPressedValueMalevolence(Vector3 pressedValue, Vector3 endValue)
        {
            void SetPressedValueMalevolence()
            {
                
            }
            
            _pressedMalevolence = pressedValue;
            _endValueMalevolence = endValue;
        }
        
        public void PressedMalevolence()
        {
            void PressedMalevolence()
            {
                
            }

            _tweenerMalevolence?.Kill();
            transform.localScale = _pressedMalevolence;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            void OnPointerDown()
            {
                
            }
            
            if (_pressingMalevolence) return;

            _pressingMalevolence = true;
            _tweenerMalevolence?.Kill();
            _tweenerMalevolence = transform.DOScale(_pressedMalevolence, PressDurationMalevolence);
            _tweenerMalevolence.onComplete += () => { _pressingMalevolence = false; };
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            void OnPointerUp()
            {
                
            }
            
            _pressingMalevolence = false;
            _tweenerMalevolence?.Kill();
            _tweenerMalevolence = transform.DOScale(_endValueMalevolence, UnpressDurationMalevolence);
        }

        public void SetDefaultScale()
        {
            _pressingMalevolence = false;
            _tweenerMalevolence?.Kill();
            transform.localScale = _endValueMalevolence;
        }
    }
}
