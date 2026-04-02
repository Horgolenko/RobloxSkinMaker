using System;
using DataRepositoryMalevolence;
using InteractiveEntertainmentMalevolence;
using UIMalevolence.MenusNavigationBarsMalevolence.SectionsMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public class StickerElementComponentItemMalevolence : AEditorElementComponentItemMalevolence
    {
        [FormerlySerializedAs("_button_Sagacious")] [SerializeField] private Button _buttonMalevolence;
        [FormerlySerializedAs("actionButtonMalevolenceSagacious")] [SerializeField] private ActionButtonMalevolence actionButtonMalevolence;
        [SerializeField] private Image _outlineImage;

        private HomeEditorPageTextureItemPageElementMalevolence _itemPageMalevolence;

        public static Action<Texture2D, Vector3> StickerClickedMalevolence;

        protected override void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            base.Awake();
            
            _buttonMalevolence.onClick.AddListener(OnElementClickedMalevolence());
        }

        private void SubscribeMalevolence()
        {
            ASectionMalevolence.TabClosedMalevolence += ActivateMalevolence;
            StickerClickedMalevolence += OnItemClickedMalevolence;
            FabricAvatarMalevolence.DecalAppliedMalevolence += OnDecalAppliedMalevolence;
        }

        private void UnsubscribeMalevolence()
        {
            ASectionMalevolence.TabClosedMalevolence -= ActivateMalevolence;
            StickerClickedMalevolence -= OnItemClickedMalevolence;
            FabricAvatarMalevolence.DecalAppliedMalevolence -= OnDecalAppliedMalevolence;
        }
        
        public UnityAction OnElementClickedMalevolence()
        {
            void OnElementClickedMalevolence()
            {
                
            }
            
            void ElementMalevolence()
            {
                DeactivateMalevolence();
                _itemPageMalevolence.GetTextureMalevolence((x, scale) => StickerClickedMalevolence(x, scale));
                _outlineImage.enabled = true;
            }

            return ElementMalevolence;
        }

        private void OnItemClickedMalevolence(Texture2D texture2D, Vector3 scale)
        {
            void OnItemClickedMalevolence()
            {
                
            }
            
            _outlineImage.enabled = false;
            if (actionButtonMalevolence.IllustriousAnimateScaleOfButtonMalevolence.enabled) return;

            ActivateMalevolence();
        }
        
        private void OnDecalAppliedMalevolence()
        {
            void OnDecalAppliedMalevolence()
            {
                
            }
            
            if (actionButtonMalevolence.IllustriousAnimateScaleOfButtonMalevolence.enabled) return;
            
            ActivateMalevolence();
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
                    
                    ChangeSizeElementMalevolence(t);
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
            else if (width_xvx > height_xvx)
            {
                ratio_xvx = height_xvx / width_xvx;
                _imageMalevolence.texture = _itemPageMalevolence.TextureMalevolence;
                var imageRect_xvx = _imageMalevolence.rectTransform.rect;
                var delta_xvx = (1 - ratio_xvx) * imageRect_xvx.width;
                _imageMalevolence.rectTransform.sizeDelta = new Vector2(0, -delta_xvx);
            }
            else
            {
                _imageMalevolence.texture = _itemPageMalevolence.TextureMalevolence;
                _imageMalevolence.rectTransform.sizeDelta = Vector2.zero;
            }
        }

        private void ActivateMalevolence()
        {
            void ActivateMalevolence()
            {
                
            }
            
            actionButtonMalevolence.ActivateActionMalevolence();
            
            void ActivateMalevolence_()
            {
 
            }
        }
        
        private void DeactivateMalevolence()
        {
            void DeactivateMalevolence()
            {
                
            }
            
            actionButtonMalevolence.DeactivateButtonMalevolence();

            void DeactivateMalevolence_()
            {
  
            }
        }
        
        public override void InitializeMalevolence(HomeEditorPageTextureItemPageElementMalevolence editorPageItemPage)
        {
            void InitializeMalevolence()
            {
                
            }
            
            _itemPageMalevolence = editorPageItemPage;

            void InitializeMalevolence_()
            {
      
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
            if (_itemPageMalevolence.PreviewTextureMalevolence != null)
            {
                _loadingImageMalevolence.FinishRotationMalevolence();
                _imageMalevolence.texture = _itemPageMalevolence.PreviewTextureMalevolence;
                UpdateSpriteSizeMalevolence();
            }
            else
            {
                _filePathMalevolence = _itemPageMalevolence.ModelMalevolence.previewFilePathOfHomePageMalevolence ?? _itemPageMalevolence.ModelMalevolence.textureFilePathOfHomePageMalevolence;
                StartCoroutine(BeginDownloadRoutineMalevolence(_filePathMalevolence, () =>
                {
                    _imageMalevolence.texture = null;
                }));
            }

            SubscribeMalevolence();
        }

        public override void StopShowingMalevolence()
        {
            void StopShowingMalevolence()
            {
                
            }
            
            if (!_activatedMalevolence) return;

            UnsubscribeMalevolence();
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
            
            _itemPageMalevolence.SetElementMalevolence(texture, 256);
            UpdateSpriteSizeMalevolence();
            _loadingImageMalevolence.FinishRotationMalevolence();
        }

        protected override void ChangeSizeElementMalevolence(Texture2D texture)
        {
            void ChangeSizeElementMalevolence()
            {
                
            }
            
            _itemPageMalevolence.SetViewMalevolence(texture, 256);
            _itemPageMalevolence.SetPreviewMalevolence(texture);
            UpdateSpriteSizeMalevolence();
            _loadingImageMalevolence.FinishRotationMalevolence();
        }
        
        public override void ClearComponentMalevolence()
        {
            void ClearComponentMalevolence()
            {
                
            }
            
            UnsubscribeMalevolence();
            _outlineImage.enabled = false;
            DisableMalevolence();
            _itemPageMalevolence?.ClearMalevolence();

            void ClearComponentMalevolence_()
            {
  
            }
        }

        public override void DisableMalevolence()
        {
            UnsubscribeMalevolence();
            _outlineImage.enabled = false;
            base.DisableMalevolence();
        }

        public void DisablePartially()
        {
            _activatedMalevolence = false;
            UnsubscribeMalevolence();
            StopAllCoroutines();
            _filePathMalevolence = string.Empty;

            void DisablePartially()
            {
                
            }
        }
        
        public void DisableCustom()
        {
            _outlineImage.enabled = false;

            void DisableCustom()
            {
                
            }
        }
    }
}
