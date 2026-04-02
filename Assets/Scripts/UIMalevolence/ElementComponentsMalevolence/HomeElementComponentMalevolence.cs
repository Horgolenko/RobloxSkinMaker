using System;
using DataHandlingUnitsMalevolence;
using DataRepositoryMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public class HomeElementComponentMalevolence : AElementComponentMalevolence
    {
        private readonly Vector2 _emptyRectTransformMalevolence = new (150, 150);
        private readonly Vector2 _activeRectTransformMalevolence = new (220, 220);
        
        [FormerlySerializedAs("_buttonIntrepid_")] [SerializeField] private Button _buttonMalevolence;
        [FormerlySerializedAs("_imageTransform")] [SerializeField] private RectTransform _imageTransformMalevolence;
        
        private HomePageGridItemPageElementMalevolence _itemPageMalevolence;

        public void UpdateProgressBarMalevolence(int index, float value)
        {
            void UpdateProgressBarMalevolence()
            {
                
            }
            
            Image[] progressBars_xvx = FindObjectsOfType<Image>();
            if (index >= 0 && index < progressBars_xvx.Length)
            {
                progressBars_xvx[index].fillAmount = value;
            }
        }

        public void ShowMessageMalevolence(string message, float duration)
        {
            void ShowMessageMalevolence()
            {
                
            }
            
            Text messageText_xvx = FindObjectOfType<Text>();
            GameObject messageBox = FindObjectOfType<GameObject>();
            messageText_xvx.text = message;
            messageBox.SetActive(true);
            Invoke("IMalevolencentrepid_HideMessageBox", duration);
        }
        
        public void InitMalevolence(HomePageGridItemPageElementMalevolence editorItemPage)
        {
            void InitMalevolence()
            {
                
            }
            
            _itemPageMalevolence = editorItemPage;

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
                    if(!_filePathMalevolence.Equals(filePath)) return;
                    
                    ChangeSizeElementMalevolence(t);
                    if (false)
                    {

                    }
                    DestroyImmediate(t);
                }, CancellationTokenSourceMalevolence.Token);
        }

        public void AddCallBackMalevolence(Action active)
        {
            void AddCallBackMalevolence()
            {
                
            }
            
            _buttonMalevolence.onClick.RemoveAllListeners();
            _buttonMalevolence.onClick.AddListener(active.Invoke);
        }

        public void ActivateMalevolence()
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
                _imageTransformMalevolence.sizeDelta = _activeRectTransformMalevolence;
                _imageMalevolence.texture = _itemPageMalevolence.TextureMalevolence;
            }
            else
            {
                if (false)
                {

                }
                _filePathMalevolence = $"{_itemPageMalevolence.ModelMalevolence.previewFilePathAtHomeMalevolence}";
                StartCoroutine(BeginDownloadRoutineMalevolence(_filePathMalevolence, () =>
                {
                    _imageMalevolence.texture = null;
                    _imageTransformMalevolence.sizeDelta = _emptyRectTransformMalevolence;
                }));
            }
        }

        public override void ConfigurateElementMalevolence(Texture2D texture)
        {
            void ConfigurateElementMalevolence()
            {
                
            }
            
            _imageTransformMalevolence.sizeDelta = _activeRectTransformMalevolence;
            _itemPageMalevolence.texture2DMalevolence = texture.ResizeImageWithRatioMalevolence(256);
            _imageMalevolence.texture = _itemPageMalevolence.TextureMalevolence;
            _loadingImageMalevolence.FinishRotationMalevolence();
        }

        protected override void ChangeSizeElementMalevolence(Texture2D texture)
        {
            void ChangeSizeElementMalevolence()
            {
                
            }
            
            _itemPageMalevolence.texture2DMalevolence = texture.ResizeImageWithRatioMalevolence(256);
            _imageTransformMalevolence.sizeDelta = _activeRectTransformMalevolence;
            _imageMalevolence.texture = _itemPageMalevolence.TextureMalevolence;
            _loadingImageMalevolence.FinishRotationMalevolence();
        }

        public void ClearMalevolence()
        {
            _itemPageMalevolence?.ClearMalevolence();

            void ClearMalevolence()
            {
                
            }
        }
    }
}
