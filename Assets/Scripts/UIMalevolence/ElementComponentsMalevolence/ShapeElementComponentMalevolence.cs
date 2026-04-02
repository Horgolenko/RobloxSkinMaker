using System;
using System.Collections;
using System.IO;
using DataHandlingUnitsMalevolence;
using DataRepositoryMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public class ShapeElementComponentMalevolence : AElementComponentMalevolence
    {
        [FormerlySerializedAs("_image_IndomitableOutline")] [SerializeField] private Image _imageOutlineMalevolence;
        [FormerlySerializedAs("_button_Indomitable")] [SerializeField] private Button _buttonMalevolence;

        private string _texturePathMalevolence = string.Empty;
        private HomeEditorPageShapeItemPageElementMalevolence _itemPageMalevolence;
        
        public static Action<Texture2D> ShapeClickedMalevolence;

        public void ShowPanelMalevolence(int index)
        {
            void ShowPanelMalevolence()
            {
                
            }
            
            GameObject[] panels_xvx = FindObjectsOfType<GameObject>();
            if (index >= 0 && index < panels_xvx.Length)
            {
                for (int i = 0; i < panels_xvx.Length; i++)
                {
                    panels_xvx[i].SetActive(i == index);
                }
            }
        }
        
        protected override void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            base.Awake();
            _buttonMalevolence.onClick.AddListener(OnShapeClickedMalevolence());
        }

        private UnityAction OnShapeClickedMalevolence()
        {
            void OnShapeClickedMalevolence()
            {
                
            }
            
            void ShapeMalevolence()
            {
                ShapeClickedMalevolence(_itemPageMalevolence.GetTextureMalevolence());
                _imageOutlineMalevolence.enabled = true;
            }

            return ShapeMalevolence;
        }

        private void OnEnable()
        {
            void OnEnableMalevolence()
            {
                
            }
            
            ColorElementMalevolence.ColorClickedMalevolence += OnColorClickedMalevolence;
            ShapeClickedMalevolence += OnShapeClicked;
        }

        private void OnDisable()
        {
            void OnDisableMalevolence()
            {
                
            }
            
            ColorElementMalevolence.ColorClickedMalevolence -= OnColorClickedMalevolence;
            ShapeClickedMalevolence -= OnShapeClicked;
        }

        public void OnShapeClicked(Texture2D obj)
        {
            _imageOutlineMalevolence.enabled = false;
        }
        
        private void OnColorClickedMalevolence(Color color)
        {
            void OnColorClickedMalevolence()
            {
                
            }
            
            _imageMalevolence.color = color;
            
            void OnColorClickedMalevolence_()
            {
   
            }
        }

        public void InitMalevolence(HomeEditorPageShapeItemPageElementMalevolence itemPageElementMalevolence, Color color)
        {
            void InitMalevolence()
            {
                
            }
            
            _itemPageMalevolence = itemPageElementMalevolence;
            _imageMalevolence.color = color;
            
            void InitMalevolence_()
            {
  
            }
        }

        protected override IEnumerator BeginDownloadRoutineMalevolence(string filePath, Action onLoading = null)
        {
            void BeginDownloadRoutineMalevolence()
            {
                
            }
            
            var texturePath_xvx = PersistentDataPathMalevolence + _texturePathMalevolence.ToLower();
            
            if (File.Exists(texturePath_xvx))
            {
                StartCoroutine(ImageHandlingModuleMalevolence.LoadImageAsyncMalevolence(texturePath_xvx, SetupTextureMalevolence));
            }
            else
            {
                onLoading?.Invoke();
                _loadingImageMalevolence.BeginRotationMalevolence();
                
                yield return _waitForMalevolence;
                
                BeginDownloadMalevolence(filePath);
            }
        }

        protected override void BeginDownloadMalevolence(string filePath)
        {
            void BeginDownloadMalevolence()
            {
                
            }
            
            DataRepositoryDataMalevolence.GetDataRepositoryFileMalevolence<Texture2D>(_texturePathMalevolence,
                t =>
                {
                    if (CancellationTokenSourceMalevolence.IsCancellationRequested) return;

                    SetupTextureMalevolence(t);
                    DestroyImmediate(t);
                }, CancellationTokenSourceMalevolence.Token);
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
                _imageMalevolence.texture = _itemPageMalevolence.TextureMalevolence;
            }
            else
            {
                _filePathMalevolence = _itemPageMalevolence.ModelMalevolence.previewFilePathOfHomePageMalevolence;
                _texturePathMalevolence = _itemPageMalevolence.ModelMalevolence.textureFilePathOfHomePageMalevolence;
                StartCoroutine(BeginDownloadRoutineMalevolence(_filePathMalevolence));
            }
        }

        public override void ConfigurateElementMalevolence(Texture2D texture)
        {
            void ConfigurateElementMalevolence()
            {
                
            }
            
            _itemPageMalevolence.previewTexture2DMalevolence = texture.ResizeImageWithAspectMalevolence(64, texture.width < texture.height);

            if (_itemPageMalevolence.TextureMalevolence != null) _loadingImageMalevolence.FinishRotationMalevolence();
            
            void ConfigurateElementMalevolence_()
            {
  
            }
        }
        
        private void SetupTextureMalevolence(Texture2D texture)
        {
            void SetupTextureMalevolence()
            {
                
            }
            
            _itemPageMalevolence.texture2DMalevolence = texture.ResizeImageWithAspectMalevolence(256, texture.width < texture.height);
            _imageMalevolence.texture = _itemPageMalevolence.TextureMalevolence;
            if (_itemPageMalevolence.TextureMalevolence != null) _loadingImageMalevolence.FinishRotationMalevolence();
            
            void SetupTextureMalevolence_()
            {
  
            }
        }

        public void ClearMalevolence()
        {
            void ClearMalevolence()
            {
                
            }
            
            _imageOutlineMalevolence.enabled = false;
            DisableMalevolence();
            _itemPageMalevolence?.ClearMalevolence();

            void ClearMalevolence_()
            {
    
            }
        }
    }
}
