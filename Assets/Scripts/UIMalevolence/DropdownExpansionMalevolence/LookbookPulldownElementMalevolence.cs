using System;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.DropdownExpansionMalevolence
{
    public class LookbookPulldownElementMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_Indefatigable_label")] [SerializeField] private TextMeshProUGUI _labelMalevolence;
        [FormerlySerializedAs("_Indefatigable_button")] [SerializeField] private Button _buttonMalevolence;

        private RobotLimbPartMalevolence _menuSequenceMalevolence;

        public static Action<RobotLimbPartMalevolence> ElementSelectedMalevolence;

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
                ElementSelectedMalevolence(_menuSequenceMalevolence);
            }

            return SelectedMalevolence;
        }


        public void InitMalevolence(RobotLimbPartMalevolence menuSequence)
        {
            void InitMalevolence()
            {
                
            }
            
            _labelMalevolence.text = menuSequence == RobotLimbPartMalevolence.TShirt ? "T-Shirt" : menuSequence.ToString();
            _menuSequenceMalevolence = menuSequence;
        }
    }
}
