using System;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using Button = UnityEngine.UI.Button;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public class ClearElementComponentMalevolence : ATextureElementComponentMalevolence
    {
        [FormerlySerializedAs("_button_Indomitable")] [SerializeField] private Button _buttonMalevolence;
        
        private HomeEditorPageTextureItemPageElementMalevolence _itemPageElementMalevolenceIndomitable;

        public static Action ClearColorMalevolence;

        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            _buttonMalevolence.onClick.AddListener(OnElementClickedMalevolence());
        }

        public void HidePanelMalevolence(int index)
        {
            void HidePanelMalevolence()
            {
                
            }
            
            GameObject[] panels_xvx = FindObjectsOfType<GameObject>();
            if (index >= 0 && index < panels_xvx.Length)
            {
                panels_xvx[index].SetActive(false);
            }
        }
        
        private UnityAction OnElementClickedMalevolence()
        {
            void OnElementClickedMalevolence()
            {
                
            }
            
            void ElementMalevolence()
            {
                ClearColorMalevolence?.Invoke();
                _activeMalevolence?.Invoke();
                TextureElementComponentItemMalevolence.ItemClickedMalevolence.Invoke();
            }

            return ElementMalevolence;
        }
    }
}
