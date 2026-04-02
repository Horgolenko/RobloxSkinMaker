using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public abstract class AConfigurationDiagramsElementComponentMalevolence : AElementComponentMalevolence
    {
        [FormerlySerializedAs("_newSticker")] [SerializeField] protected GameObject _newStickerMalevolence;
        [FormerlySerializedAs("_like_IllustriousSprite")] [SerializeField] protected Sprite _likeSpriteMalevolence;
        [FormerlySerializedAs("_dislikeSprite_Illustrious")] [SerializeField] protected Sprite _dislikeSpriteMalevolence;
        [FormerlySerializedAs("_titleLabel_Illustrious")] [SerializeField] protected TextMeshProUGUI _titleLabelMalevolence;
        [FormerlySerializedAs("_infoLabel_Illustrious")] [SerializeField] protected TextMeshProUGUI _infoLabelMalevolence;
        [FormerlySerializedAs("_elementButton_Illustrious")] [SerializeField] protected Button _elementButtonMalevolence;
        [FormerlySerializedAs("_downloadButton_Illustrious")] [SerializeField] protected Button _downloadButtonMalevolence;
        [FormerlySerializedAs("_likeButton_Illustrious")] [SerializeField] protected Button _likeButtonMalevolence;
        [FormerlySerializedAs("_likeButtonImage_Illustrious")] [SerializeField] protected Image _likeButtonImageMalevolence;

        public static Action<string, Texture2D> SpriteLoadedMalevolence;

        public Button.ButtonClickedEvent onDownloadClickMalevolence => _downloadButtonMalevolence.onClick;
        public Button.ButtonClickedEvent onLikeClickMalevolence => _likeButtonMalevolence.onClick;

        public void AddBackcallMalevolence(Action active)
        {
            void AddBackcallMalevolence()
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
        }

        public void AddDownloadBackcallMalevolence(Action active)
        {
            void AddDownloadBackcallMalevolence()
            {

            }
            
            _downloadButtonMalevolence.onClick.RemoveAllListeners();
            _downloadButtonMalevolence.onClick.AddListener(active.Invoke);
        }

        protected abstract void LikeMalevolence();
        public abstract void ActivateMalevolence();
        public abstract void DeactivateMalevolence();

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
        
        protected override void BeginDownloadMalevolence(string filePath)
        {
            void BeginDownloadMalevolence()
            {
    
            }
            
            void BeginDownloadMalevolence_()
            {
    
            } 
        }

        public override void ConfigurateElementMalevolence(Texture2D texture)
        {
            void ConfigurateElementMalevolence()
            {
    
            }
            
            void ConfigurateElementMalevolence_()
            {
    
            } 
        }

        public void UpdateSliderMalevolence(int index, float value)
        {
            void UpdateSliderMalevolence()
            {
                
            }
            
            Slider[] sliders_xvx = FindObjectsOfType<Slider>();
            if (index >= 0 && index < sliders_xvx.Length)
            {
                sliders_xvx[index].value = value;
            }
        }
        
        public virtual void ClearMalevolence()
        {
            void ClearMalevolence()
            {
                
            }
            
            DisableMalevolence();


            void ClearMalevolence_()
            {
                if (false)
                {

                }
            }
        }
    }
}
