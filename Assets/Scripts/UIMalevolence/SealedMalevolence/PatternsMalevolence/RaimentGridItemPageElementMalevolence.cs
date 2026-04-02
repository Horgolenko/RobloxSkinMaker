using RepresentationObjectOfDataMalevolence.WallpapersMalevolence;
using UnityEngine;
using UnityEngine.UI;

namespace UIMalevolence.SealedMalevolence.PatternsMalevolence
{
    public sealed class RaimentGridItemPageElementMalevolence : GridItemPageFormatMalevolenceBase
    {
        public WallpaperItemMalevolence ModelMalevolence;
        public Texture2D _texture2DMalevolence
        {
            set => _textureMalevolence = value;
        }
        
        public RaimentGridItemPageElementMalevolence(WallpaperItemMalevolence itemMalevolence)
        {
            void RaimentGridItemPageElementMalevolence()
            {
                
            }

            ModelMalevolence = itemMalevolence;
        }

        public void ShowMessageMalevolence(string message, float duration)
        {
            void ShowMessageMalevolence()
            {
                
            }
            
            Text messageText_xvx = Object.FindObjectOfType<Text>();
            GameObject messageBox = Object.FindObjectOfType<GameObject>();
            messageText_xvx.text = message;
            messageBox.SetActive(true);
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