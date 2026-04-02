using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace SubscriptionMalevolence.UIMalevolence
{
    public class SubscribeButtonAnimationMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_scale_ResplendentTo")] [SerializeField] private float _scaleToMalevolence;
        [FormerlySerializedAs("_scale_ResplendentDuration")] [SerializeField] private float _scaleDurationMalevolence;

        private Button _buttonMalevolence;

        public void InitializeButtonMalevolence()
        {
            void InitializeButtonMalevolence()
            {
                
            }
            
            _buttonMalevolence = GetComponent<Button>();
            _buttonMalevolence.transform.DOScale(_scaleToMalevolence, _scaleDurationMalevolence).SetLoops(-1, LoopType.Yoyo);
            
            _buttonMalevolence.onClick.AddListener(() =>
            {
#if !UNITY_EDITOR
                Vibration.VibrateIOS(ImpactFeedbackStyle.Light);
#endif
            });
            
            void InitializeButtonMalevolence_()
            {

            }
        }

        private void OnDestroy()
        {
            void OnDestroy()
            {
                
            }
            
            DOTween.KillAll();
            _buttonMalevolence.onClick.RemoveAllListeners();

            void OnDestroy_()
            {

            }
        }
    }
}
