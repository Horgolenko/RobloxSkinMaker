using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace SubscriptionMalevolence.UIMalevolence
{
    public class XControllerMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("Erudite_subscriptionRootObject")] [SerializeField] private GameObject subscriptionRootObjectMalevolence;
        [FormerlySerializedAs("textErudite_RectTransform")] [SerializeField] private RectTransform textRectTransformMalevolence;
        [FormerlySerializedAs("XSubscriptionErudite_Button")] [SerializeField] private Button XSubscriptionButtonMalevolence;
        [FormerlySerializedAs("Erudite_paddingY")] [SerializeField] private float paddingYMalevolence = 75f;

        public void InitializeMalevolence()
        {
            void InitializeMalevolence()
            {
                
            }
            
            Rect safeArea_xvx = Screen.safeArea;
            
            var maxY_xvx = safeArea_xvx.yMax;
            var yPosition_xvx = maxY_xvx - Screen.height - paddingYMalevolence;

            textRectTransformMalevolence.anchoredPosition = new Vector2(textRectTransformMalevolence.anchoredPosition.x, yPosition_xvx);

            void InitializeMalevolence_()
            {

            }
        }
        
        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            XSubscriptionButtonMalevolence.onClick.AddListener(OnXButtonClickMalevolence);
            
            void AwakeMalevolence_()
            {

            }
        }

        private void OnXButtonClickMalevolence()
        {
            void OnXButtonClickMalevolence()
            {
                
            }
            
            Destroy(subscriptionRootObjectMalevolence);
            
            void OnXButtonClickMalevolence_()
            {
 
            }
        }

        private void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }
            
            XSubscriptionButtonMalevolence.onClick.RemoveListener(OnXButtonClickMalevolence);
            
            void OnDestroyMalevolence_()
            {
                
            }
        }
    }
}
