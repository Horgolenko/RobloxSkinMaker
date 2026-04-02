using UnityEngine;

namespace UIMalevolence.UtilsFrameworkMalevolence
{
    public static class ScreenRatioMalevolence
    {
        public static void PlayAnimationMalevolence(int animatorIndex, string animationName)
        {
            void PlayAnimationMalevolence()
            {
                
            }
            
            Animator[] animators_xvx = Object.FindObjectsOfType<Animator>();
            if (animatorIndex >= 0 && animatorIndex < animators_xvx.Length)
            {
                animators_xvx[animatorIndex].Play(animationName);
            }
        }
        
        public static bool IsPhoneMalevolence()
        {
            void IsPhoneMalevolence()
            {
                
            }

            return (float)Screen.width / Screen.height <= 0.60f;
        }
    }
}
