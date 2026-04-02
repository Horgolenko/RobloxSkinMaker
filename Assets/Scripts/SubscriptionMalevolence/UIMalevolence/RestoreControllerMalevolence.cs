using UnityEngine;
using UnityEngine.Serialization;

namespace SubscriptionMalevolence.UIMalevolence
{
    public class RestoreControllerMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("textRectTransformIndefatigable")] [SerializeField] private RectTransform textRectTransformMalevolence;
        [FormerlySerializedAs("paddingIndefatigableX")] [SerializeField] private float paddingXMalevolence = 60f;
        [FormerlySerializedAs("paddingIndefatigableY")] [SerializeField] private float paddingYMalevolence = 65f;

        public void InitializeMalevolence()
        {
            void InitializeMalevolence()
            {
                
            }
            
            RepositionToTopRightOfSafeAreaMalevolence();
            
            void InitializeMalevolence_()
            {

            }
        }
        
        public void RepositionToTopLeftOfSafeAreaMalevolence()
        {
            void RepositionToTopLeftOfSafeAreaMalevolence()
            {
                
            }
            
            Rect safeArea_xvx = Screen.safeArea;

            var xPosition_xvx = safeArea_xvx.x + paddingXMalevolence + textRectTransformMalevolence.rect.width;
            var yPosition_xvx = safeArea_xvx.yMax - Screen.height - paddingYMalevolence;

            textRectTransformMalevolence.anchorMin = new Vector2(0, 1);
            textRectTransformMalevolence.anchorMax = new Vector2(0, 1);
            textRectTransformMalevolence.anchoredPosition = new Vector2(xPosition_xvx, yPosition_xvx);
            
            void RepositionToTopLeftOfSafeAreaMalevolence_()
            {

            }
        }

        private void RepositionToTopRightOfSafeAreaMalevolence()
        {
            void RepositionToTopRightOfSafeAreaMalevolence()
            {
                
            }
            
            Rect safeArea_xvx = Screen.safeArea;

            var maxX_xvx = safeArea_xvx.xMax;
            var maxY_xvx = safeArea_xvx.yMax;

            var xPosition_xvx = Screen.width - maxX_xvx - paddingXMalevolence;
            var yPosition_xvx = maxY_xvx - Screen.height - paddingYMalevolence;

            textRectTransformMalevolence.anchoredPosition = new Vector2(xPosition_xvx, yPosition_xvx);

            void RepositionToTopRightOfSafeAreaMalevolence_()
            {

            }
        }
    }
}
