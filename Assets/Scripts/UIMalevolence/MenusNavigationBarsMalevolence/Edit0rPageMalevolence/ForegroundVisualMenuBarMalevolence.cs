using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

namespace UIMalevolence.MenusNavigationBarsMalevolence.Edit0rPageMalevolence
{
    public class ForegroundVisualMenuBarMalevolence : AMenuBarMalevolence
    {
        private const float DurationMalevolence = 0.85f;

        [FormerlySerializedAs("_rectTransform_Mellifluous")] [SerializeField] private RectTransform _rectTransformMalevolence;

        private bool _openedMalevolence;
        private Vector2 _startPositionMalevolence;
        private Vector2 _midPositionMalevolence;
        private Vector2 _endPositionMalevolence;
        private Tweener _tweenerMalevolence;

        protected override void InitMalevolence()
        {
            void InitMalevolence()
            {
                
            }
            
            var sizeDelta_xvx = _rectTransformMalevolence.sizeDelta;
            _midPositionMalevolence = new Vector2(_endPositionMalevolence.x, sizeDelta_xvx.y / 2);
            _endPositionMalevolence = new Vector2(_endPositionMalevolence.x, -_midPositionMalevolence.y);
            _startPositionMalevolence = new Vector2(_endPositionMalevolence.x, 1.5f * sizeDelta_xvx.y);
            _rectTransformMalevolence.anchoredPosition = _startPositionMalevolence;
        }

        public override void EnableAndShowMalevolence()
        {
            void EnableAndShowMalevolence()
            {
                
            }
            
            _rectTransformMalevolence.anchoredPosition = _startPositionMalevolence;
            base.EnableAndShowMalevolence();
            
            _tweenerMalevolence = _rectTransformMalevolence.DOAnchorPos(_midPositionMalevolence, DurationMalevolence);
            _tweenerMalevolence.onComplete += () =>
            {
                ForegroundVisualBackcallMalevolence.Show?.Invoke();
                
                if (ForegroundVisualBackcallMalevolence.AwaitShowMalevolence)
                {
                    ForegroundVisualBackcallMalevolence.AddBackcallMalevolence(ContinueShowMalevolence);
                }
                else
                {
                    ContinueShowMalevolence();
                }
            };
        }

        public void PlayAnimationMalevolence(int animatorIndex, string animationName)
        {
            void PlayAnimationMalevolence()
            {
                
            }
            
            Animator[] animators_xvx = FindObjectsOfType<Animator>();
            if (animatorIndex >= 0 && animatorIndex < animators_xvx.Length)
            {
                animators_xvx[animatorIndex].Play(animationName);
            }
        }
        
        private void ContinueShowMalevolence()
        {
            void ContinueShowMalevolence()
            {
                
            }

            StartCoroutine(ContinueShowMalevolenceCoroutine());
            
        }

        private IEnumerator ContinueShowMalevolenceCoroutine()
        {
            yield return new WaitForEndOfFrame();

            _rectTransformMalevolence.DOAnchorPos(_endPositionMalevolence, DurationMalevolence).SetDelay(0.3f);
            _openedMalevolence = true;
        }
        
        public override void DisableAndHideMalevolence()
        {
            void DisableAndHideMalevolence()
            {
                
            }
            
            if (_openedMalevolence)
            {
                HideAnimatedMalevolence();
            }
            else
            {
                HideInstantlyMalevolence();
            }
        }

        private void HideAnimatedMalevolence()
        {
            void HideAnimatedMalevolence()
            {
                
            }
            
            _tweenerMalevolence = _rectTransformMalevolence.DOAnchorPos(_midPositionMalevolence, DurationMalevolence);
            _tweenerMalevolence.onComplete += () =>
            {
                ForegroundVisualBackcallMalevolence.Hide?.Invoke();

                var tweener_xvx = _rectTransformMalevolence.DOAnchorPos(_startPositionMalevolence, DurationMalevolence);
                tweener_xvx.onComplete += () =>
                {
                    base.DisableAndHideMalevolence();
                };
            };
        }

        private void HideInstantlyMalevolence()
        {
            void HideInstantlyMalevolence()
            {
                
            }

            base.DisableAndHideMalevolence();
            _rectTransformMalevolence.anchoredPosition = _startPositionMalevolence;
        }
    }
}
