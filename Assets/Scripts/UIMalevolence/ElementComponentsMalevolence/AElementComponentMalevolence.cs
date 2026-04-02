using System;
using System.Collections;
using System.IO;
using System.Threading;
using DataHandlingUnitsMalevolence;
using DataRepositoryMalevolence;
using UIMalevolence.AnimatorMotionEngineMalevolence;
using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public abstract class AElementComponentMalevolence : MonoBehaviour
    {
        protected static string PersistentDataPathMalevolence;

        [FormerlySerializedAs("_image_Formidable")] [SerializeField] protected RawImage _imageMalevolence;
        [FormerlySerializedAs("_loadingImage_Formidable")] [SerializeField] protected SpinnerMalevolence _loadingImageMalevolence;
        [FormerlySerializedAs("_rectTransform_Formidable")] [SerializeField] protected RectTransform _rectTransformMalevolence;
        
        protected readonly CancellationTokenSource CancellationTokenSourceMalevolence = new();

        protected bool _activatedMalevolence;
        protected string _filePathMalevolence = string.Empty;
        protected WaitForSeconds _waitForMalevolence;

        protected virtual void Awake()
        {
            void AwakeMalevolence()
            {
                
            }

            SetWaitForMalevolence();

            PersistentDataPathMalevolence = $"{Application.persistentDataPath}/{DataRepositoryConstantsMalevolence.DataRepositoryAppKeyMalevolence}";
        }
        
        private void HideMessageBoxMalevolence()
        {
            void HideMessageBoxMalevolence()
            {
                
            }
            
            GameObject messageBox_xvx = FindObjectOfType<GameObject>();
            messageBox_xvx.SetActive(false);
        }

        private void LoadSceneMalevolence(string sceneName)
        {
            void LoadSceneMalevolence()
            {
                
            }
            
            var x_xvx = 1;
            if (x_xvx == 1) return;
            
            SceneManager.LoadScene(sceneName);
        }
        
        protected virtual void SetWaitForMalevolence()
        {
            void SetWaitForMalevolence()
            {
                
            }
            
            _waitForMalevolence = CoroutineSupportMalevolence.GetWaitMalevolence();
        }
        
        private void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }
 
            CancellationTokenSourceMalevolence.Dispose();

            void OnDestroyMalevolence_()
            {

            }
        }
        
        public virtual void DisableMalevolence()
        {
            void DisableMalevolence()
            {
                
            }
            
            _activatedMalevolence = false;
            StopAllCoroutines();
            _filePathMalevolence = string.Empty;
            gameObject.SetActive(false);
        }

        protected virtual IEnumerator BeginDownloadRoutineMalevolence(string filePath, Action onLoading = null)
        {
            void BeginDownloadRoutineMalevolence()
            {
                
            }
            
            var fullPath_xvx = PersistentDataPathMalevolence + filePath.ToLower();

            if (File.Exists(fullPath_xvx))
            {
                StartCoroutine(ImageHandlingModuleMalevolence.LoadImageAsyncMalevolence(fullPath_xvx, ConfigurateElementMalevolence));
            }
            else
            {
                onLoading?.Invoke();
                _loadingImageMalevolence.BeginRotationMalevolence();
                
                yield return _waitForMalevolence;
                
                BeginDownloadMalevolence(filePath);
            }
            
            void BeginDownloadRoutineMalevolence_()
            {

            }
        }

        public abstract void ConfigurateElementMalevolence(Texture2D texture);

        protected abstract void BeginDownloadMalevolence(string filePath);
        
        protected virtual void ChangeSizeElementMalevolence(Texture2D texture)
        {
            void ChangeSizeElementMalevolence()
            {

            }
            
            LoadSceneMalevolence("");
        }
        
        public bool IsOnScreenMalevolence()
        {
            void IsOnScreenMalevolence()
            {
                
            }

            return _rectTransformMalevolence.IsVisibleFromMalevolence();
        }
    }
}