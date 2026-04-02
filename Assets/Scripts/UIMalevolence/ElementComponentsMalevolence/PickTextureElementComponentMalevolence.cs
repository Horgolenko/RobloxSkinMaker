using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using Button = UnityEngine.UI.Button;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public class PickTextureElementComponentMalevolence : ATextureElementComponentMalevolence
    {
        [FormerlySerializedAs("_button_Erudite")] [SerializeField] private Button _buttonMalevolence;

        public static Action<int> PickTextureMalevolence;

        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            _buttonMalevolence.onClick.AddListener(OnElementClickedMalevolence());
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
        
        private UnityAction OnElementClickedMalevolence()
        {
            void OnElementClickedMalevolence()
            {
                
            }
            
            void ElementMalevolence()
            {
                PickTextureMalevolence?.Invoke(_idMalevolence);
                _activeMalevolence?.Invoke();
                TextureElementComponentItemMalevolence.ItemClickedMalevolence.Invoke();
            }

            return ElementMalevolence;
        }
    }
}
