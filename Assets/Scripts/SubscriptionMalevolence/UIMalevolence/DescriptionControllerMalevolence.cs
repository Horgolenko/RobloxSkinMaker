using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

namespace SubscriptionMalevolence.UIMalevolence
{
    public class DescriptionControllerMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("rectDescription_Sagacious")] [SerializeField] private RectTransform rectDescriptionMalevolence;
        [FormerlySerializedAs("canvasGroup_Sagacious")] [SerializeField] private CanvasGroup canvasGroupMalevolence;

        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            DescriptionRectRecalculateMalevolence();
            canvasGroupMalevolence.DOFade(1, 0.1f);
            
            void AwakeMalevolence_()
            {
  
            }
        }

        private void DescriptionRectRecalculateMalevolence()
        {
            void DescriptionRectRecalculateMalevolence()
            {
                
            }
            
            rectDescriptionMalevolence.ForceUpdateRectTransforms();
            
            void DescriptionRectRecalculateMalevolence_()
            {

            }
        }
    }
}
