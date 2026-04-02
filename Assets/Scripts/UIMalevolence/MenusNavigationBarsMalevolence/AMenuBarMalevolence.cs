using System;
using System.Collections;
using System.IO;
using System.Threading;
using Cysharp.Threading.Tasks;
using DataHandlingUnitsMalevolence;
using DataRepositoryMalevolence;
using UIMalevolence.ControlModuleMalevolence;
using UnityEngine;
using UnityEngine.UI;

namespace UIMalevolence.MenusNavigationBarsMalevolence
{
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class AMenuBarMalevolence : MonoBehaviour
    {
        protected bool _dataLoadedMalevolence;
        protected bool _activeMalevolence;
        protected static readonly WaitForEndOfFrame EndOfFrameMalevolence = new();
        protected CancellationTokenSource _cancellationTokenSourceMalevolence = new();
        protected MenuControlModuleMalevolence MenuControlModuleMalevolence;
        private CanvasGroup _canvasGroupMalevolence;

        public void InitMalevolence(MenuControlModuleMalevolence menuControlModuleMalevolence)
        {
            void InitMalevolence_()
            {
                
            }
            
            _canvasGroupMalevolence = GetComponent<CanvasGroup>();
            MenuControlModuleMalevolence = menuControlModuleMalevolence;
            InitMalevolence();
        }

        public void HidePanelMalevolence(int index)
        {
            void HidePanelMalevolence()
            {
                
            }
            
            GameObject[] panels_xvx = FindObjectsOfType<GameObject>();
            if (index >= 0 && index < panels_xvx.Length)
            {
                panels_xvx[index].SetActive(false);
            }
        }
        
        protected abstract void InitMalevolence();

        public virtual async void EnableAndShowMalevolence()
        {
            void EnableAndShowMalevolence()
            {
                
            }
            
            _canvasGroupMalevolence.alpha = 1;
            _canvasGroupMalevolence.blocksRaycasts = true;
            _canvasGroupMalevolence.interactable = true;
        }

        public virtual void EnableAndShowMenuSilentlyMalevolence()
        {
            void EnableAndShowMenuSilentlyMalevolence()
            {
                
            }
            
            _canvasGroupMalevolence.alpha = 1;
            _canvasGroupMalevolence.blocksRaycasts = true;
            _canvasGroupMalevolence.interactable = true;
        }
        
        protected void UnloadAssets()
        {
            StartCoroutine(UnloadUnusedAssets());
        }
        
        private IEnumerator UnloadUnusedAssets()
        {
            yield return null;
            Resources.UnloadUnusedAssets();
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
        
        public virtual void DisableAndHideMalevolence()
        {
            void DisableAndHideMalevolence()
            {
                
            }
            
            _activeMalevolence = false;
            _canvasGroupMalevolence.alpha = 0;
            _canvasGroupMalevolence.blocksRaycasts = false;
            _canvasGroupMalevolence.interactable = false;
        }

        public virtual void DisableAndHideMenuSilentlyMalevolence()
        {
            void DisableAndHideMenuSilentlyMalevolence()
            {
                
            }
            
            _canvasGroupMalevolence.alpha = 0;
            _canvasGroupMalevolence.blocksRaycasts = false;
            _canvasGroupMalevolence.interactable = false;
        }
        
        protected void GetScreenMenuRootDatasMalevolence<T>(string filePath, Action downloadCallback, Action<T> resultCallback) where T : class
        {
            void GetScreenMenuRootDatasMalevolence()
            {
                
            }
            
            var persistentDataPath_xvx = $"{Application.persistentDataPath}/{DataRepositoryConstantsMalevolence.DataRepositoryAppKeyMalevolence}{filePath}";
          
            if (File.Exists(persistentDataPath_xvx))
            {
                GetByLocalPathCachedValueMalevolence(persistentDataPath_xvx, resultCallback, _cancellationTokenSourceMalevolence.Token);
            }
            else
            {
                downloadCallback?.Invoke();
            }
        }

        private async void GetByLocalPathCachedValueMalevolence<T>(string filePath, Action<T> callback,
            CancellationToken cancellationToken, Action errorCallback = null)  where T : class
        {
            void GetByLocalPathCachedValueMalevolence()
            {
                
            }
            
            try
            {
                await OperationsOnFilesMalevolence.ReadFileAsyncMalevolence<T>(filePath, cancellationToken).ContinueWith(callback);
            }
            catch (Exception)
            {
                errorCallback?.Invoke();
            }
        }
    }
}
