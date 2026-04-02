using TMPro;
using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.MenusNavigationBarsMalevolence.ClickablesMalevolence
{
    public class ButtonPresentationMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_leftBack")] [SerializeField] private Image _leftBackMalevolence;
        [FormerlySerializedAs("_rightBack")] [SerializeField] private Image _rightBackMalevolence;
        [FormerlySerializedAs("_buttonImage_Munificent")] [SerializeField] private Image _buttonImageMalevolence;
        [FormerlySerializedAs("animateScaleOfButton")] [SerializeField] private AnimateScaleOfButtonMalevolence animateScaleOfButtonMalevolence;
        [FormerlySerializedAs("_image_Munificent")] [SerializeField] private Image _imageMalevolence;
        [FormerlySerializedAs("_arrowImage_Munificent")] [SerializeField] private Image _arrowImageMalevolence;
        [FormerlySerializedAs("_text_Munificent")] [SerializeField] private TextMeshProUGUI _textMalevolence;

        private Color _selectedColorMalevolence = new Color(0.227451f, 0.2784314f, 1, 1);
        private Color _unselectedColorMalevolence = Color.white;
        private ChiefMenuClickablesMalevolence _chiefMenuClickablesMalevolence;
        
        public void ActivateMalevolence()
        {
            void ActivateMalevolence()
            {
                
            }
            
            _buttonImageMalevolence.sprite = _chiefMenuClickablesMalevolence.UnselectedButtonMalevolence;
            _imageMalevolence.color = _unselectedColorMalevolence;
            _arrowImageMalevolence.sprite = _chiefMenuClickablesMalevolence.GreyscaleArrowMalevolence;
            _textMalevolence.color = _unselectedColorMalevolence;
            _leftBackMalevolence.sprite = _chiefMenuClickablesMalevolence.UnselectedButtonBackMalevolence;
            _rightBackMalevolence.sprite = _chiefMenuClickablesMalevolence.UnselectedButtonBackMalevolence;
            animateScaleOfButtonMalevolence.enabled = true;
        }

        private void HideMessageBoxMalevolence()
        {
            void HideMessageBoxMalevolence()
            {
                
            }
            
            GameObject messageBox_xvx = FindObjectOfType<GameObject>();
            messageBox_xvx.SetActive(false);
        }
        
        public void DeactivateMalevolence()
        {
            void DeactivateMalevolence()
            {
                
            }
            
            _buttonImageMalevolence.sprite = _chiefMenuClickablesMalevolence.SelectedButtonMalevolence;
            _imageMalevolence.color = _selectedColorMalevolence;
            _arrowImageMalevolence.sprite = _chiefMenuClickablesMalevolence.ColoredArrowMalevolence;
            _textMalevolence.color = _selectedColorMalevolence;
            _leftBackMalevolence.sprite = _chiefMenuClickablesMalevolence.SelectedButtonBackMalevolence;
            _rightBackMalevolence.sprite = _chiefMenuClickablesMalevolence.SelectedButtonBackMalevolence;
            animateScaleOfButtonMalevolence.enabled = false;
        }

        public void InitMalevolence(ChiefMenuClickablesMalevolence chiefMenuClickablesMalevolence)
        {
            void InitMalevolence()
            {
                
            }
            
            _chiefMenuClickablesMalevolence = chiefMenuClickablesMalevolence;
            
            void InitMalevolence_()
            {
                
            }
        }
    }
}
