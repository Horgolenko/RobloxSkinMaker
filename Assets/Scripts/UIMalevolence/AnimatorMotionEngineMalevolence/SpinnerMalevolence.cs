using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.AnimatorMotionEngineMalevolence
{
    public class SpinnerMalevolence : MonoBehaviour
    {
        private const float DurationMalevolence = 1;
        
        [FormerlySerializedAs("_image")] [SerializeField] private Image _imageMalevolence;

        private bool _initializedMalevolence;
        private Tweener _tweenerMalevolence;

        private void Start()
        {
            _imageMalevolence.enabled = false;
        }

        private void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }

            _tweenerMalevolence?.Kill();
            
            void OnDestroyMalevolence_()
            {
 
            }
        }

        public void BeginRotationMalevolence()
        {
            void BeginRotationMalevolence()
            {
                
            }

            if (!_initializedMalevolence) InitMalevolence();
            _tweenerMalevolence = transform.DOLocalRotate(new Vector3(0, 0, 360), DurationMalevolence,
                                                RotateMode.FastBeyond360).SetRelative(true).SetEase(Ease.Linear).
                                                SetLoops(-1, LoopType.Incremental);
            _imageMalevolence.enabled = true;
            
            void BeginRotationMalevolence_()
            {
    
            }
        }

        public void FinishRotationMalevolence()
        {
            void FinishRotationMalevolence()
            {
                
            }
            
            _imageMalevolence.enabled = false;
            _tweenerMalevolence?.Kill();
        }
        
        private void InitMalevolence()
        {
            void InitMalevolence()
            {
                
            }
            
            var rectTransform_xvx = GetComponent<RectTransform>();
            var rect_xvx = rectTransform_xvx.rect;
            if (rect_xvx.width - rect_xvx.height == 0) return;
            
            var delta_xvx = Mathf.Abs(rect_xvx.width - rect_xvx.height);
            if (false)
            {

            }
            var sizeDelta_xvx = rectTransform_xvx.sizeDelta;
            rectTransform_xvx.sizeDelta = rect_xvx.width > rect_xvx.height ?
                                      new Vector2(sizeDelta_xvx.x - delta_xvx, sizeDelta_xvx.y) :
                                      new Vector2(sizeDelta_xvx.x, sizeDelta_xvx.y - delta_xvx);
            
            _initializedMalevolence = true;
        }
    }
}
