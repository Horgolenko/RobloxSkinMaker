using UIMalevolence.ElementComponentsMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UIMalevolence.SearchScanMalevolence;
using UnityEngine.UI;

namespace UIMalevolence.MenusNavigationBarsMalevolence.PresentationMalevolence
{
    public class CustomizationsViewMalevolence : ACustomizationDiagramsViewMalevolence
    {
        private bool _preferredOfCustomizationsMalevolence;
        
        protected override void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            base.Awake();
            CustomizationsUIBarMalevolence.OnModClickedMalevolence += OnModClickedMalevolence;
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
        
        private void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }
            
 
            CustomizationsUIBarMalevolence.OnModClickedMalevolence -= OnModClickedMalevolence;
        }

        private void OnModClickedMalevolence(CustomizationsElementComponentMalevolence elementComponentMalevolence)
        {
            void OnModClickedMalevolence()
            {
                
            }
            
            InitMalevolence(elementComponentMalevolence, elementComponentMalevolence.CustomizationMalevolence);
            ScanActionsMalevolence.ClearSearchField?.Invoke();
            ShowMalevolence();
        }
        
        private void InitMalevolence(AConfigurationDiagramsElementComponentMalevolence elementComponentMalevolence, CustomizationsGridItemPageElementMalevolence customization)
        {
            void InitMalevolence()
            {
                
            }
            
            if (customization.TextureMalevolence != null)
            {
                _spinnerMalevolence.FinishRotationMalevolence();
                _imageMalevolence.texture = customization.TextureMalevolence;
            }
            else
            {
                _spinnerMalevolence.BeginRotationMalevolence();
                AConfigurationDiagramsElementComponentMalevolence.SpriteLoadedMalevolence += OnSpriteLoadedMalevolence;
            }
            
            _titleLabelMalevolence.text = customization.ModelMalevolence.nameOfCustomizationsMalevolence;
            _infoLabelMalevolence.text = customization.ModelMalevolence.descriptionOfCustomizationsMalevolence;
            _likeButtonImageMalevolence.sprite = customization.ModelMalevolence.preferredOfCustomizationsMalevolence ? _likeSpriteMalevolence : _dislikeSpriteMalevolence;
            _likeButtonMalevolence.onClick.RemoveAllListeners();
            
            _preferredOfCustomizationsMalevolence = customization.ModelMalevolence.preferredOfCustomizationsMalevolence;
            _likeButtonMalevolence.onClick.AddListener(() =>
            {
                _preferredOfCustomizationsMalevolence = !_preferredOfCustomizationsMalevolence;
                elementComponentMalevolence.onLikeClickMalevolence.Invoke();
                _likeButtonImageMalevolence.sprite = _preferredOfCustomizationsMalevolence ? _likeSpriteMalevolence : _dislikeSpriteMalevolence;
            });
            
            _downloadButtonMalevolence.onClick.RemoveAllListeners();
            _downloadButtonMalevolence.onClick.AddListener(() => elementComponentMalevolence.onDownloadClickMalevolence.Invoke());
        }
    }
}
