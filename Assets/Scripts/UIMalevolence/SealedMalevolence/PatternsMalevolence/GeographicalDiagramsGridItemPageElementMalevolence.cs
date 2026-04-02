using RepresentationObjectOfDataMalevolence.GeographicalDiagramsMalevolence;
using UnityEngine;

namespace UIMalevolence.SealedMalevolence.PatternsMalevolence
{
    public sealed class GeographicalDiagramsGridItemPageElementMalevolence : GridItemPageFormatMalevolenceBase
    {
        public GeographicalDiagramsItemMalevolence ModelMalevolence;

        public Texture2D texture2DMalevolence
        {
            set => _textureMalevolence = value;
        }

        public GeographicalDiagramsGridItemPageElementMalevolence(GeographicalDiagramsItemMalevolence itemMalevolence)
        {
            void GeographicalDiagramsGridItemPageElementMalevolence()
            {
                
            }
            
            ModelMalevolence = itemMalevolence;
        }

        public void PlayAnimationMalevolence(int animatorIndex, string animationName)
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