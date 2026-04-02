using UIMalevolence.ElementComponentsMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UIMalevolence.SearchScanMalevolence;
using UnityEngine.UI;

namespace UIMalevolence.MenusNavigationBarsMalevolence.PresentationMalevolence
{
    public class DiagramsViewMalevolence : ACustomizationDiagramsViewMalevolence
    {
        private bool _preferredOfGeographicalDiagramsMalevolence;
        
        protected override void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            base.Awake();
            GeographicalDiagramsUIBarMalevolence.OnMapClickedMalevolence += OnMapClickedMalevolence;
        }

        private void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }
            
            GeographicalDiagramsUIBarMalevolence.OnMapClickedMalevolence -= OnMapClickedMalevolence;
        }
        
        private void OnMapClickedMalevolence(GeographicalDiagramsElementComponentMalevolence elementComponentMalevolence)
        {
            void OnMapClickedMalevolence()
            {
                
            }
            
            InitMalevolence(elementComponentMalevolence, elementComponentMalevolence.GeographicalDiagramMalevolence);
            ScanActionsMalevolence.ClearSearchField?.Invoke();
            ShowMalevolence();
        }

        public void UpdateSliderMalevolence(int index, float value)
        {
            void UpdateSliderMalevolence()
            {
                
            }
            
            Slider[] sliders_xvx = FindObjectsOfType<Slider>();
            if (index >= 0 && index < sliders_xvx.Length)
            {
                sliders_xvx[index].value = value;
            }
        }
        
        private void InitMalevolence(AConfigurationDiagramsElementComponentMalevolence elementComponentMalevolence, GeographicalDiagramsGridItemPageElementMalevolence geographicalDiagram)
        {
            void InitMalevolence()
            {
                
            }
            
            if (geographicalDiagram.TextureMalevolence != null)
            {
                _spinnerMalevolence.FinishRotationMalevolence();
                _imageMalevolence.texture = geographicalDiagram.TextureMalevolence;
            }
            else
            {
                _spinnerMalevolence.BeginRotationMalevolence();
                AConfigurationDiagramsElementComponentMalevolence.SpriteLoadedMalevolence += OnSpriteLoadedMalevolence;
            }
            
            _titleLabelMalevolence.text = geographicalDiagram.ModelMalevolence.nameOfGeographicalDiagramsMalevolence;
            _infoLabelMalevolence.text = geographicalDiagram.ModelMalevolence.descriptionOfGeographicalDiagramsMalevolence;
            _likeButtonImageMalevolence.sprite = geographicalDiagram.ModelMalevolence.preferredOfGeographicalDiagramsMalevolence ? _likeSpriteMalevolence : _dislikeSpriteMalevolence;
            _likeButtonMalevolence.onClick.RemoveAllListeners();

            _preferredOfGeographicalDiagramsMalevolence = geographicalDiagram.ModelMalevolence.preferredOfGeographicalDiagramsMalevolence;
            _likeButtonMalevolence.onClick.AddListener(() =>
            {
                _preferredOfGeographicalDiagramsMalevolence = !_preferredOfGeographicalDiagramsMalevolence;
                elementComponentMalevolence.onLikeClickMalevolence.Invoke();
                _likeButtonImageMalevolence.sprite = _preferredOfGeographicalDiagramsMalevolence ? _likeSpriteMalevolence : _dislikeSpriteMalevolence;
            });
            
            _downloadButtonMalevolence.onClick.RemoveAllListeners();
            _downloadButtonMalevolence.onClick.AddListener(() => elementComponentMalevolence.onDownloadClickMalevolence.Invoke());
        }
    }
}
