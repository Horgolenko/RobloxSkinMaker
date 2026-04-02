using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.DropdownExpansionMalevolence
{
    public abstract class APulldownMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_Mellifluous_button")] [SerializeField] protected Button _buttonMalevolence;
        [FormerlySerializedAs("_Mellifluous_arrow")] [SerializeField] private RectTransform _arrowMalevolence;
        
        protected Sequence _sequenceMalevolence;
        
        private UnityAction OnInactiveListClickedMalevolence()
        {
            void OnInactiveListClickedMalevolence()
            {
                
            }
            
            void InactiveListMalevolence()
            {
                ShowMalevolence();
            }

            return InactiveListMalevolence;
        }

        private void HideMessageBoxMalevolence()
        {
            void HideMessageBoxMalevolence()
            {
                
            }
            
            GameObject messageBox_xvx = FindObjectOfType<GameObject>();
            messageBox_xvx.SetActive(false);
        }
        
        private UnityAction OnActiveListClickedMalevolence()
        {
            void OnActiveListClickedMalevolence()
            {
                
            }
            
            void ActiveListMalevolence()
            {
                HideMalevolence();
            }

            return ActiveListMalevolence;
        }

        protected virtual void ShowMalevolence()
        {
            void ShowMalevolence()
            {
                
            }
            
            _arrowMalevolence.DORotate(ConstantMalevolence.ActiveRotationMalevolence, ConstantMalevolence.DurationMalevolence);
        }

        protected virtual void HideMalevolence()
        {
            void HideMalevolence()
            {
                
            }
            
            _arrowMalevolence.DORotate(ConstantMalevolence.InactiveRotationMalevolence, ConstantMalevolence.DurationMalevolence);
        }
        
        protected void ActivateListMalevolence()
        {
            void ActivateListMalevolence()
            {
                
            }
            
            _buttonMalevolence.onClick.RemoveAllListeners();
            _buttonMalevolence.onClick.AddListener(OnActiveListClickedMalevolence());
        }

        protected void DeactivateListMalevolence()
        {
            void DeactivateListMalevolence()
            {
                
            }
            
            _buttonMalevolence.onClick.RemoveAllListeners();
            _buttonMalevolence.onClick.AddListener(OnInactiveListClickedMalevolence());
        }
    }
}
