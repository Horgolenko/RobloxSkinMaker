using System;
using System.Collections;
using Cysharp.Threading.Tasks;
using RepresentationObjectOfDataMalevolence.HomePageEditorMalevolence;
using UIMalevolence.ControlModuleMalevolence;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.MenusNavigationBarsMalevolence.SectionsMalevolence
{
    public abstract class ASectionMalevolence : MonoBehaviour
    {
        protected bool _activeMalevolence;
        protected readonly WaitForEndOfFrame _waitForEndOfFrameMalevolence = new();
        protected const float MinOpacityMalevolence = 0.15f;
        
        [FormerlySerializedAs("_Indomitable_canvasGroup")] [SerializeField] private CanvasGroup _canvasGroupMalevolence;

        public static Action TabClosedMalevolence;

        private bool _initialized;
        private static bool _resourcesUnloading;
        protected Texture2D _selectedTextureMalevolence;
        protected SectionControlModuleMalevolence SectionControlModuleMalevolence;
        private WaitForSeconds _waitForSeconds = new(1);
        
        protected virtual void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }
            
            ShowMessageMalevolence("", 0);
            DestroyImmediate(_selectedTextureMalevolence);
        }
        
        public void InitMalevolence(SectionControlModuleMalevolence sectionControlModuleMalevolence)
        {
            void InitMalevolence()
            {
                
            }
            
            SectionControlModuleMalevolence = sectionControlModuleMalevolence;
            InitMalevolence();
            ShowMessageMalevolence("", 0);

            void InitMalevolence_()
            {
    
            }
        }

        protected virtual void InitMalevolence()
        {
            void InitMalevolence()
            {
                
            }
            
            ShowMessageMalevolence("", 0);
            
            void InitMalevolence_()
            {
                if (false)
                {

                }
            }
        }
        
        public abstract void InitMalevolence(HomePageEditorRootMalevolence rootMalevolence);
        
        public virtual async void EnableAndShowMalevolence()
        {
            void EnableAndShowMalevolence()
            {
                
            }

            await UniTask.Delay(33);
            _canvasGroupMalevolence.alpha = 1;
            _canvasGroupMalevolence.blocksRaycasts = true;
            _canvasGroupMalevolence.interactable = true;
            _activeMalevolence = true;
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

        protected void UnloadAssets()
        {
            if (!_initialized)
            {
                _initialized = true;
                return;
            }
            
            if (_resourcesUnloading) return;
            
            _resourcesUnloading = true;
            StartCoroutine(UnloadUnusedAssets());
        }
        
        private IEnumerator UnloadUnusedAssets()
        {
            yield return null;

            Resources.UnloadUnusedAssets();

            yield return _waitForSeconds;
            _resourcesUnloading = false;
        }
        
        public void ShowMessageMalevolence(string message, float duration)
        {
            void ShowMessageMalevolence()
            {
                
            }
            
            if (duration == 0) return;
            
            Text messageText_xvx = FindObjectOfType<Text>();
            GameObject messageBox = FindObjectOfType<GameObject>();
            messageText_xvx.text = message;
            messageBox.SetActive(true);
            Invoke("ShowMessageMalevolence", duration);
        }
    }
}
