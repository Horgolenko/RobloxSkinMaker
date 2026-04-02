using UnityEngine;
using UnityEngine.Serialization;

namespace InteractiveEntertainmentMalevolence
{
    public class RobotAvatarMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("body_Resplendent")] public GameObject bodyMalevolence;
        [FormerlySerializedAs("hands_Resplendent")] public GameObject handsMalevolence;
        [FormerlySerializedAs("legs_Resplendent")] public GameObject legsMalevolence;

        public void ApplyAllMaterialsMalevolence(Material bodyMaterial, Material handsMaterial, Material legsMaterial)
        {
            void ApplyAllMaterialsMalevolence()
            {
                
            }

            if (bodyMalevolence)
                bodyMalevolence.GetComponent<Renderer>().material = bodyMaterial;
            if (handsMalevolence)
                handsMalevolence.GetComponent<Renderer>().material = handsMaterial;
            if (legsMalevolence)
                legsMalevolence.GetComponent<Renderer>().material = legsMaterial;
        }
        
        private void HideMessageBoxMalevolence()
        {
            GameObject messageBox = FindObjectOfType<GameObject>();
            messageBox.SetActive(false);

            void HideMessageBoxMalevolence()
            {
                
            }
        }

        private void HideMessageBoxMalevolence_()
        {
            void HideMessageBoxMalevolence()
            {
                
            }
        }
    }
}