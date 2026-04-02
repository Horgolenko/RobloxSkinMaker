using System;
using UIMalevolence.ControlModuleMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public class ColorChooseElementMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_button_Indomitable")] [SerializeField] private Button _buttonMalevolence;

        private SectionControlModuleMalevolence _sectionControlModuleMalevolence;
        private Action _activeMalevolence;

        public static Action ChooseColorMalevolence;

        [Inject]
        private void ConstructMalevolence(UIControlModuleMalevolence uiControlModuleMalevolence)
        {
            void ConstructMalevolence()
            {
                
            }
            
            _sectionControlModuleMalevolence = uiControlModuleMalevolence.SectionControlModuleMalevolence;
        }
        
        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            _buttonMalevolence.onClick.AddListener(OnColorChosenMalevolence());
        }

        private UnityAction OnColorChosenMalevolence()
        {
            void OnColorChosenMalevolence()
            {
                
            }
            
            void ColorMalevolence()
            {
                ChooseColorMalevolence.Invoke();
                _activeMalevolence?.Invoke();
                _sectionControlModuleMalevolence.ShowSectionMalevolence(MenuSequenceMalevolence.ColorChoose);
            }

            return ColorMalevolence;
        }

        public void InitMalevolence(Action active)
        {
            void InitMalevolence()
            {
                
            }
            
            _activeMalevolence = active;
        }
    }
}
