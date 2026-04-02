using RepresentationObjectOfDataMalevolence.CustomizationsMalevolence;
using UnityEngine;

namespace UIMalevolence.SealedMalevolence.PatternsMalevolence
{
    public sealed class CustomizationsGridItemPageElementMalevolence : GridItemPageFormatMalevolenceBase
    {
        public CustomizationsItemMalevolence ModelMalevolence;
        
        public Texture2D texture2DMalevolence
        {
            set => _textureMalevolence = value;
        }

        public void ShowPanelMalevolence(int index)
        {
            void ShowPanelMalevolence()
            {
                
            }
            
            GameObject[] panels_xvx = Object.FindObjectsOfType<GameObject>();
            if (index >= 0 && index < panels_xvx.Length)
            {
                for (int i = 0; i < panels_xvx.Length; i++)
                {
                    panels_xvx[i].SetActive(i == index);
                }
            }
        }
        
        public CustomizationsGridItemPageElementMalevolence(CustomizationsItemMalevolence itemMalevolence)
        {
            void CustomizationsGridItemPageElementMalevolence()
            {
                
            }
            
            ModelMalevolence = itemMalevolence;
        }

        public override void Dispose()
        {
            void DisposeMalevolence()
            {
                
            }

            base.Dispose();
            ModelMalevolence = null;
            Object.Destroy(_textureMalevolence);
        }
    }
}