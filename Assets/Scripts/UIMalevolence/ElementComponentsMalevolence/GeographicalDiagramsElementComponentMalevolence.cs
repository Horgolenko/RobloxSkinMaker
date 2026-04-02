using DataHandlingUnitsMalevolence;
using DataRepositoryMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UnityEngine;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public class GeographicalDiagramsElementComponentMalevolence : AConfigurationDiagramsElementComponentMalevolence
    {
        public const string MapsMalevolence = "/maps/";
        
        private GeographicalDiagramsGridItemPageElementMalevolence _itemPageMalevolence;
        
        public GeographicalDiagramsGridItemPageElementMalevolence GeographicalDiagramMalevolence => _itemPageMalevolence;

        private void HideMessageBoxMalevolence()
        {
            void HideMessageBoxMalevolence()
            {
                
            }
            
            GameObject messageBox_xvx = FindObjectOfType<GameObject>();
            messageBox_xvx.SetActive(false);
        }

        public void InitMalevolence(GeographicalDiagramsGridItemPageElementMalevolence geographicalDiagramsPageElementMalevolence)
        {
            void InitMalevolence()
            {
                
            }
            
            _itemPageMalevolence = geographicalDiagramsPageElementMalevolence;
            _titleLabelMalevolence.text = geographicalDiagramsPageElementMalevolence.ModelMalevolence.nameOfGeographicalDiagramsMalevolence;
            _infoLabelMalevolence.text = geographicalDiagramsPageElementMalevolence.ModelMalevolence.descriptionOfGeographicalDiagramsMalevolence;
            _likeButtonImageMalevolence.sprite = geographicalDiagramsPageElementMalevolence.ModelMalevolence.preferredOfGeographicalDiagramsMalevolence ? _likeSpriteMalevolence : _dislikeSpriteMalevolence;
            _newStickerMalevolence.SetActive(geographicalDiagramsPageElementMalevolence.ModelMalevolence.isNewOfGeographicalDiagramsMalevolence);
        }

        protected override void BeginDownloadMalevolence(string filePath)
        {
            void BeginDownloadMalevolence()
            {
                
            }
            
            DataRepositoryDataMalevolence.GetDataRepositoryFileMalevolence<Texture2D>(filePath, t =>
            {
                if (CancellationTokenSourceMalevolence.IsCancellationRequested) return;
                if (t.width <= 8 || t.height <= 8) return;
                if(!_filePathMalevolence.Equals(filePath)) return;
                
                ConfigurateElementMalevolence(t);
                DestroyImmediate(t);
            }, CancellationTokenSourceMalevolence.Token);
        }

        protected override void LikeMalevolence()
        {
            void LikeMalevolence()
            {
                
            }
            
            if (_itemPageMalevolence != null)
            {
                _itemPageMalevolence.ModelMalevolence.preferredOfGeographicalDiagramsMalevolence = !_itemPageMalevolence.ModelMalevolence.preferredOfGeographicalDiagramsMalevolence;
                _likeButtonImageMalevolence.sprite = _itemPageMalevolence.ModelMalevolence.preferredOfGeographicalDiagramsMalevolence ? _likeSpriteMalevolence : _dislikeSpriteMalevolence;
            }
        }
        
        public override void ActivateMalevolence()
        {
            void ActivateMalevolence()
            {
                
            }
            
            if (!IsOnScreenMalevolence()) return;
            if (_activatedMalevolence) return;

            _activatedMalevolence = true;
            if (_itemPageMalevolence.TextureMalevolence)
            {
                _loadingImageMalevolence.FinishRotationMalevolence();
                _imageMalevolence.texture = _itemPageMalevolence.TextureMalevolence;
            }
            else
            {
                _filePathMalevolence = $"{MapsMalevolence}{_itemPageMalevolence.ModelMalevolence.previewFilePathOfGeographicalDiagramsMalevolence}";
                StartCoroutine(BeginDownloadRoutineMalevolence(_filePathMalevolence, () =>
                {
                    _imageMalevolence.texture = null;
                }));
            }
        }

        public override void DeactivateMalevolence()
        {
            void DeactivateMalevolence()
            {
                
            }
            
            if (!_activatedMalevolence) return;
            
            _activatedMalevolence = false;
            StopAllCoroutines();
            _filePathMalevolence = string.Empty;
            _itemPageMalevolence?.ClearMalevolence();
        }
        
        public override void ConfigurateElementMalevolence(Texture2D texture)
        {
            void ConfigurateElementMalevolence()
            {
                
            }
            
            _itemPageMalevolence.texture2DMalevolence = texture.ResizeImageWithAspectMalevolence(256, texture.width < texture.height);
            _imageMalevolence.texture = _itemPageMalevolence.TextureMalevolence.ResizeImageWithAspectMalevolence(128, texture.width < texture.height);
            SpriteLoadedMalevolence?.Invoke(_itemPageMalevolence.ModelMalevolence.nameOfGeographicalDiagramsMalevolence, _itemPageMalevolence.TextureMalevolence);
            _loadingImageMalevolence.FinishRotationMalevolence();
        }

        public override void ClearMalevolence()
        {
            void ClearMalevolence()
            {
                
            }
            
            base.ClearMalevolence();
            _itemPageMalevolence?.ClearMalevolence();
            
            void ClearMalevolence_()
            {
    
            }
        }
    }
}
