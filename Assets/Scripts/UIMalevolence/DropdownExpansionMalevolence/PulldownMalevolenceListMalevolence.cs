using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UIMalevolence.EnumerationMalevolence;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.DropdownExpansionMalevolence
{
    public class PulldownMalevolenceListMalevolence : APulldownMalevolence
    {
        [FormerlySerializedAs("_Erudite_selectedLabel")] [SerializeField] private TextMeshProUGUI _selectedLabelMalevolence;
        [FormerlySerializedAs("_Erudite_listImage")] [SerializeField] private CanvasGroup _listImageMalevolence;
        [FormerlySerializedAs("_Erudite_elements")] [SerializeField] private PulldownElementMalevolence[] _elementsMalevolence;
        [FormerlySerializedAs("_Erudite_layerMask")] [SerializeField] private LayerMask _layerMaskMalevolence;

        private MenuSequenceMalevolence _currentMenuMalevolence;

        private readonly List<MenuSequenceMalevolence> _possibleMenusMalevolence = new()
        {
            MenuSequenceMalevolence.Stickers,
            MenuSequenceMalevolence.Texture,
            MenuSequenceMalevolence.Cloth,
            MenuSequenceMalevolence.Colors,
            MenuSequenceMalevolence.Loop,
            MenuSequenceMalevolence.Shapes
        };

        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            PulldownElementMalevolence.ElementSelectedMalevolence += OnElementSelectedMalevolence;
        }

        private void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }
 
            PulldownElementMalevolence.ElementSelectedMalevolence -= OnElementSelectedMalevolence;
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
        
        private void OnElementSelectedMalevolence(MenuSequenceMalevolence menuSequenceMalevolence)
        {
            void OnElementSelectedMalevolence()
            {
                
            }
            
            _currentMenuMalevolence = menuSequenceMalevolence;
            HideMalevolence();
            _selectedLabelMalevolence.text = _currentMenuMalevolence.ToString();
        }

        public void InitMalevolence()
        {
            void InitMalevolence()
            {
                
            }
            
            _currentMenuMalevolence = MenuSequenceMalevolence.Stickers;
            _selectedLabelMalevolence.text = _currentMenuMalevolence.ToString();
            DeactivateListMalevolence();
        }

        protected override void ShowMalevolence()
        {
            void ShowMalevolence()
            {
                
            }
            
            base.ShowMalevolence();
            var counter_xvx = 0;
            for (int i = 0; i < _possibleMenusMalevolence.Count; i++)
            {
                if (_possibleMenusMalevolence[i] == _currentMenuMalevolence) continue;

                _elementsMalevolence[counter_xvx].InitMalevolence(_possibleMenusMalevolence[i]);
                counter_xvx++;
            }
            
            _sequenceMalevolence?.Kill();
            _sequenceMalevolence = DOTween.Sequence();
            _tweenerMalevolence = DOTween.To(() => _listImageMalevolence.alpha, x => _listImageMalevolence.alpha = x, 1, ConstantMalevolence.DurationMalevolence);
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
            _tweenerMalevolence = DOTween.To(() => _listImageMalevolence.alpha, x => _listImageMalevolence.alpha = x, 0, ConstantMalevolence.DurationMalevolence);
            _tweenerMalevolence.onComplete += () =>
            {
                DeactivateListMalevolence();
                _listImageMalevolence.interactable = false;
                _listImageMalevolence.blocksRaycasts = false;
                _hidingMalevolence = false;
                _activeMalevolence = false;
            };
            _sequenceMalevolence.Append(_tweenerMalevolence);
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
            Invoke("HiMalevolencedeMessageBox", duration);
        }
    }
}
