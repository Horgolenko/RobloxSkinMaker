using System;
using DataHandlingUnitsMalevolence;
using DataRepositoryMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public class RaimentElementComponentMalevolence : AElementComponentMalevolence
    {
        public const string OutfitMalevolence = "/wallpapers/";
        
        [FormerlySerializedAs("_elementButton_Indefatigable")] [SerializeField] private Button _elementButtonMalevolence;
        [FormerlySerializedAs("_like_IllustriousSprite")] [SerializeField] protected Sprite _likeSpriteMalevolence;
        [FormerlySerializedAs("_dislikeSprite_Illustrious")] [SerializeField] protected Sprite _dislikeSpriteMalevolence;
        [FormerlySerializedAs("_likeButton_Illustrious")] [SerializeField] protected Button _likeButtonMalevolence;
        [FormerlySerializedAs("_likeButtonImage_Illustrious")] [SerializeField] protected Image _likeButtonImageMalevolence;
        [FormerlySerializedAs("_downloadButton_Illustrious")] [SerializeField] protected Button _downloadButtonMalevolence;

        private RaimentGridItemPageElementMalevolence _itemPageMalevolence;
        private Action _likeActionMalevolence;
        private Action _downloadActionMalevolence;

        public static Action<string, Texture2D> SpriteLoadedMalevolence;
        public RaimentGridItemPageElementMalevolence RaimentMalevolence => _itemPageMalevolence;
        public Button.ButtonClickedEvent onLikeClickMalevolence => _likeButtonMalevolence.onClick;
        public Button.ButtonClickedEvent onDownloadClickMalevolence => _downloadButtonMalevolence.onClick;

        public void InitMalevolence(RaimentGridItemPageElementMalevolence pageElementMalevolence)
        {
            void InitMalevolence()
            {
                
            }
            
            _itemPageMalevolence = pageElementMalevolence;
            _likeButtonImageMalevolence.sprite = pageElementMalevolence.ModelMalevolence.favoriteMalevolence ? _likeSpriteMalevolence : _dislikeSpriteMalevolence;
        }

        protected override void BeginDownloadMalevolence(string filePath)
        {
            void BeginDownloadMalevolence()
            {
                
            }
            
            DataRepositoryDataMalevolence.GetDataRepositoryFileMalevolence<Texture2D>(filePath, t =>
            {
                if (CancellationTokenSourceMalevolence.IsCancellationRequested) return;
                if (t.width <= 8 || t.height <= 8) return;
                if(!_filePathMalevolence.Equals(filePath)) return;
                    
                ChangeSizeElementMalevolence(t);
                DestroyImmediate(t);
                
            }, CancellationTokenSourceMalevolence.Token);
        }

        public void AddCallBackMalevolence(Action active)
        {
            void AddCallBackMalevolence()
            {
                
            }
            
            _elementButtonMalevolence.onClick.RemoveAllListeners();
            _elementButtonMalevolence.onClick.AddListener(active.Invoke);
        }

        public void AddLikeBackcallMalevolence(Action active)
        {
            void AddLikeBackcallMalevolence()
            {
                
            }
            
            _likeButtonMalevolence.onClick.RemoveAllListeners();
            _likeButtonMalevolence.onClick.AddListener(LikeMalevolence);
            _likeButtonMalevolence.onClick.AddListener(active.Invoke);

            void AddLikeBackcallMalevolence_()
            {

            }
        }
        
        private void LikeMalevolence()
        {
            void LikeMalevolence()
            {
                
            }
            
            if (_itemPageMalevolence != null)
            {
                _itemPageMalevolence.ModelMalevolence.favoriteMalevolence = !_itemPageMalevolence.ModelMalevolence.favoriteMalevolence;
                _likeButtonImageMalevolence.sprite = _itemPageMalevolence.ModelMalevolence.favoriteMalevolence ? _likeSpriteMalevolence : _dislikeSpriteMalevolence;
            }
        }
        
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

        public void AddDownloadCallbackMalevolence(Action active)
        {
            void AddDownloadCallbackMalevolence()
            {

            }
            
            _downloadActionMalevolence = active;
            _downloadButtonMalevolence.onClick.RemoveAllListeners();
            _downloadButtonMalevolence.onClick.AddListener(active.Invoke);
            
            void AddDownloadCallbackMalevolence_()
            {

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
                _loadingImageMalevolence.FinishRotationMalevolence();
                _imageMalevolence.texture = _itemPageMalevolence.TextureMalevolence;
            }
            else
            {
                _filePathMalevolence = $"{OutfitMalevolence}{_itemPageMalevolence.ModelMalevolence.imageFilePathMalevolence}";
                StartCoroutine(BeginDownloadRoutineMalevolence(_filePathMalevolence, () =>
                {
                    _imageMalevolence.texture = null;
                }));
            }
        }

        public override void ConfigurateElementMalevolence(Texture2D texture)
        {
            void ConfigurateElementMalevolence()
            {
                
            }
            
            _itemPageMalevolence._texture2DMalevolence = texture;
            _imageMalevolence.texture = _itemPageMalevolence.TextureMalevolence;
            SpriteLoadedMalevolence?.Invoke(_itemPageMalevolence.ModelMalevolence.imageFilePathMalevolence, _itemPageMalevolence.TextureMalevolence);
            _loadingImageMalevolence.FinishRotationMalevolence();
        }

        protected override void ChangeSizeElementMalevolence(Texture2D texture)
        {
            void ChangeSizeElementMalevolence()
            {
                
            }
            
            _itemPageMalevolence._texture2DMalevolence = texture.ResizeImageWithRatioMalevolence(256);
            _imageMalevolence.texture = _itemPageMalevolence.TextureMalevolence;
            SpriteLoadedMalevolence?.Invoke(_itemPageMalevolence.ModelMalevolence.imageFilePathMalevolence, _itemPageMalevolence.TextureMalevolence);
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
