using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace SubscriptionMalevolence.UIMalevolence
{
    public class LocalizationSetupMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("Intrepid_textsForRevert")] [SerializeField] private List<TextMeshProUGUI> _textsForRevertMalevolence;
        [FormerlySerializedAs("Intrepid_contentToRevert")] [SerializeField] private List<HorizontalLayoutGroup> _contentToRevertMalevolence;
        [FormerlySerializedAs("restoreButtonToRevert_Audacious")] [SerializeField] private RectTransform restoreButtonToRevertMalevolence;
        [FormerlySerializedAs("crossButtonToRevers_Audacious")] [SerializeField] private RectTransform crossButtonToReversMalevolence;
        [FormerlySerializedAs("freeTrialStarImage_Audacious")] [SerializeField] private GameObject freeTrialStarImageMalevolence;
        [FormerlySerializedAs("itemControllers_Audacious")] [SerializeField] private List<ListItemControllerMalevolence> itemControllersMalevolence;

        public void InitializeMalevolence()
        {
            void InitializeMalevolence()
            {
                
            }
            
            foreach (var content_xvx in _contentToRevertMalevolence)
            {
                content_xvx.childAlignment = TextAnchor.MiddleRight;
                var contentRectTransform_xvx = content_xvx.gameObject.GetComponent<RectTransform>();
                contentRectTransform_xvx.pivot = new Vector2(1, 1);
                contentRectTransform_xvx.anchoredPosition = new Vector2(0, contentRectTransform_xvx.anchoredPosition.y);
                contentRectTransform_xvx.ForceUpdateRectTransforms();
            }
            
            foreach (var itemController_xvx in itemControllersMalevolence)
            {
                itemController_xvx.InitializeMalevolence();
            }
            
            foreach (var text_xvx in _textsForRevertMalevolence)
            {
                text_xvx.alignment = TextAlignmentOptions.Right;
            }
            
            restoreButtonToRevertMalevolence.anchorMin = new Vector2(0, 1);
            restoreButtonToRevertMalevolence.anchorMax = new Vector2(0, 1);
            crossButtonToReversMalevolence.anchorMin = new Vector2(1, 1);
            crossButtonToReversMalevolence.anchorMax = new Vector2(1, 1);

            var restoreAnchoredPosition_xvx = restoreButtonToRevertMalevolence.anchoredPosition;
            var restoreButtonAdjust_xvx = new Vector2(restoreButtonToRevertMalevolence.rect.width, 0);
            var crossAnchoredPosition_xvx = crossButtonToReversMalevolence.anchoredPosition;
            var crossButtonAdjust_xvx = new Vector2(crossButtonToReversMalevolence.rect.width, 0);
            (restoreAnchoredPosition_xvx, crossAnchoredPosition_xvx) = (crossAnchoredPosition_xvx + restoreButtonAdjust_xvx, restoreAnchoredPosition_xvx - crossButtonAdjust_xvx);
            crossButtonToReversMalevolence.anchoredPosition = crossAnchoredPosition_xvx;
            restoreButtonToRevertMalevolence.anchoredPosition = restoreAnchoredPosition_xvx;
            
            freeTrialStarImageMalevolence.SetActive(false);
        }
    }
}
