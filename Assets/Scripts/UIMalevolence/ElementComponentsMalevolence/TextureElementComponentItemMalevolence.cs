using System;
using DataRepositoryMalevolence;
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
    public class TextureElementComponentItemMalevolence : AEditorElementComponentItemMalevolence
    {
        [FormerlySerializedAs("_button_Tenacious")] [SerializeField] protected Button _buttonMalevolence;
        [FormerlySerializedAs("actionButtonMalevolenceXox")] [SerializeField] protected ActionButtonMalevolence _actionButtonMalevolence;
        [FormerlySerializedAs("_imageOutline_Resplendent")] [SerializeField] private Image _imageOutlineMalevolence;
        
        protected HomeEditorPageTextureItemPageElementMalevolence ItemPageMalevolence;

        public static Action<Texture2D> TextureClickedMalevolence;
        public static Action ItemClickedMalevolence;

        protected override void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            base.Awake();
            _buttonMalevolence.onClick.AddListener(OnElementClickedMalevolence());
            ItemClickedMalevolence += OnItemClickedMalevolence;
            ASectionMalevolence.TabClosedMalevolence += ActivateMalevolence;
        }

        private void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }

            ItemClickedMalevolence -= OnItemClickedMalevolence;
            ASectionMalevolence.TabClosedMalevolence -= ActivateMalevolence;
        }
        
        private void OnItemClickedMalevolence()
        {
            void OnItemClickedMalevolence()
            {
                
            }
            
            if (_actionButtonMalevolence.IllustriousAnimateScaleOfButtonMalevolence.enabled) return;

            ActivateMalevolence();
        }

        public virtual UnityAction OnElementClickedMalevolence()
        {
            void OnElementClickedMalevolence()
            {
                
            }
            
            void ElementMalevolence()
            {
                ItemClickedMalevolence();
                DeactivateMalevolence();
                ItemPageMalevolence.GetTextureMalevolence((x, scale) => TextureClickedMalevolence(x));
            }

            return ElementMalevolence;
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
        
        protected void UpdateSpriteSizeMalevolence()
        {
            _imageMalevolence.texture = ItemPageMalevolence.PreviewTextureMalevolence;
        }
        
        public override void InitializeMalevolence(HomeEditorPageTextureItemPageElementMalevolence editorPageItemPage)
        {
            void InitializeMalevolence()
            {
                
            }
            
            ItemPageMalevolence = editorPageItemPage;
        }

        public override void EnableComponentMalevolence()
        {
            void EnableComponentMalevolence()
            {
                
            }
            
            if (!IsOnScreenMalevolence()) return;
            if(_activatedMalevolence) return;

            _activatedMalevolence = true;
            if (ItemPageMalevolence.PreviewTextureMalevolence != null)
            {
                _loadingImageMalevolence.FinishRotationMalevolence();
                _imageMalevolence.texture = ItemPageMalevolence.PreviewTextureMalevolence;
            }
            else
            {
                _filePathMalevolence = ItemPageMalevolence.ModelMalevolence.previewFilePathOfHomePageMalevolence ?? ItemPageMalevolence.ModelMalevolence.textureFilePathOfHomePageMalevolence;
                StartCoroutine(BeginDownloadRoutineMalevolence(_filePathMalevolence, () =>
                {
                    _imageMalevolence.texture = null;
                }));
            }
        }

        public override void StopShowingMalevolence()
        {
            void StopShowingMalevolence()
            {
                
            }
            
            if (!_activatedMalevolence) return;

            _activatedMalevolence = false;
            StopAllCoroutines();
            _filePathMalevolence = string.Empty;
            ItemPageMalevolence?.ClearMalevolence();
        }
        
        public override void DisableMalevolence()
        {
            void DisableMalevolence()
            {
                
            }
            
            _activatedMalevolence = false;
            _filePathMalevolence = string.Empty;
            StopAllCoroutines();
            gameObject.SetActive(false);
            ActivateMalevolence();
        }

        public void ActivateMalevolence()
        {
            void ActivateMalevolence()
            {
                
            }
            
            _actionButtonMalevolence.ActivateWithoutScaleActionMalevolence();
            _imageOutlineMalevolence.enabled = false;

            void ActivateMalevolence_()
            {

            }
        }

        public void DeactivateMalevolence()
        {
            void DeactivateMalevolence()
            {
                
            }

            _actionButtonMalevolence.DeactivateWithoutScaleButtonMalevolence();
            _imageOutlineMalevolence.enabled = true;
            
            void DeactivateMalevolence_()
            {

            }
        }

        public override void ConfigurateElementMalevolence(Texture2D texture)
        {
            void ConfigurateElementMalevolence()
            {
                
            }
            
            ItemPageMalevolence.SetElementMalevolence(texture, 512);
            UpdateSpriteSizeMalevolence();
            _loadingImageMalevolence.FinishRotationMalevolence();
        }

        protected override void ChangeSizeElementMalevolence(Texture2D texture)
        {
            void ChangeSizeElementMalevolence()
            {
                
            }
            
            ItemPageMalevolence.SetPreviewMalevolence(texture);
            ItemPageMalevolence.SetTextureMalevolence(texture);
            UpdateSpriteSizeMalevolence();
            _loadingImageMalevolence.FinishRotationMalevolence();
        }

        public override void ClearComponentMalevolence()
        {
            void ClearComponentMalevolence()
            {
                
            }
            
            DisableMalevolence();
            _imageMalevolence.texture = null;
            ItemPageMalevolence?.ClearMalevolence();
        }
    }
}
