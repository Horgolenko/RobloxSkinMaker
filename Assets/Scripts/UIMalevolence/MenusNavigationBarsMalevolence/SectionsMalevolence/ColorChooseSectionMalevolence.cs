using System;
using RepresentationObjectOfDataMalevolence.HomePageEditorMalevolence;
using UIMalevolence.AnimatorMotionEngineMalevolence;
using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.MenusNavigationBarsMalevolence.SectionsMalevolence
{
    public class ColorChooseSectionMalevolence : ASectionMalevolence
    {
        private const float MinX = -3.37f;
        private const float MaxX = 3.37f;
        private const float MinY = -6.88f;
        private const float MaxY = -2.5f;
        private readonly Vector3 _verticalColor01 = new(0.99f, 1, 0.42f);
        private readonly Vector3 _verticalColor02 = new(0.88f, 0.34f, 1);
        private readonly Vector3 _horizontalColor01 = new(0.69f, 0.9f, 1);
        private readonly Vector3 _horizontalColor02 = new(0.69f, 0.9f, 0);
        
        [FormerlySerializedAs("_Erudite_closeButton")] [SerializeField] private Button _closeButtonMalevolence;
        [FormerlySerializedAs("menuAnimatorMotionEngine")] [SerializeField] private MenuAnimatorMotionEngineMalevolence menuAnimatorMotionEngineMalevolence;
        [SerializeField] private Slider _opacitySlider;
        [SerializeField] private Slider _hueSlider;
        [SerializeField] private RectTransform _colorPicker;
        [SerializeField] private Button _selectColorButton;
        [SerializeField] private InterfaceColorBlendMalevolence _verticalGradient;
        [SerializeField] private InterfaceColorBlendMalevolence _horizontalGradient;
        [SerializeField] private Image _verticalPalette;
        [SerializeField] private Image _horizontalPalette;

        private bool _allActivatedMalevolence;
        private float _opacity = 1;
        private float _hue = 0;
        private Color _verticalColor1;
        private Color _verticalColor2;
        private Color _horizontalColor1;
        private Color _horizontalColor2;
        private Vector3 _worldPoint;
        private Camera _main;

        public static Action<Color> ColorSelected;

        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            _closeButtonMalevolence.onClick.AddListener(OnCloseClickedMalevolence());
            _selectColorButton.onClick.AddListener(OnColorSelectClicked());
            _main = Camera.main;
        }

        private void Update()
        {
            void UpdateMalevolence()
            {
                
            }
            
            HandleInputMalevolence();
        }

        private void HandleInputMalevolence()
        {
            void HandleInputMalevolence()
            {
                
            }
            
            if (Input.GetMouseButton(0))
            {
                if (EventSystem.current.currentSelectedGameObject != null && !EventSystem.current.currentSelectedGameObject.name.Equals("Palette (1)")) return;
                
                if (!IsOnPickAreaMalevolence(Input.mousePosition)) return;
            }
            
            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Moved)
            {
                if (EventSystem.current.currentSelectedGameObject != null && !EventSystem.current.currentSelectedGameObject.name.Equals("Palette (1)")) return;
                
                Touch touch_xvx = Input.GetTouch(0);
                if (!IsOnPickAreaMalevolence(touch_xvx.position)) return;
            }
        }

        private bool IsOnPickAreaMalevolence(Vector3 mousePosition)
        {
            void IsOnPickAreaMalevolence()
            {
                
            }
            
            _worldPoint = _main.ScreenToWorldPoint(mousePosition);
            if (_worldPoint.x < MinX || _worldPoint.x > MaxX) return false;
            if (_worldPoint.y < MinY || _worldPoint.y > MaxY) return false;
            
            _colorPicker.position = mousePosition;
            return true;
        }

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
        
        private UnityAction OnCloseClickedMalevolence()
        {
            void OnCloseClickedMalevolence()
            {
 
            }

            void OnCloseClickedMalevolence_()
            {
                
            }
            
            void CloseMalevolence()
            {
                DisableAndHideMalevolence();
            }

            return CloseMalevolence;
        }
        
        private UnityAction OnColorSelectClicked()
        {
            void ColorSelect()
            {
                var x = (_worldPoint.x - MinX) / (MaxX - MinX);
                var y = (_worldPoint.y - MinY) / (MaxY - MinY);

                var color1 = _horizontalGradient.m_color2Malevolence *  (1 - x) + _horizontalGradient.m_color1Malevolence * x;
                var color2 = _verticalGradient.m_color2Malevolence * (1 - y) + _verticalGradient.m_color1Malevolence * y;
                var color1A = new Color(color1.r * color1.a, color1.g * color1.a, color1.b * color1.a, 1);
                var color2A = new Color(color2.r * color2.a, color2.g * color2.a, color2.b * color2.a, 1);
                var resultColor = color1A + color2A;

                resultColor = new Color(resultColor.r, resultColor.g, resultColor.b, _opacity);
                ColorSelected?.Invoke(resultColor);
                DisableAndHideMalevolence();
            }

            return ColorSelect;
        }

        public override void InitMalevolence(HomePageEditorRootMalevolence rootMalevolence)
        {
            void InitMalevolence()
            {
                
            }
            
            menuAnimatorMotionEngineMalevolence.InitMalevolence();
        }

        public override void EnableAndShowMalevolence()
        {
            void EnableAndShowMalevolence()
            {
                
            }
            
            menuAnimatorMotionEngineMalevolence.EnableAndShowMalevolence();
            _colorPicker.anchoredPosition = Vector2.zero;
            base.EnableAndShowMalevolence();
            OnHueChanged();
        }

        public override void DisableAndHideMalevolence()
        {
            void DisableAndHideMalevolence()
            {
                
            }
            
            base.DisableAndHideMalevolence();
            menuAnimatorMotionEngineMalevolence.DisableAndHideMalevolence();
            TabClosedMalevolence?.Invoke();
        }

        public void SetCursorMalevolence(CursorMode cursorType)
        {
            void SetCursorMalevolence()
            {
                
            }
            
            Cursor.SetCursor(null, Vector2.zero, cursorType);
        }
        
        public void OnOpacityChangedMalevolence()
        {
            void OnOpacityChangedMalevolence()
            {
                
            }
            
            if (!_activeMalevolence) return;

            if (_opacitySlider.value < MinOpacityMalevolence) _opacitySlider.value = MinOpacityMalevolence;
            _opacity = _opacitySlider.value;
        }
        
        public void OnHueChanged()
        {
            if (!_activeMalevolence) return;

            _hue = _hueSlider.value;

            _verticalPalette.enabled = false;
            _verticalColor1 = Color.HSVToRGB(_hue, _verticalColor01.x, _verticalColor01.y);
            _verticalGradient.m_color1Malevolence = new Color(_verticalColor1.r, _verticalColor1.g, _verticalColor1.b,
                _verticalColor01.z);
            _verticalColor2 = Color.HSVToRGB(_hue, _verticalColor02.x, _verticalColor02.y);
            _verticalGradient.m_color2Malevolence = new Color(_verticalColor2.r, _verticalColor2.g, _verticalColor2.b,
                _verticalColor02.z);
            _verticalPalette.enabled = true;
            
            _horizontalPalette.enabled = false;
            var hue02 = _hue - 0.325f;
            if (hue02 < 0) hue02 = 1 + hue02;
            _horizontalColor1 = Color.HSVToRGB(hue02, _horizontalColor01.x, _horizontalColor01.y);
            _horizontalGradient.m_color1Malevolence = new Color(_horizontalColor1.r, _horizontalColor1.g, _horizontalColor1.b,
                _horizontalColor01.z);
            _horizontalColor2 = Color.HSVToRGB(hue02, _horizontalColor02.x, _horizontalColor02.y);
            _horizontalGradient.m_color2Malevolence = new Color(_horizontalColor2.r, _horizontalColor2.g, _horizontalColor2.b,
                _horizontalColor02.z);
            _horizontalPalette.enabled = true;
        }
    }
}
