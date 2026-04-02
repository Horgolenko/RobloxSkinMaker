using DG.Tweening;
using TMPro;
using UIMalevolence.AnimatorMotionEngineMalevolence;
using UIMalevolence.ElementComponentsMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.MenusNavigationBarsMalevolence.PresentationMalevolence
{
    public abstract class ACustomizationDiagramsViewMalevolence : MonoBehaviour
    {
        private const float ShowDurationMalevolence = 0.25f;
        private const float HideDurationMalevolence = 0.25f;

        [FormerlySerializedAs("_likeSprite_Tenacious")] [SerializeField] protected Sprite _likeSpriteMalevolence;
        [FormerlySerializedAs("_dislikeSprite_Tenacious")] [SerializeField] protected Sprite _dislikeSpriteMalevolence;
        [FormerlySerializedAs("_background_Tenacious")] [SerializeField] protected GameObject _backgroundMalevolence;
        [FormerlySerializedAs("_rectTransform_Tenacious")] [SerializeField] protected RectTransform _rectTransformMalevolence;
        [FormerlySerializedAs("_backButton_Tenacious")] [SerializeField] protected Button _backButtonMalevolence;
        [FormerlySerializedAs("_image_Tenacious")] [SerializeField] protected RawImage _imageMalevolence;
        [FormerlySerializedAs("_titleLabel_Tenacious")] [SerializeField] protected TextMeshProUGUI _titleLabelMalevolence;
        [FormerlySerializedAs("_infoLabel_Tenacious")] [SerializeField] protected TextMeshProUGUI _infoLabelMalevolence;
        [FormerlySerializedAs("_downloadButton_Tenacious")] [SerializeField] protected Button _downloadButtonMalevolence;
        [FormerlySerializedAs("_likeButton_Tenacious")] [SerializeField] protected Button _likeButtonMalevolence;
        [FormerlySerializedAs("_likeButtonImage_Tenacious")] [SerializeField] protected Image _likeButtonImageMalevolence;
        [FormerlySerializedAs("spinnerMalevolenceTenacious")] [SerializeField] protected SpinnerMalevolence _spinnerMalevolence;

        private Vector2 _startPositionMalevolence;
        private readonly Vector2 _endPositionMalevolence = Vector2.zero;

        protected virtual void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            _backButtonMalevolence.onClick.AddListener(OnBackClickedMalevolence());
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
        
        private void Start()
        {
            void StartMalevolence()
            {
                
            }
            
            _startPositionMalevolence = new Vector2(_rectTransformMalevolence.rect.width, 0);
            _rectTransformMalevolence.anchoredPosition = _startPositionMalevolence;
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

        protected void ShowMalevolence()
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
            
            AConfigurationDiagramsElementComponentMalevolence.SpriteLoadedMalevolence -= OnSpriteLoadedMalevolence;
            
            var tweener_xvx = _rectTransformMalevolence.DOAnchorPos(_startPositionMalevolence, HideDurationMalevolence);
            tweener_xvx.SetDelay(0.2f);
            tweener_xvx.onComplete += () =>
            {
                _backgroundMalevolence.SetActive(false);
                _imageMalevolence.texture = null;
            };
        }

        protected void OnSpriteLoadedMalevolence(string elementName, Texture2D texture)
        {
            void OnSpriteLoadedMalevolence()
            {
                
            }
            
            if (!_titleLabelMalevolence.text.Equals(elementName)) return;
            
            _spinnerMalevolence.FinishRotationMalevolence();
            _imageMalevolence.texture = texture;
        }
    }
}
