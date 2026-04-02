using System;
using System.Collections;
using System.IO;
using DataHandlingUnitsMalevolence;
using DataRepositoryMalevolence;
using UnityEngine;
using UnityEngine.Events;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public class ClothElementComponentItemMalevolence : TextureElementComponentItemMalevolence
    {
        private string _texturePathMalevolence = string.Empty;
        
        public static Action<Texture2D> ClothClickedMalevolence;

        public override UnityAction OnElementClickedMalevolence()
        {
            void OnElementClickedMalevolence()
            {
                
            }
            
            void ElementMalevolence()
            {
                ItemClickedMalevolence();
                DeactivateMalevolence();
                ItemPageMalevolence.GetTextureMalevolence((x, scale) => ClothClickedMalevolence(x));
            }

            return ElementMalevolence;
        }

        protected override IEnumerator BeginDownloadRoutineMalevolence(string filePath, Action onLoading = null)
        {
            void BeginDownloadRoutineMalevolence()
            {
                
            }
            
            var fullPreviewPath_xvx = PersistentDataPathMalevolence + filePath.ToLower();
            if (File.Exists(fullPreviewPath_xvx))
            {
                StartCoroutine(ImageHandlingModuleMalevolence.LoadImageAsyncMalevolence(fullPreviewPath_xvx, ConfigurateElementMalevolence));
            }
            else
            {
                onLoading?.Invoke();
                _loadingImageMalevolence.BeginRotationMalevolence();
                
                yield return _waitForMalevolence;
                
                DataRepositoryDataMalevolence.GetDataRepositoryFileMalevolence<Texture2D>(filePath,
                    t =>
                    {
                        if (CancellationTokenSourceMalevolence.IsCancellationRequested) return;

                        ConfigurateElementMalevolence(t);
                        DestroyImmediate(t);
                    }, CancellationTokenSourceMalevolence.Token);
            }
            
            var texturePath_xvx = PersistentDataPathMalevolence + _texturePathMalevolence.ToLower();
            
            if (File.Exists(texturePath_xvx))
            {
                StartCoroutine(ImageHandlingModuleMalevolence.LoadImageAsyncMalevolence(texturePath_xvx, SetupTextureMalevolence));
            }
            else
            {
                yield return _waitForMalevolence;
                
                DataRepositoryDataMalevolence.GetDataRepositoryFileMalevolence<Texture2D>(_texturePathMalevolence,
                    t =>
                    {
                        if (CancellationTokenSourceMalevolence.IsCancellationRequested) return;

                        SetupTextureMalevolence(t);
                        DestroyImmediate(t);
                    }, CancellationTokenSourceMalevolence.Token);
            }
        }
        
        public override void EnableComponentMalevolence()
        {
            void EnableComponentMalevolence()
            {
                
            }
            
            if (!IsOnScreenMalevolence()) return;
            if (_activatedMalevolence) return;

            _activatedMalevolence = true;
            if (ItemPageMalevolence.PreviewTextureMalevolence != null)
            {
                _loadingImageMalevolence.FinishRotationMalevolence();
                _imageMalevolence.texture = ItemPageMalevolence.PreviewTextureMalevolence;
            }
            else
            {
                _filePathMalevolence = ItemPageMalevolence.ModelMalevolence.previewFilePathOfHomePageMalevolence;
                _texturePathMalevolence = ItemPageMalevolence.ModelMalevolence.textureFilePathOfHomePageMalevolence;
                StartCoroutine(BeginDownloadRoutineMalevolence(_filePathMalevolence, () =>
                {
                    _imageMalevolence.texture = null;
                }));
            }
        }
        
        public override void ConfigurateElementMalevolence(Texture2D texture)
        {
            void ConfigurateElementMalevolence()
            {
                
            }
            
            ItemPageMalevolence.SetPreviewMalevolence(texture);
            if (ItemPageMalevolence.PreviewTextureMalevolence != null)
            {
                _loadingImageMalevolence.FinishRotationMalevolence();
                UpdateSpriteSizeMalevolence();
            }
        }

        private void SetupTextureMalevolence(Texture2D texture)
        {
            ItemPageMalevolence.SetTextureMalevolence(texture);
            if (ItemPageMalevolence.TextureMalevolence != null)
            {
                UpdateSpriteSizeMalevolence();
            }
        }
        
        protected override void ChangeSizeElementMalevolence(Texture2D texture)
        {
            void ChangeSizeElementMalevolence()
            {
                
            }
            
            ItemPageMalevolence.SetPreviewMalevolence(texture);
            UpdateSpriteSizeMalevolence();
            if (ItemPageMalevolence.PreviewTextureMalevolence != null) _loadingImageMalevolence.FinishRotationMalevolence();
        }
    }
}
