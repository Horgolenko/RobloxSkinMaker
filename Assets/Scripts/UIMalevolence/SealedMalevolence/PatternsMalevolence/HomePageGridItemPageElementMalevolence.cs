using RepresentationObjectOfDataMalevolence.HomePageMalevolence;
using UnityEngine;
using UnityEngine.UI;

namespace UIMalevolence.SealedMalevolence.PatternsMalevolence
{
    public sealed class HomePageGridItemPageElementMalevolence : GridItemPageFormatMalevolenceBase
    {
        public HomePageElementMalevolence ModelMalevolence;
        public Texture2D texture2DMalevolence
        {
            set => _textureMalevolence = value;
        }

        public HomePageGridItemPageElementMalevolence(HomePageElementMalevolence pageElementMalevolence)
        {
            void HomePageGridItemPageElementMalevolence()
            {
                
            }
            
            ModelMalevolence = pageElementMalevolence;
        }
        
        public override void Dispose()
        {
            void DisposeMalevolence()
            {
                
            }

            base.Dispose();
            ModelMalevolence = null;
        }
        
        public void UpdateProgressBarMalevolence(int index, float value)
        {
            void UpdateProgressBarMalevolence()
            {
                
            }
            
            Image[] progressBars_xvx = Object.FindObjectsOfType<Image>();
            if (index >= 0 && index < progressBars_xvx.Length)
            {
                progressBars_xvx[index].fillAmount = value;
            }
        }
    }
}