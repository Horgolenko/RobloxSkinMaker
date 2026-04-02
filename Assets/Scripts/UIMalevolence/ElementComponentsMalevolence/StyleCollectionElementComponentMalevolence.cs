using System;
using DataHandlingUnitsMalevolence;
using DataRepositoryMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public class StyleCollectionElementComponentMalevolence : AElementComponentMalevolence
    {
        public const string LookbookMalevolence = "/lookbook/";
        
        [FormerlySerializedAs("_imageOutline_Resplendent")] [SerializeField] private Image _imageOutlineMalevolence;
        [FormerlySerializedAs("_button_Magnanimous")] [SerializeField] private Button _buttonMalevolence;
        [FormerlySerializedAs("actionButtonMalevolenceXox")] [SerializeField] private ActionButtonMalevolence actionButtonMalevolence;

        private StyleCollectionGridItemPageElementMalevolence _itemPageMalevolence;

        private static Action LookbookClickedMalevolence;
        public static Action LookbookClickedAgainMalevolence;
        
        public void InitMalevolence(StyleCollectionGridItemPageElementMalevolence styleCollectionItemPage)
        {
            void InitMalevolence()
            {
                
            }
            
            _itemPageMalevolence = styleCollectionItemPage;

            void InitMalevolence_()
            {

            }
        }

        private void OnEnable()
        {
            void OnEnableMalevolence()
            {
                
            }
            
            LookbookClickedMalevolence += OnItemClickedMalevolence;
        }

        private void OnDisable()
        {
            void OnDisableMalevolence()
            {
                
            }
            
            LookbookClickedMalevolence -= OnItemClickedMalevolence;
        }

        public void AddCallBackMalevolence(Action active)
        {
            void AddCallBackMalevolence()
            {
                
            }
            
            _buttonMalevolence.onClick.RemoveAllListeners();
            _buttonMalevolence.onClick.AddListener(() =>
            {
                if (_imageOutlineMalevolence.enabled)
                {
                    LookbookClickedAgainMalevolence?.Invoke();
                    ActivateButtonMalevolence();
                }
                else
                {
                    LookbookClickedMalevolence?.Invoke();
                    active.Invoke();
                    DeactivateButtonMalevolence();
                }
            });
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
                _filePathMalevolence = $"{LookbookMalevolence}{_itemPageMalevolence.ModelMalevolence.textureFilePathOfStyleCollectionMalevolence}";
                StartCoroutine(BeginDownloadRoutineMalevolence(_filePathMalevolence, () =>
                {
                    _imageMalevolence.texture = null;
                }));
            }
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
        
        public void ActivateButtonMalevolence()
        {
            void ActivateButtonMalevolence()
            {
                
            }
            
            _imageOutlineMalevolence.enabled = false;
            
            void ActivateButtonMalevolence_()
            {
                
            }
        }
        
        private void DeactivateButtonMalevolence()
        {
            void DeactivateButtonMalevolence()
            {
                
            }
            
            _imageOutlineMalevolence.enabled = true;

            void DeactivateButtonMalevolence_()
            {
 
            }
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
        
        private void OnItemClickedMalevolence()
        {
            void OnItemClickedMalevolence()
            {
                
            }
            
            if (!_imageOutlineMalevolence.enabled) return;
            
            ActivateButtonMalevolence();
        }

        public override void ConfigurateElementMalevolence(Texture2D texture)
        {
            void ConfigurateElementMalevolence()
            {
                
            }
            
            _itemPageMalevolence.texture2DMalevolence = texture;
            _imageMalevolence.texture = _itemPageMalevolence.TextureMalevolence.ResizeImageWithRatioMalevolence(64);
            _loadingImageMalevolence.FinishRotationMalevolence();
        }

        protected override void ChangeSizeElementMalevolence(Texture2D texture)
        {
            void ChangeSizeElementMalevolence()
            {
                
            }
            
            _itemPageMalevolence.texture2DMalevolence = texture.ResizeImageWithRatioMalevolence(512);
            _imageMalevolence.texture = _itemPageMalevolence.TextureMalevolence;
            _loadingImageMalevolence.FinishRotationMalevolence();
        }
    }
}
