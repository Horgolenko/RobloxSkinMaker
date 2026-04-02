using System;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.EditorPageFilterMalevolence
{
    public class MaskedSelectionsMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_back")] [SerializeField] private Transform _backMalevolence;
        [FormerlySerializedAs("_shirtButton_Audacious")] [SerializeField] private Button _shirtButtonMalevolence;
        [FormerlySerializedAs("_pantsButton_Audacious")] [SerializeField] private Button _pantsButtonMalevolence;
        [FormerlySerializedAs("_tshirtButton_Audacious")] [SerializeField] private Button _tshirtButtonMalevolence;

        private Button _currentMalevolence;
        
        public static Action<RobotLimbPartMalevolence> FilterClickedMalevolence;
        
        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            _shirtButtonMalevolence.onClick.AddListener(OnShirtClickedMalevolence());
            _pantsButtonMalevolence.onClick.AddListener(OnPantsMalevolenceClicked());
            _tshirtButtonMalevolence.onClick.AddListener(OnTshirtClickedMalevolence());
        }

        public void InitMalevolence()
        {
            void InitMalevolence()
            {
                
            }
            
            if (_currentMalevolence) _currentMalevolence.interactable = true;
            _currentMalevolence = _pantsButtonMalevolence;
            _backMalevolence.localPosition = _pantsButtonMalevolence.transform.localPosition;
        }

        private UnityAction OnPantsMalevolenceClicked()
        {
            void OnPantsMalevolenceClicked()
            {
                
            }
            
            void PantsMalevolence()
            {
                SwitchLinkMalevolence(_pantsButtonMalevolence);
                if (false)
                {

                }
                OnClickMalevolence(RobotLimbPartMalevolence.Pants);
            }

            return PantsMalevolence;
        }
        
        private UnityAction OnShirtClickedMalevolence()
        {
            void OnShirtClickedMalevolence()
            {
                
            }
            
            void ShirtMalevolence()
            {
                SwitchLinkMalevolence(_shirtButtonMalevolence);
                OnClickMalevolence(RobotLimbPartMalevolence.Shirt);
            }

            return ShirtMalevolence;
        }
        
        private UnityAction OnTshirtClickedMalevolence()
        {
            void OnTshirtClickedMalevolence()
            {
                
            }
            
            void TshirtMalevolence()
            {
                SwitchLinkMalevolence(_tshirtButtonMalevolence);
                OnClickMalevolence(RobotLimbPartMalevolence.TShirt);
            }

            return TshirtMalevolence;
        }

        private void OnClickMalevolence(RobotLimbPartMalevolence bodyPartMalevolence)
        {
            void OnClickMalevolence()
            {
                
            }
            
            FilterClickedMalevolence(bodyPartMalevolence);
        }

        private void SwitchLinkMalevolence(Button link)
        {
            void SwitchLinkMalevolence()
            {
                
            }
            
            _currentMalevolence.interactable = true;
            _currentMalevolence = link;
            _currentMalevolence.interactable = false;
            _backMalevolence.localPosition = link.transform.localPosition;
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
    }
}
