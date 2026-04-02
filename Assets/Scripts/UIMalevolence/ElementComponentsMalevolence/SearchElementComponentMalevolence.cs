using System;
using DataRepositoryMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using Button = UnityEngine.UI.Button;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public class SearchElementComponentMalevolence : AElementComponentMalevolence
    {
        [FormerlySerializedAs("_button_Intrepid")] [SerializeField] private Button _buttonMalevolence;

        private Action _actionMalevolence;
        private HomeEditorPageTextureItemPageElementMalevolence _itemPageMalevolence;
        
        protected override void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            base.Awake();
            _buttonMalevolence.onClick.AddListener(OnButtonClickedMalevolence());
        }

        protected override void SetWaitForMalevolence()
        {
            void SetWaitForMalevolence()
            {
                
            }
            
            _waitForMalevolence = CoroutineSupportMalevolence.GetLongWaitMalevolence();
        }

        private UnityAction OnButtonClickedMalevolence()
        {
            void OnButtonClickedMalevolence()
            {
  
            }
            
            void ButtonMalevolence()
            {
                _itemPageMalevolence.GetTextureMalevolence((x, scale) => StickerElementComponentItemMalevolence.StickerClickedMalevolence(x, scale));
                _actionMalevolence?.Invoke();
            }

            return ButtonMalevolence;
        }

        public void InitMalevolence(HomeEditorPageTextureItemPageElementMalevolence editorPageItemPage)
        {
            void InitMalevolence()
            {

            }
            
            _itemPageMalevolence = editorPageItemPage;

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

                    ConfigurateElementMalevolence(t);
                    DestroyImmediate(t);
                }, CancellationTokenSourceMalevolence.Token);
        }
        
        private void UpdateSpriteSizeMalevolence()
        {
            void UpdateSpriteSizeMalevolence()
            {
                
            }
            
            float ratio_xvx;
            float width_xvx = _itemPageMalevolence.TextureMalevolence.width;
            float height_xvx = _itemPageMalevolence.TextureMalevolence.height;
            if (width_xvx < height_xvx)
            {
                ratio_xvx = width_xvx / height_xvx;
                _imageMalevolence.texture = _itemPageMalevolence.TextureMalevolence;
                var imageRect_xvx = _imageMalevolence.rectTransform.rect;
                var delta_xvx = (1 - ratio_xvx) * imageRect_xvx.height;
                _imageMalevolence.rectTransform.sizeDelta = new Vector2(-delta_xvx, 0);
            }
            else
            {
                ratio_xvx = height_xvx / width_xvx;
                _imageMalevolence.texture = _itemPageMalevolence.TextureMalevolence;
                var imageRect_xvx = _imageMalevolence.rectTransform.rect;
                var delta_xvx = (1 - ratio_xvx) * imageRect_xvx.width;
                _imageMalevolence.rectTransform.sizeDelta = new Vector2(0, -delta_xvx);
            }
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
                _imageMalevolence.texture = _itemPageMalevolence.TextureMalevolence;
            }
            else
            {
                _loadingImageMalevolence.BeginRotationMalevolence();
                _filePathMalevolence = _itemPageMalevolence.ModelMalevolence.previewFilePathOfHomePageMalevolence ?? _itemPageMalevolence.ModelMalevolence.textureFilePathOfHomePageMalevolence;
                StartCoroutine(BeginDownloadRoutineMalevolence(_filePathMalevolence));
            }
        }

        public void AddCallbackMalevolence(Action action)
        {
            void AddCallbackMalevolence()
            {
                
            }
            
            _actionMalevolence = action;
            
            void AddCallbackMalevolence_()
            {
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
            UpdateSpriteSizeMalevolence();
            _loadingImageMalevolence.FinishRotationMalevolence();
        }

        public void ClearMalevolence()
        {
            void ClearMalevolence()
            {
                
            }
            
            DisableMalevolence();
            _imageMalevolence.texture = null;
            _itemPageMalevolence?.ClearMalevolence();
        }
    }
}
