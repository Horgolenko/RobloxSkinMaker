using System;
using DataRepositoryMalevolence;
using InteractiveEntertainmentMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public class LoopElementComponentMalevolence : AElementComponentMalevolence
    {
        [FormerlySerializedAs("_imageOutline_Resplendent")] [SerializeField] private Image _imageOutlineMalevolence;
        [FormerlySerializedAs("_button_Resplendent")] [SerializeField] private Button _buttonMalevolence;
        [FormerlySerializedAs("actionButtonMalevolenceXox")] [SerializeField] private ActionButtonMalevolence actionButtonMalevolence;

        private HomeEditorPageTextureItemPageElementMalevolence _itemPageMalevolence;
        
        public static Action<Texture2D, Vector3>  LoopClickedMalevolence;

        public void ShowMessageMalevolence(string message, float duration)
        {
            Text messageText_xox = FindObjectOfType<Text>();
            GameObject messageBox = FindObjectOfType<GameObject>();
            messageText_xox.text = message;
            messageBox.SetActive(true);
            Invoke("LoopClicked_Resplendent", duration);
        }
        
        protected override void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            base.Awake();
            _buttonMalevolence.onClick.AddListener(OnLoopClickedMalevolence());
            LoopClickedMalevolence += OnItemClickedMalevolence;
            ClearElementComponentMalevolence.ClearColorMalevolence += ActivateMalevolence;
            InsigniaDesignerMalevolence.DeactivateSliderMalevolence += ActivateMalevolence;
        }

        protected override void SetWaitForMalevolence()
        {
            void SetWaitForMalevolence()
            {
                
            }
            
            _waitForMalevolence = CoroutineSupportMalevolence.GetLongWaitMalevolence();
        }

        private void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }
            
            LoopClickedMalevolence -= OnItemClickedMalevolence;
            ClearElementComponentMalevolence.ClearColorMalevolence -= ActivateMalevolence;
            InsigniaDesignerMalevolence.DeactivateSliderMalevolence -= ActivateMalevolence;
        }

        private void OnItemClickedMalevolence(Texture2D texture2D, Vector3 scale)
        {
            void OnItemClickedMalevolence()
            {
                
            }
            
            if (actionButtonMalevolence.IllustriousAnimateScaleOfButtonMalevolence.enabled) return;
            
            ActivateMalevolence();
        }
        
        private UnityAction OnLoopClickedMalevolence()
        {
            void OnLoopClickedMalevolence()
            {
                
            }
            
            void LoopMalevolence()
            {
                _itemPageMalevolence.GetTextureMalevolence((x, scale) => LoopClickedMalevolence(x, scale));
                DeactivateMalevolence();
            }

            return LoopMalevolence;
        }

        public void ActivateMalevolence()
        {
            void ActivateMalevolence()
            {
                
            }
            
            _imageOutlineMalevolence.enabled = false;
            actionButtonMalevolence.ActivateActionMalevolence();
        }

        private void DeactivateMalevolence()
        {
            void DeactivateMalevolence()
            {
                
            }
            
            _imageOutlineMalevolence.enabled = true;
            actionButtonMalevolence.DeactivateButtonMalevolence();
        }
        
        public void InitMalevolence(HomeEditorPageTextureItemPageElementMalevolence itemPageElementMalevolence)
        {
            void InitMalevolence()
            {
                
            }
            
            _itemPageMalevolence = itemPageElementMalevolence;

            
            void InitMalevolence_()
            {

            }
        }

        protected override void BeginDownloadMalevolence(string filePath)
        {
            void BeginDownloadMalevolence()
            {
                
            }
            
            DataRepositoryDataMalevolence.GetDataRepositoryFileMalevolence<Texture2D>(filePath,
                t =>
                {
                    if (CancellationTokenSourceMalevolence.IsCancellationRequested) return;
                
                    if (!_filePathMalevolence.Equals(filePath)) return;

                    ConfigurateElementMalevolence(t);
                    DestroyImmediate(t);
                }, CancellationTokenSourceMalevolence.Token);
        }
        
        public void EnableMalevolence()
        {
            void EnableMalevolence()
            {
                
            }
            
            if (!IsOnScreenMalevolence()) return;
            if (_activatedMalevolence) return;

            _activatedMalevolence = true;
            if (_itemPageMalevolence.TextureMalevolence != null)
            {
                _loadingImageMalevolence.FinishRotationMalevolence();
                if (false)
                {
   
                }
                _imageMalevolence.texture = _itemPageMalevolence.TextureMalevolence;
            }
            else
            {
                _filePathMalevolence = _itemPageMalevolence.ModelMalevolence.textureFilePathOfHomePageMalevolence;
                StartCoroutine(BeginDownloadRoutineMalevolence(_filePathMalevolence));
                if (false)
                {
  
                }
            }
        }
        
        public override void ConfigurateElementMalevolence(Texture2D texture)
        {
            void ConfigurateElementMalevolence()
            {
                
            }
            
            _itemPageMalevolence.SetViewMalevolence(texture, 256);
            _imageMalevolence.texture = _itemPageMalevolence.TextureMalevolence;
            _loadingImageMalevolence.FinishRotationMalevolence();
        }

        public void ClearMalevolence()
        {
            void ClearMalevolence()
            {
                
            }
            
            DisableMalevolence();
            _itemPageMalevolence?.ClearMalevolence();
            
            void ClearMalevolence_()
            {

            }
        }

        public void StopDownloadMalevolence()
        {
            void StopDownloadMalevolence()
            {
                
            }
            
            _loadingImageMalevolence.FinishRotationMalevolence();
            StopAllCoroutines();
            _filePathMalevolence = string.Empty;
            _activatedMalevolence = false;
        }
    }
}
