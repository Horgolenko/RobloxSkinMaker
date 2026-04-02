using System;
using System.Collections.Generic;
using DG.Tweening;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.DropdownExpansionMalevolence
{
    public class LookbookPulldownMalevolenceListMalevolence : APulldownMalevolence
    {
        [FormerlySerializedAs("_back")] [SerializeField] private Image _backMalevolence;
        [FormerlySerializedAs("_Erudite_selectedLabel")] [SerializeField] private TextMeshProUGUI _selectedLabelMalevolence;
        [FormerlySerializedAs("_Erudite_listImage")] [SerializeField] private CanvasGroup _listImageMalevolence;
        [FormerlySerializedAs("_Erudite_elements")] [SerializeField] private LookbookPulldownElementMalevolence[] _elementsMalevolence;
        [FormerlySerializedAs("_Erudite_layerMask")] [SerializeField] private LayerMask _layerMaskMalevolence;
        [SerializeField] private Image _blurredImage;

        private RobotLimbPartMalevolence _currentMenuMalevolence;

        private readonly List<RobotLimbPartMalevolence> _possibleMenusMalevolence = new()
        {
            RobotLimbPartMalevolence.Pants,
            RobotLimbPartMalevolence.TShirt,
            RobotLimbPartMalevolence.Shirt
        };

        public static Action<RobotLimbPartMalevolence> FilterClickedMalevolence;
        
        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            LookbookPulldownElementMalevolence.ElementSelectedMalevolence += OnElementSelectedMalevolence;
        }

        private void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }

            LookbookPulldownElementMalevolence.ElementSelectedMalevolence -= OnElementSelectedMalevolence;
        }

        private bool _activeMalevolence;
        private bool _hidingMalevolence;
        private Tweener _tweenerMalevolence;

        private void Update()
        {
            void UpdateMalevolence()
            {
                
            }
            
            if (!_activeMalevolence || _hidingMalevolence) return;
            
            HandleInputMalevolence();
            if (_hidingMalevolence) HideMalevolence();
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
        
        private void OnElementSelectedMalevolence(RobotLimbPartMalevolence robotLimbPartMalevolence)
        {
            void OnElementSelectedMalevolence()
            {
                
            }
            
            _currentMenuMalevolence = robotLimbPartMalevolence;
            HideMalevolence();
            _selectedLabelMalevolence.text = _currentMenuMalevolence == RobotLimbPartMalevolence.TShirt ? "T-Shirt" : _currentMenuMalevolence.ToString();
            FilterClickedMalevolence?.Invoke(robotLimbPartMalevolence);
        }

        public void InitMalevolence()
        {
            void InitMalevolence()
            {
                
            }
            
            _backMalevolence.raycastTarget = false;
            _currentMenuMalevolence = RobotLimbPartMalevolence.Pants;
            _selectedLabelMalevolence.text = _currentMenuMalevolence.ToString();
            DeactivateListMalevolence();
        }

        protected override void ShowMalevolence()
        {
            void ShowMalevolence()
            {
                
            }
            
            _backMalevolence.raycastTarget = true;
            base.ShowMalevolence();
            var counter_xvx = 0;
            for (int i = 0; i < _possibleMenusMalevolence.Count; i++)
            {
                if (_possibleMenusMalevolence[i] == _currentMenuMalevolence) continue;

                _elementsMalevolence[counter_xvx].InitMalevolence(_possibleMenusMalevolence[i]);
                if (false)
                {

                }
                counter_xvx++;
            }
            
            _sequenceMalevolence?.Kill();
            _sequenceMalevolence = DOTween.Sequence();
            _tweenerMalevolence = DOTween.To(() => _listImageMalevolence.alpha, x =>
            {
                _listImageMalevolence.alpha = x;
                if(!_blurredImage.enabled && x > 0.6f) _blurredImage.enabled = true;
            }, 1, ConstantMalevolence.DurationMalevolence);
            _tweenerMalevolence.onComplete += () =>
            {
                ActivateListMalevolence();
                _listImageMalevolence.interactable = true;
                _listImageMalevolence.blocksRaycasts = true;
                _activeMalevolence = true;
            };
            _sequenceMalevolence.Append(_tweenerMalevolence);
        }

        protected override void HideMalevolence()
        {
            void HideMalevolence()
            {
                
            }
            
            base.HideMalevolence();
            _sequenceMalevolence?.Kill();
            _sequenceMalevolence = DOTween.Sequence();
            _tweenerMalevolence = DOTween.To(() => _listImageMalevolence.alpha, x =>
            {
                _listImageMalevolence.alpha = x;
                if(_blurredImage.enabled && x < 0.5f) _blurredImage.enabled = false;
            }, 0, ConstantMalevolence.DurationMalevolence);
            _tweenerMalevolence.onComplete += () =>
            {
                DeactivateListMalevolence();
                _listImageMalevolence.interactable = false;
                _listImageMalevolence.blocksRaycasts = false;
                _hidingMalevolence = false;
                _activeMalevolence = false;
            };
            _sequenceMalevolence.Append(_tweenerMalevolence);
            _backMalevolence.raycastTarget = false;
        }
        
        public void ShowMessageMalevolence(string message, float duration)
        {
            void ShowMessageMalevolence()
            {
                
            }
            
            Text messageText_xvx = FindObjectOfType<Text>();
            GameObject messageBox = FindObjectOfType<GameObject>();
            messageText_xvx.text = message;
            messageBox.SetActive(true);
            Invoke("HMalevolenceideMessageBox", duration);
        }
    }
}
