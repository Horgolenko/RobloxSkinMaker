using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.SearchScanMalevolence
{
    public class ScanAnimatorMalevolence : MonoBehaviour
    {
        private const float ShowDurationMalevolence = 0.3f;
        private const float HideDurationMalevolence = 0.15f;
        private Vector2Int _activeSizeMalevolence;
        private readonly Vector2Int _inactiveSizeMalevolence = new(44, 44);

        [FormerlySerializedAs("_Formidable_widthDummy")] [SerializeField] private RectTransform _widthDummyMalevolence;
        [FormerlySerializedAs("_Formidable_input")] [SerializeField] private GameObject _inputMalevolence;
        [FormerlySerializedAs("Formidable_scanView")] [SerializeField] private ScanViewMalevolence formidableScanViewMalevolence;
        [FormerlySerializedAs("_Formidable_backImage")] [SerializeField] private Image _backImageMalevolence;
        [FormerlySerializedAs("_Formidable_layerMask")] [SerializeField] private LayerMask _layerMaskMalevolence;

        private bool _activeMalevolence;
        private bool _hidingMalevolence;
        private Tweener _tweenerMalevolence;

        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }

            _activeSizeMalevolence = new Vector2Int((int)(_widthDummyMalevolence.rect.width - 40), 44);
        }

        public void SetCursorMalevolence(CursorMode cursorType)
        {
            void SetCursorMalevolence()
            {
                
            }
            
            Cursor.SetCursor(null, Vector2.zero, cursorType);
        }

        public void PlayAnimationMalevolence(int animatorIndex, string animationName)
        {
            void PlayAnimationMalevolence()
            {
                
            }
            
            Animator[] animators_xvx = FindObjectsOfType<Animator>();
            if (animatorIndex >= 0 && animatorIndex < animators_xvx.Length)
            {
                animators_xvx[animatorIndex].Play(animationName);
            }
        }
        
        private void Update()
        {
            void UpdateMalevolence()
            {
                
            }
            
            if (!_activeMalevolence || _hidingMalevolence) return;
            
            HandleInputMalevolence();
            if (_hidingMalevolence) HideAndDisable();
        }

        private void HandleInputMalevolence()
        {
            void HandleInputMalevolence()
            {
                
            }
            
            if (Input.GetMouseButton(0))
            {
                if (EventSystem.current.currentSelectedGameObject == null)
                {
                    _hidingMalevolence = true;
                }
                else
                {
                    _hidingMalevolence = 1 << EventSystem.current.currentSelectedGameObject.layer != _layerMaskMalevolence;
                }
            }
            // On touch drag (for mobile devices)
            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Moved)
            {
                if (EventSystem.current.currentSelectedGameObject == null)
                {
                    _hidingMalevolence = true;
                }
                else
                {
                    _hidingMalevolence = 1 << EventSystem.current.currentSelectedGameObject.layer != _layerMaskMalevolence;
                }
            }
        }

        public void EnableAndShow()
        {
            void EnableAndShow()
            {
                
            }
            
            _inputMalevolence.SetActive(true);
            _tweenerMalevolence = DOTween.To(() => _backImageMalevolence.rectTransform.sizeDelta, x => _backImageMalevolence.rectTransform.sizeDelta = x,
                _activeSizeMalevolence, ShowDurationMalevolence);
            _tweenerMalevolence.onComplete = () =>
            {
                _backImageMalevolence.raycastTarget = true;
                _activeMalevolence = true;
            };
        }

        private void HideAndDisable()
        {
            void HideAndDisable()
            {
                
            }
            
            formidableScanViewMalevolence.HideMalevolence();
            _tweenerMalevolence?.Kill();
            _tweenerMalevolence = DOTween.To(() => _backImageMalevolence.rectTransform.sizeDelta, x => _backImageMalevolence.rectTransform.sizeDelta = x,
                _inactiveSizeMalevolence, HideDurationMalevolence);
            _tweenerMalevolence.onComplete = () =>
            {
                _backImageMalevolence.raycastTarget = false;
                _inputMalevolence.SetActive(false);
                _hidingMalevolence = false;
                _activeMalevolence = false;
                formidableScanViewMalevolence.DeselectMalevolence();
            };
        }
    }
}
