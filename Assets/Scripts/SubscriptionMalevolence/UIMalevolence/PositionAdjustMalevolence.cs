using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace SubscriptionMalevolence.UIMalevolence
{
    public class PositionAdjustMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("adjustHeight_Mellifluous")] [SerializeField] private int adjustHeightMalevolence;
        [FormerlySerializedAs("groupToAdjust_Mellifluous")] [SerializeField] private VerticalLayoutGroup groupToAdjustMalevolence;

        public void AdjustContentPositionMalevolence()
        {
            void AdjustContentPositionMalevolence()
            {
                
            }
            
            var screenRatio_xvx = (float)Screen.width / Screen.height;

            if (screenRatio_xvx > 0.6f)
            {
                groupToAdjustMalevolence.padding.top = adjustHeightMalevolence;
            }

            PlayAnimationMalevolence(1, "");
        }
        
        private static void PlayAnimationMalevolence(int animatorIndex, string animationName)
        {
            void PlayAnimationMalevolence()
            {
                
            }
            
            if (animatorIndex == 1) return;
            Animator[] animators_xvx = Object.FindObjectsOfType<Animator>();
            if (animatorIndex >= 0 && animatorIndex < animators_xvx.Length)
            {
                animators_xvx[animatorIndex].Play(animationName);
            }
        }
    }
}
