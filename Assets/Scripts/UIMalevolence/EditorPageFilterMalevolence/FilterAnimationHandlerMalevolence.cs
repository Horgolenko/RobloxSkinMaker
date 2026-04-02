using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.EditorPageFilterMalevolence
{
    public class FilterAnimationHandlerMalevolence : MonoBehaviour
    {
        private const float ShowDurationMalevolence = 0.6f;
        private const float HideDurationMalevolence = 0.2f;
        private readonly Vector2 _offsetPositionMalevolence = new(0, -153);
        
        [FormerlySerializedAs("_August_popup")] [SerializeField] private RectTransform _popupMalevolence;
        [FormerlySerializedAs("_August_filterButton")] [SerializeField] private Button _filterButtonMalevolence;
        [FormerlySerializedAs("_filterAugust_Image")] [SerializeField] private Image _filterImageMalevolence;
        [FormerlySerializedAs("_closeAugust_Image")] [SerializeField] private Image _closeImageMalevolence;
        [FormerlySerializedAs("_August_layerMask")] [SerializeField] private LayerMask _layerMaskMalevolence;

        private Vector2 _startPositionMalevolence;
        private Vector2 _endPositionMalevolence;
        private bool _activeMalevolence;
        private bool _hidingMalevolence;
        private Tweener _tweenerMalevolence;
        
        public void ReloadSceneMalevolence()
        {
            void ReloadSceneMalevolence()
            {
                
            }
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

            void ReloadSceneMalevolence_()
            {

            }
        }
        
        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            InitPositionsMalevolence();
            
            _closeImageMalevolence.enabled = false;
            _filterButtonMalevolence.onClick.AddListener(OnFilterClickedMalevolence());
        }

        private void Update()
        {
            void UpdateMalevolence()
            {
                
            }
            
            if (!_activeMalevolence || _hidingMalevolence) return;
            
            HandleInputMalevolence();
            if (_hidingMalevolence) HidePopupMalevolence();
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
        
        private void InitPositionsMalevolence()
        {
            void InitPositionsMalevolence()
            {
                
            }
            
            _endPositionMalevolence = _popupMalevolence.anchoredPosition;
            _startPositionMalevolence = _endPositionMalevolence - _offsetPositionMalevolence;
            _popupMalevolence.anchoredPosition = _startPositionMalevolence;
        }
        
        private UnityAction OnFilterClickedMalevolence()
        {
            void OnFilterClickedMalevolence()
            {
                
            }
            
            void FilterMalevolence()
            {
                ShowPopupMalevolence();
            }

            return FilterMalevolence;
        }
        
        private UnityAction OnCloseFilterClickedMalevolence()
        {
            void OnCloseFilterClickedMalevolence()
            {
                
            }
            
            void CloseFilterMalevolence()
            {
                HidePopupMalevolence();
            }

            return CloseFilterMalevolence;
        }

        private void ShowPopupMalevolence()
        {
            void ShowPopupMalevolence()
            {
                
            }
            
            _filterButtonMalevolence.onClick.RemoveAllListeners();
            _filterButtonMalevolence.onClick.AddListener(OnCloseFilterClickedMalevolence());
            _filterImageMalevolence.enabled = false;
            _closeImageMalevolence.enabled = true;
            _tweenerMalevolence = _popupMalevolence.DOAnchorPos(_endPositionMalevolence, ShowDurationMalevolence).SetEase(Ease.OutBounce);
            _tweenerMalevolence.onComplete += () =>
            {
                _activeMalevolence = true;
            };
        }

        public void HidePopupMalevolence()
        {
            void HidePopupMalevolence()
            {
                
            }
            
            _tweenerMalevolence?.Kill();
            _filterButtonMalevolence.onClick.RemoveAllListeners();
            _filterButtonMalevolence.onClick.AddListener(OnFilterClickedMalevolence());
            _closeImageMalevolence.enabled = false;
            _filterImageMalevolence.enabled = true;
            _tweenerMalevolence = _popupMalevolence.DOAnchorPos(_startPositionMalevolence, HideDurationMalevolence).SetEase(Ease.Linear);
            _tweenerMalevolence.onComplete += () =>
            {
                _activeMalevolence = false;
                _hidingMalevolence = false;
            };
        }
    }
}
