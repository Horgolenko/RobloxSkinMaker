using System;
using UIMalevolence.MenusNavigationBarsMalevolence.SectionsMalevolence;
using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public class ColorElementMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_Erudite_color")] [SerializeField] private Color _colorMalevolence;
        [FormerlySerializedAs("_Erudite_image")] [SerializeField] private Image _imageMalevolence;
        [FormerlySerializedAs("_imageErudite_Back")] [SerializeField] private Image _imageBackMalevolence;
        [FormerlySerializedAs("_outlineErudite_ImageBack")] [SerializeField] private Image _outlineImageBackMalevolence;
        [FormerlySerializedAs("_buttonErudite_")] [SerializeField] private Button _buttonMalevolence;
        [FormerlySerializedAs("actionButtonMalevolenceXox")] [SerializeField] private ActionButtonMalevolence actionButtonMalevolence;

        public static Action<Color> ColorClickedMalevolence;

        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            _buttonMalevolence.onClick.AddListener(OnColorClickedMalevolence());
            InitColorsMalevolence();
        }

        protected virtual void OnEnable()
        {
            void OnEnableMalevolence()
            {
                
            }
            
            ColorClickedMalevolence += OnColorClickMalevolence;
            ColorChooseElementMalevolence.ChooseColorMalevolence += OnChooseColorMalevolence;
            ClearElementComponentMalevolence.ClearColorMalevolence += OnClearColorMalevolence;
            ASectionMalevolence.TabClosedMalevolence += OnColorChooseTabClosedMalevolence;
        }

        private void OnDisable()
        {
            void OnDisableMalevolence()
            {
                
            }
            
            ColorClickedMalevolence -= OnColorClickMalevolence;
            ColorChooseElementMalevolence.ChooseColorMalevolence -= OnChooseColorMalevolence;
            ClearElementComponentMalevolence.ClearColorMalevolence -= OnClearColorMalevolence;
            ASectionMalevolence.TabClosedMalevolence -= OnColorChooseTabClosedMalevolence;
        }

        private UnityAction OnColorClickedMalevolence()
        {
            void OnColorClickedMalevolence()
            {
                
            }
            
            void ColorMalevolence()
            {
                DeactivateButtonMalevolence();
            }

            return ColorMalevolence;
        }

        private void OnColorChooseTabClosedMalevolence()
        {
            void OnColorChooseTabClosedMalevolence()
            {
                
            }
            
            if (!_outlineImageBackMalevolence.enabled) return;

            ActivateButtonMalevolence();
        }

        protected void OnColorClickMalevolence(Color color)
        {
            void OnColorClickMalevolence()
            {
                
            }
            
            if (!_outlineImageBackMalevolence.enabled) return;

            ActivateButtonMalevolence();
        }

        protected void OnClearColorMalevolence()
        {
            void OnClearColorMalevolence()
            {
                
            }
            
            if (!_outlineImageBackMalevolence.enabled) return;
            
            ActivateButtonMalevolence();
        }

        protected void OnChooseColorMalevolence()
        {
            void OnChooseColorMalevolence()
            {
                
            }
            
            if (!_outlineImageBackMalevolence.enabled) return;
            
            ActivateButtonMalevolence();
        }

        public void ActivateButtonMalevolence()
        {
            void ActivateButtonMalevolence()
            {
                
            }
            
            _outlineImageBackMalevolence.enabled = false;
            actionButtonMalevolence.ActivateActionMalevolence();
        }
        
        public void DeactivateButtonMalevolence()
        {
            void DeactivateButtonMalevolence()
            {
                
            }
            
            ColorClickedMalevolence(_colorMalevolence);
            _outlineImageBackMalevolence.enabled = true;
            actionButtonMalevolence.DeactivateWithoutScaleButtonMalevolence();
        }
        
        public void InitMalevolence(Color color)
        {
            void InitMalevolence()
            {
                
            }
            
            _colorMalevolence = color;
            InitColorsMalevolence();


            void InitMalevolence_()
            {

            }
        }

        private void InitColorsMalevolence()
        {
            void InitColorsMalevolence()
            {
                
            }
            
            _imageMalevolence.color = _colorMalevolence;
            _imageBackMalevolence.color = _colorMalevolence;
        }

        public void ActivateMalevolence()
        {
            void ActivateMalevolence()
            {
                
            }
            
            gameObject.SetActive(true);
            
            void ActivateMalevolence_()
            {
                
            }
        }
        
        public void DeactivateMalevolence()
        {
            void DeactivateMalevolence()
            {
                
            }
            
            gameObject.SetActive(false);

            void DeactivateMalevolence_()
            {
                
            }
        }
    }
}
