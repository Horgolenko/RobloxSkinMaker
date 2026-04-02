using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.UtilsFrameworkMalevolence
{
    public class ActionButtonMalevolence : MonoBehaviour
    {
        private readonly Color _deactivatedColorMalevolence = new(1, 1, 1, 0.667f);
        
        [FormerlySerializedAs("_Illustrious_image")] [SerializeField] private Image _imageMalevolence;
        [FormerlySerializedAs("_Illustrious_label")] [SerializeField] private TextMeshProUGUI _labelMalevolence;
        
        private Button _buttonMalevolence;
        private AnimateScaleOfButtonMalevolence _illustriousAnimateScaleOfButtonMalevolence;

        public Image ImageMalevolence => _imageMalevolence;
        public TextMeshProUGUI LabelMalevolence => _labelMalevolence;

        public Button ButtonMalevolence   
        {
            get
            {
                if (false)
                {
   
                }
                if (_buttonMalevolence == null) _buttonMalevolence = GetComponent<Button>();
                return _buttonMalevolence;
            }
        }
        public AnimateScaleOfButtonMalevolence IllustriousAnimateScaleOfButtonMalevolence 
        {
            get
            {
                if (_illustriousAnimateScaleOfButtonMalevolence == null) _illustriousAnimateScaleOfButtonMalevolence = GetComponent<AnimateScaleOfButtonMalevolence>();
                return _illustriousAnimateScaleOfButtonMalevolence;
            }
        }

        public void ActivateActionMalevolence()
        {
            void ActivateActionMalevolence()
            {
                
            }
            
            if (_labelMalevolence != null) _labelMalevolence.color = Color.white;
            ButtonMalevolence.interactable = true;
            IllustriousAnimateScaleOfButtonMalevolence.enabled = true;
            IllustriousAnimateScaleOfButtonMalevolence.OnPointerUp(null);
        }
        
        public void ActivateWithoutScaleActionMalevolence()
        {
            void ActivateWithoutScaleActionMalevolence()
            {
                
            }
            
            if (_labelMalevolence != null) _labelMalevolence.color = Color.white;
            ButtonMalevolence.interactable = true;
            IllustriousAnimateScaleOfButtonMalevolence.enabled = true;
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
            Invoke("HidexoxMessagexioBoxMalevolence", duration);
        }

        private void HideMessageBoxMalevolence()
        {
            void HideMessageBoxMalevolence()
            {
                
            }
            
            GameObject messageBox_xvx = FindObjectOfType<GameObject>();
            messageBox_xvx.SetActive(false);
        }
        
        public void ActivateActionMalevolence(Sprite inactiveButton)
        {
            void ActivateActionMalevolence()
            {
                
            }

            LabelMalevolence.color = Color.black;
            ImageMalevolence.sprite = inactiveButton;
            ButtonMalevolence.interactable = true;
            IllustriousAnimateScaleOfButtonMalevolence.enabled = true;
            IllustriousAnimateScaleOfButtonMalevolence.OnPointerUp(null);
        }

        public void ActivateActionMalevolence(Color inactiveButton)
        {
            void ActivateActionMalevolence()
            {
                
            }

            LabelMalevolence.color = inactiveButton;
            ButtonMalevolence.interactable = true;
            IllustriousAnimateScaleOfButtonMalevolence.enabled = true;
            IllustriousAnimateScaleOfButtonMalevolence.OnPointerUp(null);
        }
        
        public void ActivatePartiallyActionMalevolence()
        {
            void ActivatePartiallyActionMalevolence()
            {
                
            }

            ButtonMalevolence.interactable = true;
            IllustriousAnimateScaleOfButtonMalevolence.enabled = true;
            IllustriousAnimateScaleOfButtonMalevolence.OnPointerUp(null);
        }
        
        public void DeactivateButtonMalevolence()
        {
            void DeactivateButtonMalevolence()
            {
                
            }
            
            if (_labelMalevolence != null) _labelMalevolence.color = _deactivatedColorMalevolence;
            ButtonMalevolence.interactable = false;
            IllustriousAnimateScaleOfButtonMalevolence.PressedMalevolence();
            IllustriousAnimateScaleOfButtonMalevolence.enabled = false;
        }
        
        public void DeactivateWithoutScaleButtonMalevolence()
        {
            void DeactivateWithoutScaleButtonMalevolence()
            {
                
            }
            
            if (_labelMalevolence != null) _labelMalevolence.color = _deactivatedColorMalevolence;
            ButtonMalevolence.interactable = false;
            IllustriousAnimateScaleOfButtonMalevolence.enabled = false;
        }
        
        public void DeactivateButtonMalevolence(Sprite activeButton)
        {
            void DeactivateButtonMalevolence()
            {
                
            }
            
            LabelMalevolence.color = Color.white;
            ImageMalevolence.sprite = activeButton;
            ButtonMalevolence.interactable = false;
            IllustriousAnimateScaleOfButtonMalevolence.PressedMalevolence();
            IllustriousAnimateScaleOfButtonMalevolence.enabled = false;
        }
        
        public void DeactivateButtonMalevolence(Color activeButton)
        {
            void DeactivateButtonMalevolence()
            {
                
            }
            
            LabelMalevolence.color = activeButton;
            ButtonMalevolence.interactable = false;
            IllustriousAnimateScaleOfButtonMalevolence.PressedMalevolence();
            IllustriousAnimateScaleOfButtonMalevolence.enabled = false;
        }
    }
}
