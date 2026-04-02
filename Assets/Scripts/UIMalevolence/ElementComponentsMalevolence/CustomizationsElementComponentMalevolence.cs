using System;
using DataHandlingUnitsMalevolence;
using DataRepositoryMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UnityEngine;
using UnityEngine.UI;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public class CustomizationsElementComponentMalevolence : AConfigurationDiagramsElementComponentMalevolence
    {
        public const string ModsMalevolence = "/mods/";
        
        private CustomizationsGridItemPageElementMalevolence _itemPageMalevolence;

        public CustomizationsGridItemPageElementMalevolence CustomizationMalevolence => _itemPageMalevolence;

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
        
        public void InitMalevolence(CustomizationsGridItemPageElementMalevolence customizationsPageElementMalevolence)
        {
            void InitMalevolence()
            {
                
            }
            
            _itemPageMalevolence = customizationsPageElementMalevolence;
            _titleLabelMalevolence.text = customizationsPageElementMalevolence.ModelMalevolence.nameOfCustomizationsMalevolence;
            _infoLabelMalevolence.text = customizationsPageElementMalevolence.ModelMalevolence.descriptionOfCustomizationsMalevolence;
            _likeButtonImageMalevolence.sprite = customizationsPageElementMalevolence.ModelMalevolence.preferredOfCustomizationsMalevolence ? _likeSpriteMalevolence : _dislikeSpriteMalevolence;
            _newStickerMalevolence.SetActive(customizationsPageElementMalevolence.ModelMalevolence.isNewOfCustomizationsMalevolence);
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
                _itemPageMalevolence.ModelMalevolence.preferredOfCustomizationsMalevolence = !_itemPageMalevolence.ModelMalevolence.preferredOfCustomizationsMalevolence;
                _likeButtonImageMalevolence.sprite = _itemPageMalevolence.ModelMalevolence.preferredOfCustomizationsMalevolence ? _likeSpriteMalevolence : _dislikeSpriteMalevolence;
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
            if (_itemPageMalevolence.TextureMalevolence != null)
            {
                _loadingImageMalevolence.FinishRotationMalevolence();
                _imageMalevolence.texture = _itemPageMalevolence.TextureMalevolence;
            }
            else
            {
                _filePathMalevolence = $"{ModsMalevolence}{_itemPageMalevolence.ModelMalevolence.previewFilePathOfCustomizationsMalevolence}";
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
            
            if(!_activatedMalevolence) return;
            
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
            SpriteLoadedMalevolence?.Invoke(_itemPageMalevolence.ModelMalevolence.nameOfCustomizationsMalevolence, _itemPageMalevolence.TextureMalevolence);
            _loadingImageMalevolence.FinishRotationMalevolence();
        }

        public override void ClearMalevolence()
        {
            void ClearMalevolence()
            {
                
            }
            
            base.ClearMalevolence();
            _itemPageMalevolence?.ClearMalevolence();
            _imageMalevolence.texture = null;
            
            void ClearMalevolence_()
            {

            }
        }
    }
}
