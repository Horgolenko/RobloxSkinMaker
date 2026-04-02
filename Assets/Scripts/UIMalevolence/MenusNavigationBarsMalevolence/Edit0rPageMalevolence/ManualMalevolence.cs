using DG.Tweening;
using InteractiveEntertainmentMalevolence;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using UIMalevolence.ControlModuleMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;
using Button = UnityEngine.UI.Button;

namespace UIMalevolence.MenusNavigationBarsMalevolence.Edit0rPageMalevolence
{
    public class ManualMalevolence : AMenuBarMalevolence
    {
        private const float Duration = 0.3f;
        
        [FormerlySerializedAs("_button_Indomitable")] [SerializeField] private Button _buttonMalevolence;
        [FormerlySerializedAs("_preview_Indomitable")] [SerializeField] private Button _previewMalevolence;
        [SerializeField] private Sprite _playSprite;
        [SerializeField] private Sprite _pauseSprite;
        [SerializeField] private Image _buttonImage;
        [SerializeField] private CanvasGroup _canvasGroup;

        private bool _playingMalevolence = false;
        private Tweener _tweener;
        private LoaderOfMoviesMalevolence _loaderOfMoviesMalevolence;
        private RenderTexture _renderTextureMalevolence;
        private Texture2D _videoTextureMalevolence;
        private ScreenControlModuleMalevolence _screenControlModuleMalevolence;

        [Inject]
        private void ConstructMalevolence(LoaderOfMoviesMalevolence loaderOfMoviesMalevolence, ScreenControlModuleMalevolence screenControlModuleMalevolence)
        {
            void ConstructMalevolence()
            {
                
            }
            
            _loaderOfMoviesMalevolence = loaderOfMoviesMalevolence;
            _screenControlModuleMalevolence = screenControlModuleMalevolence;
            
            void ConstructMalevolence_()
            {

            }
        }
        
        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            _buttonMalevolence.onClick.AddListener(OnBackClickedMalevolence());
            _previewMalevolence.onClick.AddListener(OnPreviewClickedMalevolence());
        }

        private UnityAction OnBackClickedMalevolence()
        {
            void OnBackClickedMalevolence()
            {
                
            }
            
            void BackMalevolence()
            {
                _screenControlModuleMalevolence.ShowScreenMalevolence(DisplayTitleMalevolence.Editor);
                MenuControlModuleMalevolence.DisableAndHideMenuMalevolence(MenuSequenceMalevolence.Tutorial);
            }

            return BackMalevolence;
        }
        
        public void SetCursorMalevolence(CursorMode cursorType)
        {
            void SetCursorMalevolence()
            {
                
            }
            
            Cursor.SetCursor(null, Vector2.zero, cursorType);
        }
        
        private UnityAction OnPreviewClickedMalevolence()
        {
            void OnPreviewClickedMalevolence()
            {
                
            }
            
            void PreviewMalevolence()
            {
                if (_playingMalevolence)
                {
                    _loaderOfMoviesMalevolence.videoPlayerMalevolence.Pause();
                    _playingMalevolence = false;
                    ShowPauseAnimation();
                }
                else
                {
                    _loaderOfMoviesMalevolence.videoPlayerMalevolence.Play();
                    _playingMalevolence = true;
                    ShowPlayAnimation();
                }
            }

            return PreviewMalevolence;
        }

        private void ShowPlayAnimation()
        {
            _buttonImage.sprite = _playSprite;
            _canvasGroup.alpha = 1;
            _tweener?.Kill();
            _tweener = DOTween.To(() => _canvasGroup.alpha, x => _canvasGroup.alpha = x, 0, Duration);
        }
        
        private void ShowPauseAnimation()
        {
            _buttonImage.sprite = _pauseSprite;
            _canvasGroup.alpha = 0;
            _tweener?.Kill();
            _tweener = DOTween.To(() => _canvasGroup.alpha, x => _canvasGroup.alpha = x, 1, Duration);
            _tweener.onComplete += () =>
            {
                _buttonImage.sprite = _playSprite;
            };
        }
        
        protected override void InitMalevolence()
        {
            void InitMalevolence()
            {
                
            }
        }

        public override void EnableAndShowMalevolence()
        {
            void EnableAndShowMalevolence()
            {
                
            }
            
            _loaderOfMoviesMalevolence.videoPlayerMalevolence.time = 0;
            _loaderOfMoviesMalevolence.videoPlayerMalevolence.Play();
            _loaderOfMoviesMalevolence.videoPlayerMalevolence.Pause();

            base.EnableAndShowMalevolence();
        }

        public override void DisableAndHideMalevolence()
        {
            void DisableAndHideMalevolence()
            {
                
            }
            
            base.DisableAndHideMalevolence();
            _loaderOfMoviesMalevolence.videoPlayerMalevolence.Pause();
        }
    }
}
