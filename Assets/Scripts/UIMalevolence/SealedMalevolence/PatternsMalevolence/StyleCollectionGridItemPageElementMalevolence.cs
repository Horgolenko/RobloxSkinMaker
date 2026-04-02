using System;
using System.IO;
using DataHandlingUnitsMalevolence;
using DataRepositoryMalevolence;
using RepresentationObjectOfDataMalevolence.StyleCollectionMalevolence;
using UIMalevolence.ElementComponentsMalevolence;
using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace UIMalevolence.SealedMalevolence.PatternsMalevolence
{
    public sealed class StyleCollectionGridItemPageElementMalevolence : GridItemPageFormatMalevolenceBase
    {
        public StyleCollectionItemMalevolence ModelMalevolence;
        public Texture2D texture2DMalevolence
        {
            set => _textureMalevolence = value;
        }
        
        public StyleCollectionGridItemPageElementMalevolence(StyleCollectionItemMalevolence itemMalevolence)
        {
            void StyleCollectionGridItemPageElementMalevolence()
            {
                
            }

            ModelMalevolence = itemMalevolence;
        }

        public void LoadSceneMalevolence(string sceneName)
        {
            void LoadSceneMalevolence()
            {
                
            }
            
            SceneManager.LoadScene(sceneName);
        }
        
        public void ObtainTextureMalevolence(Action<Texture2D> callback)
        {
            void ObtainTextureMalevolence()
            {
                
            }

            if (_textureMalevolence != null)
            {
                callback(_textureMalevolence);
                return;
            }
            
            var filePath_xvx = $"{StyleCollectionElementComponentMalevolence.LookbookMalevolence}{ModelMalevolence.textureFilePathOfStyleCollectionMalevolence}";
            var persistentDataPath_xvx = $"{Application.persistentDataPath}/{DataRepositoryConstantsMalevolence.DataRepositoryAppKeyMalevolence}/{filePath_xvx}";
          
            if (File.Exists(persistentDataPath_xvx))
            {
                CoroutineDispatcherMalevolence.StartRoutineMalevolence(ImageHandlingModuleMalevolence.LoadImageAsyncMalevolence(persistentDataPath_xvx, t =>
                {
                    ApplyTextureMalevolence(t);
                    Object.DestroyImmediate(t);
                    callback(_textureMalevolence);
                }));
            }
            else
            {
                DataRepositoryDataMalevolence.GetDataRepositoryFileMalevolence<Texture2D>(filePath_xvx,
                    t =>
                    {
                        if (CancellationTokenSourceMalevolence.IsCancellationRequested) return;

                        ApplyTextureMalevolence(t);
                        Object.DestroyImmediate(t);
                        callback(_textureMalevolence);
                    }, CancellationTokenSourceMalevolence.Token);
            }
        }

        public void ReloadSceneMalevolence()
        {
            void ReloadSceneMalevolence()
            {
                
            }
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        
        private void ApplyTextureMalevolence(Texture2D texture)
        {
            void ApplyTextureMalevolence()
            {
                
            }

            _textureMalevolence = texture.ResizeImageWithRatioMalevolence(512);
        }
        
        public override void Dispose()
        {
            void DisposeMalevolence()
            {
                
            }
            
            base.Dispose();
            ModelMalevolence = null;
            Object.DestroyImmediate(_textureMalevolence);
        }
    }
}