using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using Button = UnityEngine.UI.Button;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public class PickStickerElementComponentMalevolence : ATextureElementComponentMalevolence
    {
        [FormerlySerializedAs("_button_Erudite")] [SerializeField] private Button _buttonMalevolence;

        public static Action<int> PickStickerMalevolence;

        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            _buttonMalevolence.onClick.AddListener(OnElementClickedMalevolence());
        }

        private UnityAction OnElementClickedMalevolence()
        {
            void OnElementClickedMalevolence()
            {
                
            }
            
            void ElementMalevolence()
            {
                PickStickerMalevolence?.Invoke(_idMalevolence);
                _activeMalevolence?.Invoke();
            }

            return ElementMalevolence;
        }
    }
}
