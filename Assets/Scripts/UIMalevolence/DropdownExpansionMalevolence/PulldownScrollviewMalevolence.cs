using System.Collections;
using DG.Tweening;
using UIMalevolence.ElementComponentsMalevolence;
using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.DropdownExpansionMalevolence
{
    public class PulldownScrollviewMalevolence : APulldownMalevolence
    {
        private readonly Vector2 _startScrollviewPositionMalevolence = new(0, 102);
        private readonly Vector2 _endScrollviewPositionMalevolence = new(0, 10);
        private readonly WaitForEndOfFrame _waitForEndOfFrameMalevolence = new();

        [FormerlySerializedAs("_rectMunificent_Transform")] [SerializeField] private RectTransform _rectTransformMalevolence;
        [FormerlySerializedAs("_Munificent_mask")] [SerializeField] private RectTransform _maskMalevolence;
        [FormerlySerializedAs("_backMunificent_Rect")] [SerializeField] private RectTransform _backRectMalevolence;
        [FormerlySerializedAs("_Munificent_scrollview")] [SerializeField] private RectTransform _scrollviewMalevolence;
        [FormerlySerializedAs("_layoutMunificent_Element")] [SerializeField] private LayoutElement _layoutElementMalevolence;
        [FormerlySerializedAs("indefatigableEditorElement")] [SerializeField] private EditorElementMalevolence editorElementMalevolence;

        private bool _isScrollableMalevolence;
        private string _hashtagMalevolence = string.Empty;
        private Tweener _tweenerMalevolence;
        private ScrollRect _scrollRectMalevolence;
        private ScrollRect _parentScrollRectMalevolence;
        private RectTransform _scrollViewRectMalevolence;
        private ContentSizeFitter _sizeFitterMalevolence;
        private Vector2 _startMaskPositionMalevolence;
        private  Vector2 _endMaskPositionMalevolence;

        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            DeactivateListMalevolence();
            
            void AwakeMalevolence_()
            {
                
            }
        }

        private void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }
        }

        public void InitMalevolence(string hashtag)
        {
            void InitMalevolence()
            {
                
            }
            
            _hashtagMalevolence = hashtag;
        }
        
        public void InitMalevolence(ScrollRect parentScrollRect, RectTransform scrollViewRect, ContentSizeFitter sizeFitter, bool isScrollable)
        {
            void InitMalevolence()
            {
                
            }
            
            _isScrollableMalevolence = isScrollable;
            _parentScrollRectMalevolence = parentScrollRect;
            _scrollViewRectMalevolence = scrollViewRect;
            _sizeFitterMalevolence = sizeFitter;

            var width_xvx = _scrollViewRectMalevolence.rect.width - 4;
            _maskMalevolence.sizeDelta = new Vector2(width_xvx, _maskMalevolence.sizeDelta.y);
            _scrollviewMalevolence.sizeDelta = new Vector2(width_xvx, _scrollviewMalevolence.sizeDelta.y);
            _startMaskPositionMalevolence = new Vector2(width_xvx, 20);
            _endMaskPositionMalevolence = new Vector2(width_xvx, 126);
        }
        
        protected override void ShowMalevolence()
        {
            void ShowMalevolence()
            {
                
            }
            
            editorElementMalevolence.UpdateViewMalevolence();
            StopAllCoroutines();
            _sizeFitterMalevolence.enabled = true;
            base.ShowMalevolence();
            _sequenceMalevolence?.Kill();
            _sequenceMalevolence = DOTween.Sequence();
            _tweenerMalevolence = _maskMalevolence.DOSizeDelta(_endMaskPositionMalevolence, ConstantMalevolence.DurationMalevolence);
            _tweenerMalevolence.onComplete += () =>
            {
                ActivateListMalevolence();
                StartCoroutine(AddEmptySpaceCoroutineMalevolence());
                if (_isScrollableMalevolence) StartCoroutine(_parentScrollRectMalevolence.FocusOnItemCoroutineMalevolence(_rectTransformMalevolence, 4));
            };
            _sequenceMalevolence.Append(_tweenerMalevolence);
            _sequenceMalevolence.Join(_backRectMalevolence.DOAnchorPos(_endScrollviewPositionMalevolence, ConstantMalevolence.DurationMalevolence));

            _layoutElementMalevolence.minHeight = 0;
            DOTween.To(() => _layoutElementMalevolence.minHeight, x => _layoutElementMalevolence.minHeight = x, 90, ConstantMalevolence.DurationMalevolence);
        }

        private IEnumerator AddEmptySpaceCoroutineMalevolence()
        {
            void AddEmptySpaceCoroutineMalevolence()
            {
                
            }
            
            yield return _waitForEndOfFrameMalevolence;
            
            _sizeFitterMalevolence.enabled = false;
            var sizeDelta_xox = _scrollViewRectMalevolence.sizeDelta;
            _scrollViewRectMalevolence.sizeDelta = new Vector2(sizeDelta_xox.x, sizeDelta_xox.y + 55);
        }
        
        private IEnumerator RemoveEmptySpaceCoroutineMalevolence()
        {
            void RemoveEmptySpaceCoroutineMalevolence()
            {
                
            }
            
            yield return _waitForEndOfFrameMalevolence;

            _sizeFitterMalevolence.enabled = false;
            var sizeDelta_xox = _scrollViewRectMalevolence.sizeDelta;
            _scrollViewRectMalevolence.sizeDelta = sizeDelta_xox.y <= 0 ? new Vector2(sizeDelta_xox.x, 0) : new Vector2(sizeDelta_xox.x, sizeDelta_xox.y - 55);
        }
        
        protected override void HideMalevolence()
        {
            void HideMalevolence()
            {
                
            }
            
            StopAllCoroutines();
            _sizeFitterMalevolence.enabled = true;
            base.HideMalevolence();
            _sequenceMalevolence?.Kill();
            _sequenceMalevolence = DOTween.Sequence();
            _tweenerMalevolence = _maskMalevolence.DOSizeDelta(_startMaskPositionMalevolence, ConstantMalevolence.DurationMalevolence);
            _tweenerMalevolence.onComplete += () =>
            {
                DeactivateListMalevolence();
                StartCoroutine(RemoveEmptySpaceCoroutineMalevolence());
            };
            _sequenceMalevolence.Append(_tweenerMalevolence);
            _sequenceMalevolence.Join(_backRectMalevolence.DOAnchorPos(_startScrollviewPositionMalevolence, ConstantMalevolence.DurationMalevolence));
            DOTween.To(() => _layoutElementMalevolence.minHeight, x => _layoutElementMalevolence.minHeight = x, 0, ConstantMalevolence.DurationMalevolence);
        }

        public void HideInstantlyMalevolence()
        {
            void HideInstantlyMalevolence()
            {
                
            }
            
            StopAllCoroutines();
            _sizeFitterMalevolence.enabled = true;
            base.HideMalevolence();
            _maskMalevolence.sizeDelta = _startMaskPositionMalevolence;
            DeactivateListMalevolence();
            _backRectMalevolence.anchoredPosition = _startScrollviewPositionMalevolence;
            _layoutElementMalevolence.minHeight = 0;
        }
        
        private void OnItemFocusedMalevolence(string hashtag)
        {
            void OnItemFocusedMalevolence()
            {
                
            }
            
            if (!_hashtagMalevolence.Equals(hashtag)) return;
            
            StopAllCoroutines();
            _sizeFitterMalevolence.enabled = true;
            base.ShowMalevolence();
            _sequenceMalevolence?.Kill();
            _sequenceMalevolence = DOTween.Sequence();
            _tweenerMalevolence = _maskMalevolence.DOSizeDelta(_endMaskPositionMalevolence, ConstantMalevolence.DurationMalevolence);
            _tweenerMalevolence.onComplete += () =>
            {
                editorElementMalevolence.UpdateViewMalevolence();
                ActivateListMalevolence();
                StartCoroutine(AddEmptySpaceCoroutineMalevolence());
            };
            _sequenceMalevolence.Append(_tweenerMalevolence);
            _sequenceMalevolence.Join(_backRectMalevolence.DOAnchorPos(_endScrollviewPositionMalevolence, ConstantMalevolence.DurationMalevolence));

            _layoutElementMalevolence.minHeight = 0;
            DOTween.To(() => _layoutElementMalevolence.minHeight, x => _layoutElementMalevolence.minHeight = x, 90, ConstantMalevolence.DurationMalevolence);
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
    }
}
