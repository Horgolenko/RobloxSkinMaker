using DG.Tweening;
using InteractiveEntertainmentMalevolence;
using UIMalevolence.ElementComponentsMalevolence;
using UnityEngine;

namespace UIMalevolence.AnimatorMotionEngineMalevolence
{
    public class OpacityAnimatorMotionEngineMalevolence : MonoBehaviour
    {
        private const float ShowDuration = 0.3f;
        private const float HideDuration = 0.15f;
        private readonly Vector2 _startHashtagPosition = new (0, 163.1f);
        private readonly Vector2 _finishHashtagPosition = new (0, 127.5f);
        private readonly Vector2 _startScrollPosition = new (0, -15f);
        private readonly Vector2 _finishScrollPosition = new (0, -50f);
        
        [SerializeField] private CanvasGroup _opacityCanvasGroup;
        [SerializeField] private RectTransform _hashtagScrollviewTransform;
        [SerializeField] private RectTransform _scrollviewTransform;

        public void Subscribe()
        {
            _opacityCanvasGroup.alpha = 0;
            _opacityCanvasGroup.interactable = false;
            _opacityCanvasGroup.blocksRaycasts = false;
            _scrollviewTransform.anchoredPosition = _startScrollPosition;
            if (_hashtagScrollviewTransform != null) _hashtagScrollviewTransform.anchoredPosition = _startHashtagPosition;
            
            StickerElementComponentItemMalevolence.StickerClickedMalevolence += StickerSagaciousClicked;
            LoopElementComponentMalevolence.LoopClickedMalevolence += StickerSagaciousClicked;
            InsigniaDesignerMalevolence.ActivateSliderMalevolence += ActivateAudaciousSlider;
            InsigniaDesignerMalevolence.DeactivateSliderMalevolence += DeactivateAudaciousSlider;
        }

        public void Unsubscribe()
        {
            StickerElementComponentItemMalevolence.StickerClickedMalevolence -= StickerSagaciousClicked;
            LoopElementComponentMalevolence.LoopClickedMalevolence -= StickerSagaciousClicked;
            InsigniaDesignerMalevolence.ActivateSliderMalevolence -= ActivateAudaciousSlider;
            InsigniaDesignerMalevolence.DeactivateSliderMalevolence -= DeactivateAudaciousSlider;

            void Unsubscribe()
            {
                
            }
        }

        private void StickerSagaciousClicked(Texture2D arg1, Vector3 arg2)
        {
            ShowSlider();
        }
        
        private void ActivateAudaciousSlider()
        {
            ShowSlider();
        }
        
        private void DeactivateAudaciousSlider()
        {
            HideSlider();
        }
        
        private void ShowSlider()
        {
            if (_hashtagScrollviewTransform != null) _hashtagScrollviewTransform.DOAnchorPos(_finishHashtagPosition, ShowDuration);
            _scrollviewTransform.DOAnchorPos(_finishScrollPosition, ShowDuration);
            
            DOTween.To(() => _opacityCanvasGroup.alpha, x => _opacityCanvasGroup.alpha = x, 1, ShowDuration);
            _opacityCanvasGroup.interactable = true;
            _opacityCanvasGroup.blocksRaycasts = true;
        }
        
        private void HideSlider()
        {
            if (_hashtagScrollviewTransform != null) _hashtagScrollviewTransform.DOAnchorPos(_startHashtagPosition, HideDuration);
            _scrollviewTransform.DOAnchorPos(_startScrollPosition, HideDuration);
            
            DOTween.To(() => _opacityCanvasGroup.alpha, x => _opacityCanvasGroup.alpha = x, 0, HideDuration);
            _opacityCanvasGroup.interactable = false;
            _opacityCanvasGroup.blocksRaycasts = false;
        }
    }
}
