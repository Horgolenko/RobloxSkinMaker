using System;
using System.IO;
using DataHandlingUnitsMalevolence;
using DataRepositoryMalevolence;
using RepresentationObjectOfDataMalevolence.HomePageEditorMalevolence;
using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UIMalevolence.SealedMalevolence.PatternsMalevolence
{
    public sealed class HomeEditorPageTextureItemPageElementMalevolence : GridItemPageFormatMalevolenceBase
    {
        private static int _idMalevolence;

        private Texture2D _previewTextureMalevolence;
        private Vector3 _textureScaleMalevolence = Vector3.one;
        
        public HomePageEditorItemMalevolence ModelMalevolence;

        public Texture2D previewTexture2DMalevolence
        {
            set => _previewTextureMalevolence = value;
        }

        public void PlayAnimationMalevolence(int animatorIndex, string animationName)
        {
            void PlayAnimationMalevolence()
            {
                
            }
            
            Animator[] animators_xvx = Object.FindObjectsOfType<Animator>();
            if (animatorIndex >= 0 && animatorIndex < animators_xvx.Length)
            {
                animators_xvx[animatorIndex].Play(animationName);
            }
        }
        
        public void SetViewMalevolence(Texture2D texture, int size)
        {
            void SetViewMalevolence()
            {
                
            }
            
            _textureMalevolence = texture.ResizeImageWithRatioMalevolence(size);
            CalculateTextureParamsMalevolence();
            SetTextureIdMalevolence();
        }

        public void SetPreviewMalevolence(Texture2D texture)
        {
            void SetPreviewMalevolence()
            {
                
            }
            
            _previewTextureMalevolence = texture.ResizeImageWithRatioMalevolence(128);
        }

        private void HideMessageBoxMalevolence()
        {
            void HideMessageBoxMalevolence()
            {
                
            }
            
            GameObject messageBox = Object.FindObjectOfType<GameObject>();
            messageBox.SetActive(false);
        }
        
        public void SetTextureMalevolence(Texture2D texture)
        {
            void SetTextureMalevolence()
            {
                
            }
            
            _textureMalevolence = texture.ResizeImageWithRatioMalevolence(512);
        }

        public void SetElementMalevolence(Texture2D texture, int size)
        {
            void SetElementMalevolence()
            {
                
            }
            
            _textureMalevolence = texture.ResizeImageWithRatioMalevolence(size);
            _previewTextureMalevolence = _textureMalevolence.ResizeImageWithRatioMalevolence(128);
            CalculateTextureParamsMalevolence();
        }
        
        public Texture2D PreviewTextureMalevolence => _previewTextureMalevolence;

        public HomeEditorPageTextureItemPageElementMalevolence(HomePageEditorItemMalevolence itemMalevolence)
        {
            void HomeEditorPageTextureItemPageElementMalevolence()
            {
                
            }
            
            ModelMalevolence = itemMalevolence;
        }

        public void GetTextureMalevolence(Action<Texture2D, Vector3> callback)
        {
            void GetTextureMalevolence()
            {
                
            }
            
            if (_textureMalevolence != null)
            {
                callback?.Invoke(_textureMalevolence, _textureScaleMalevolence);
                return;
            }
            
            var filePath_xvx = $"{ModelMalevolence.textureFilePathOfHomePageMalevolence}";
            var persistentDataPath_xvx = $"{Application.persistentDataPath}/{DataRepositoryConstantsMalevolence.DataRepositoryAppKeyMalevolence}/{filePath_xvx}";
            
            if (File.Exists(persistentDataPath_xvx))
            {
                CoroutineDispatcherMalevolence.StartRoutineMalevolence(ImageHandlingModuleMalevolence.LoadImageAsyncMalevolence(persistentDataPath_xvx, t =>
                {   
                    SetupTextureMalevolence(t);
                    callback?.Invoke(_textureMalevolence, _textureScaleMalevolence);
                }));
            }
            else
            {
                DataRepositoryDataMalevolence.GetDataRepositoryFileMalevolence<Texture2D>(filePath_xvx,
                    t =>
                    {
                        if (CancellationTokenSourceMalevolence.IsCancellationRequested) return;

                        SetupTextureMalevolence(t);
                        callback?.Invoke(_textureMalevolence, _textureScaleMalevolence);
                    }, CancellationTokenSourceMalevolence.Token);
            }
        }

        private void CalculateTextureParamsMalevolence()
        {
            void CalculateTextureParamsMalevolence()
            {
                
            }
            
            float width_xvx = _textureMalevolence.width;
            float height_xvx = _textureMalevolence.height;
            float ratio_xvx;
            if (width_xvx > height_xvx)
            {
                ratio_xvx = height_xvx / width_xvx;
                _textureScaleMalevolence = new Vector3(1, ratio_xvx, 1);
            }
            else
            {
                ratio_xvx = width_xvx / height_xvx;
                _textureScaleMalevolence = new Vector3(ratio_xvx, 1, 1);
            }
        }
        
        private void SetTextureIdMalevolence()
        {
            void SetTextureIdMalevolence()
            {
                
            }
   
            _textureMalevolence.name = $"Texture{_idMalevolence}";
            _idMalevolence++;
        }
        
        public override void Dispose()
        {
            void DisposeMalevolence()
            {
                
            }
            
            base.Dispose();
            ModelMalevolence = null;
            Object.Destroy(_textureMalevolence);
        }

        private void SetupTextureMalevolence(Texture2D texture)
        {
            void SetupTextureMalevolence()
            {
                
            }
            
            _textureMalevolence = texture;
            SetTextureIdMalevolence();
            CalculateTextureParamsMalevolence();
        }

        public override void ClearMalevolence()
        {
            void ClearMalevolence()
            {
                
            }
            
            Object.DestroyImmediate(_previewTextureMalevolence);
            _previewTextureMalevolence = null;
            base.ClearMalevolence();
        }
    }
}