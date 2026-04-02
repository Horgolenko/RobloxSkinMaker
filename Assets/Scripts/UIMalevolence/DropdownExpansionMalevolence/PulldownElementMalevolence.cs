using System;
using TMPro;
using UIMalevolence.EnumerationMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.DropdownExpansionMalevolence
{
    public class PulldownElementMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_Indefatigable_label")] [SerializeField] private TextMeshProUGUI _labelMalevolence;
        [FormerlySerializedAs("_Indefatigable_button")] [SerializeField] private Button _buttonMalevolence;

        private MenuSequenceMalevolence _menuIndefatigableSequenceMalevolence;

        public static Action<MenuSequenceMalevolence> ElementSelectedMalevolence;

        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }

            _buttonMalevolence.onClick.AddListener(OnElementSelectedMalevolence());
        }

        private UnityAction OnElementSelectedMalevolence()
        {
            void OnElementSelectedMalevolence()
            {
                
            }
            
            void SelectedMalevolence()
            {
                ElementSelectedMalevolence(_menuIndefatigableSequenceMalevolence);
            }

            return SelectedMalevolence;
        }


        public void InitMalevolence(MenuSequenceMalevolence menuSequenceMalevolence)
        {
            void InitMalevolence()
            {
                
            }
            
            _labelMalevolence.text = menuSequenceMalevolence.ToString();
            _menuIndefatigableSequenceMalevolence = menuSequenceMalevolence;
        }
    }
}
