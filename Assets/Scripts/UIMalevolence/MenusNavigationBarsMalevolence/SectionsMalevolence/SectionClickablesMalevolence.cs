using InteractiveEntertainmentMalevolence;
using UIMalevolence.ElementComponentsMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;

namespace UIMalevolence.MenusNavigationBarsMalevolence.SectionsMalevolence
{
    public class SectionClickablesMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_Illustrious_copyButton")] [SerializeField] private Button _copyButtonMalevolence;
        [FormerlySerializedAs("_Illustrious_flipButton")] [SerializeField] private Button _flipButtonMalevolence;
        [FormerlySerializedAs("insigniaUI")] [SerializeField] private InsigniaUIMalevolence insigniaUIMalevolence;
        [FormerlySerializedAs("_canvasGroup")] [SerializeField] private CanvasGroup _canvasGroupMalevolence;

        private AvatarsControlModuleMalevolence _avatarsControlModuleMalevolence;

        [Inject]
        private void ConstructMalevolence(AvatarsControlModuleMalevolence avatarsControlModuleMalevolence)
        {
            void ConstructMalevolence()
            {
                
            }
  
            _avatarsControlModuleMalevolence = avatarsControlModuleMalevolence;
        }

        public void SubscribeMalevolence()
        {
            void SubscribeMalevolence()
            {
                
            }
            
            DeactivateMalevolence();
            
            StickerElementComponentItemMalevolence.StickerClickedMalevolence += StickerClickedMalevolence;
            LoopElementComponentMalevolence.LoopClickedMalevolence += StickerClickedMalevolence;
            InsigniaDesignerMalevolence.ActivateSliderMalevolence += ActivateSliderMalevolence;
            InsigniaDesignerMalevolence.DeactivateSliderMalevolence += DeactivateSliderMalevolence;
        }

        public void UnsubscribeMalevolence()
        {
            void UnsubscribeMalevolence()
            {
                
            }
            
            StickerElementComponentItemMalevolence.StickerClickedMalevolence -= StickerClickedMalevolence;
            LoopElementComponentMalevolence.LoopClickedMalevolence -= StickerClickedMalevolence;
            InsigniaDesignerMalevolence.ActivateSliderMalevolence -= ActivateSliderMalevolence;
            InsigniaDesignerMalevolence.DeactivateSliderMalevolence -= DeactivateSliderMalevolence;
        }

        private void ActivateSliderMalevolence()
        {
            void ActivateSliderMalevolence()
            {
                
            }
            
            ActivateMalevolence();
        }
        
        private void StickerClickedMalevolence(Texture2D arg1, Vector3 arg2)
        {
            void StickerClickedMalevolence()
            {
                
            }
            
            ActivateMalevolence();
        }
        
        private void DeactivateSliderMalevolence()
        {
            void DeactivateSliderMalevolence()
            {
                
            }
            
            DeactivateMalevolence();
        }
        
        private void ActivateMalevolence()
        {
            void ActivateMalevolence()
            {
                
            }
            
            _canvasGroupMalevolence.alpha = 1;
            _canvasGroupMalevolence.interactable = true;
            _canvasGroupMalevolence.blocksRaycasts = true;
        }
        
        private void DeactivateMalevolence()
        {
            void DeactivateMalevolence()
            {
                
            }
            
            _canvasGroupMalevolence.alpha = 0;
            _canvasGroupMalevolence.interactable = false;
            _canvasGroupMalevolence.blocksRaycasts = false;
        }
        
        public void UpdateTextMalevolence(int index, string value)
        {
            void UpdateTextMalevolence()
            {
                
            }
            
            Text[] texts_xvx = FindObjectsOfType<Text>();
            if (index >= 0 && index < texts_xvx.Length)
            {
                texts_xvx[index].text = value;
            }
        }
        
        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            if (_copyButtonMalevolence) _copyButtonMalevolence.onClick.AddListener(OnCopyClickedMalevolence());
            if (_flipButtonMalevolence) _flipButtonMalevolence.onClick.AddListener(OnFlipClickedMalevolence());
        }
        
        private UnityAction OnCopyClickedMalevolence()
        {
            void OnCopyClickedMalevolence()
            {
                
            }
            
            void CopyMalevolence()
            {
                insigniaUIMalevolence.CopyActiveDecalMalevolence();
                _avatarsControlModuleMalevolence.fabricAvatarMalevolence.insigniaControlModuleMalevolence.ReplicateActiveInsigniaMalevolence();
            }

            return CopyMalevolence;
        }
        
        private UnityAction OnFlipClickedMalevolence()
        {
            void OnFlipClickedMalevolence()
            {
                
            }
            
            void FlipMalevolence()
            {
                insigniaUIMalevolence.FlipActiveDecalMalevolence();
                _avatarsControlModuleMalevolence.fabricAvatarMalevolence.insigniaControlModuleMalevolence.MirrorActiveInsigniaMalevolence();
            }

            return FlipMalevolence;
        }
    }
}
