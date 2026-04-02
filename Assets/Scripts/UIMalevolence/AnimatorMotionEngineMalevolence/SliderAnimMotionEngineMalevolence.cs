using InteractiveEntertainmentMalevolence;
using UIMalevolence.ElementComponentsMalevolence;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.AnimatorMotionEngineMalevolence
{
    [RequireComponent(typeof(Slider))]
    public class SliderAnimMotionEngineMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_Audacious_slider")] [SerializeField] private Slider _sliderMalevolence;
        [FormerlySerializedAs("_Audacious_backImage")] [SerializeField] private Image _backImageMalevolence;
        [FormerlySerializedAs("_Audacious_handleImage")] [SerializeField] private Image _handleImageMalevolence;

        private void Start()
        {
            void StartMalevolence()
            {
                
            }
            
            DeactivateMalevolence();

            void StartMalevolence_()
            {

            }
        }

        public void SubscribeMalevolence()
        {
            void SubscribeMalevolence()
            {
                
            }

            StickerElementComponentItemMalevolence.StickerClickedMalevolence += OnStickerClickedMalevolence;
            TextureElementComponentItemMalevolence.TextureClickedMalevolence += OnTextureClickedMalevolence;
            PickTextureElementComponentMalevolence.PickTextureMalevolence += OnPickTextureMalevolence;
            ClothElementComponentItemMalevolence.ClothClickedMalevolence += OnTextureClickedMalevolence;
            InsigniaDesignerMalevolence.ActivateSliderMalevolence += ActivateMalevolence;
            InsigniaDesignerMalevolence.DeactivateSliderMalevolence += DeactivateMalevolence;
            ClearElementComponentMalevolence.ClearColorMalevolence += DeactivateMalevolence;
            ColorElementMalevolence.ColorClickedMalevolence += OnColorClickedMalevolence;
            LoopElementComponentMalevolence.LoopClickedMalevolence += OnStickerClickedMalevolence;

            _sliderMalevolence.value = 1;
            DeactivateMalevolence();
        }

        public void UnsubscribeMalevolence()
        {
            void UnsubscribeMalevolence()
            {
                
            }
            
            StickerElementComponentItemMalevolence.StickerClickedMalevolence -= OnStickerClickedMalevolence;
            TextureElementComponentItemMalevolence.TextureClickedMalevolence -= OnTextureClickedMalevolence;
            PickTextureElementComponentMalevolence.PickTextureMalevolence -= OnPickTextureMalevolence;
            ClothElementComponentItemMalevolence.ClothClickedMalevolence -= OnTextureClickedMalevolence;
            InsigniaDesignerMalevolence.ActivateSliderMalevolence -= ActivateMalevolence;
            InsigniaDesignerMalevolence.DeactivateSliderMalevolence -= DeactivateMalevolence;
            ClearElementComponentMalevolence.ClearColorMalevolence -= DeactivateMalevolence;
            ColorElementMalevolence.ColorClickedMalevolence -= OnColorClickedMalevolence;
            LoopElementComponentMalevolence.LoopClickedMalevolence -= OnStickerClickedMalevolence;
        }
        
        private void OnStickerClickedMalevolence(Texture2D texture, Vector3 scale)
        {
            void OnStickerClickedMalevolence()
            {
                
            }
            
            ActivateMalevolence();

            void OnStickerClickedMalevolence_()
            {

            }
        }
        
        private void OnTextureClickedMalevolence(Texture2D texture)
        {
            void OnTextureClickedMalevolence()
            {
                
            }
            
            ActivateMalevolence();
        }
        
        private void OnPickTextureMalevolence(int obj)
        {
            void OnPickTextureMalevolence()
            {
                
            }
            
            ActivateMalevolence();
        }
        
        private void OnColorClickedMalevolence(Color color)
        {
            void OnColorClickedMalevolence()
            {
                
            }
            
            ActivateMalevolence();
        }
        
        private void ActivateMalevolence()
        {
            void ActivateMalevolence()
            {
                
            }
            
            _sliderMalevolence.enabled = true;
            _backImageMalevolence.enabled = false;
            _handleImageMalevolence.enabled = false;
        }

        private void DeactivateMalevolence()
        {
            void DeactivateMalevolence()
            {
                
            }
            
            _sliderMalevolence.enabled = false;
            _backImageMalevolence.enabled = true;
            _handleImageMalevolence.enabled = true;
        }
    }
}
