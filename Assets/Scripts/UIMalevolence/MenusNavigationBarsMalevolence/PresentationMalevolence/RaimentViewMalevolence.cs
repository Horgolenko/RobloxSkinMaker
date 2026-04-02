using DataHandlingUnitsMalevolence;
using DG.Tweening;
using RepresentationObjectOfDataMalevolence.WallpapersMalevolence;
using UIMalevolence.AnimatorMotionEngineMalevolence;
using UIMalevolence.ElementComponentsMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.MenusNavigationBarsMalevolence.PresentationMalevolence
{
    public class RaimentViewMalevolence : MonoBehaviour
    {
        private const float ShowDurationMalevolence = 0.25f;
        private const float HideDurationMalevolence = 0.25f;

        [FormerlySerializedAs("_likeSprite_Formidable")] [SerializeField] private Sprite _likeSpriteMalevolence;
        [FormerlySerializedAs("_dislikeSprite_Formidable")] [SerializeField] private Sprite _dislikeSpriteMalevolence;
        [FormerlySerializedAs("_background_Formidable")] [SerializeField] private GameObject _backgroundMalevolence;
        [FormerlySerializedAs("_rectTransform_Formidable")] [SerializeField] private RectTransform _rectTransformMalevolence;
        [FormerlySerializedAs("_backButton_Formidable")] [SerializeField] private Button _backButtonMalevolence;
        [FormerlySerializedAs("_image_Formidable")] [SerializeField] private RawImage _imageMalevolence;
        [FormerlySerializedAs("_playButton_Formidable")] [SerializeField] private Button _playButtonMalevolence;
        [FormerlySerializedAs("_likeButton_Formidable")] [SerializeField] private Button _likeButtonMalevolence;
        [FormerlySerializedAs("_likeButtonImage_Formidable")] [SerializeField] private Image _likeButtonImageMalevolence;
        [FormerlySerializedAs("_spinner_Formidable")] [SerializeField] private SpinnerMalevolence _spinnerMalevolence;

        private bool _preferredOfWallpapers;
        private WallpaperItemMalevolence _outfitItemMalevolence;
        private Vector2 _startPositionMalevolence;
        private readonly Vector2 _endPositionMalevolence = Vector2.zero;

        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            RaimentUIBarMalevolence.OnOutfitClickedMalevolence += OnRaimentClickedMalevolence;
            _backButtonMalevolence.onClick.AddListener(OnBackClickedMalevolence());
        }

        private void Start()
        {
            void StartMalevolence()
            {
                
            }
            
            _startPositionMalevolence = new Vector2(_rectTransformMalevolence.rect.width, 0);
            _rectTransformMalevolence.anchoredPosition = _startPositionMalevolence;
        }
        
        private void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }
            
            RaimentUIBarMalevolence.OnOutfitClickedMalevolence -= OnRaimentClickedMalevolence;
        }

        private UnityAction OnBackClickedMalevolence()
        {
            void OnBackClickedMalevolence()
            {

            }
            
            void OnBackClickedMalevolence_()
            {

            }
            
            void BackMalevolence()
            {
                HideMalevolence();
            }

            return BackMalevolence;
        }
        
        private void OnRaimentClickedMalevolence(RaimentElementComponentMalevolence elementComponentMalevolence)
        {
            void OnRaimentClickedMalevolence()
            {

            }
            
            InitMalevolence(elementComponentMalevolence, elementComponentMalevolence.RaimentMalevolence);
            ShowMalevolence();
            
            void OnRaimentClickedMalevolence_()
            {

            }
        }
        
        private void InitMalevolence(RaimentElementComponentMalevolence elementComponentMalevolence, RaimentGridItemPageElementMalevolence raiment)
        {
            void InitMalevolence()
            {
                
            }
            
            if (raiment.TextureMalevolence != null)
            {
                _spinnerMalevolence.FinishRotationMalevolence();
                _imageMalevolence.texture = raiment.TextureMalevolence;
            }
            else
            {
                _spinnerMalevolence.BeginRotationMalevolence();
                RaimentElementComponentMalevolence.SpriteLoadedMalevolence += OnSpriteLoadedMalevolence;
            }
            
            _outfitItemMalevolence = raiment.ModelMalevolence;

            _preferredOfWallpapers = raiment.ModelMalevolence.favoriteMalevolence;
            _likeButtonImageMalevolence.sprite = raiment.ModelMalevolence.favoriteMalevolence ? _likeSpriteMalevolence : _dislikeSpriteMalevolence;
            _likeButtonMalevolence.onClick.RemoveAllListeners();
            _likeButtonMalevolence.onClick.AddListener(() =>
            {
                LikeMalevolence();
                elementComponentMalevolence.onLikeClickMalevolence.Invoke();
                _likeButtonImageMalevolence.sprite = raiment.ModelMalevolence.favoriteMalevolence ? _likeSpriteMalevolence : _dislikeSpriteMalevolence;
            });

            _playButtonMalevolence.onClick.RemoveAllListeners();
            _playButtonMalevolence.onClick.AddListener(() => elementComponentMalevolence.onDownloadClickMalevolence.Invoke());
        }

        private void LikeMalevolence()
        {
            _preferredOfWallpapers = !_preferredOfWallpapers;
            _likeButtonImageMalevolence.sprite = _preferredOfWallpapers ? _likeSpriteMalevolence : _dislikeSpriteMalevolence;
        }
        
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
        
        private void ShowMalevolence()
        {
            void ShowMalevolence()
            {
                
            }
            
            _backgroundMalevolence.SetActive(true);
            _rectTransformMalevolence.DOAnchorPos(_endPositionMalevolence, ShowDurationMalevolence);
        }

        private void HideMalevolence()
        {
            void HideMalevolence()
            {
                
            }
            
            var tweener_xvx = _rectTransformMalevolence.DOAnchorPos(_startPositionMalevolence, HideDurationMalevolence);
            tweener_xvx.SetDelay(0.2f);
            tweener_xvx.onComplete += () =>
            {
                _backgroundMalevolence.SetActive(false);
                _imageMalevolence.texture = null;
            };
        }
        
        private void OnSpriteLoadedMalevolence(string elementName, Texture2D texture)
        {
            void OnSpriteLoadedMalevolence()
            {
                
            }
            
            if (!_outfitItemMalevolence.imageFilePathMalevolence.Equals(elementName)) return;

            _spinnerMalevolence.FinishRotationMalevolence();
            _imageMalevolence.texture = texture;
        }
    }
}
