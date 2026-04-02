using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Video;

namespace SubscriptionMalevolence.UIMalevolence
{
    public class VideoResolutionCheckMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("Tenacious_videoPlayer")] [SerializeField] private VideoPlayer videoPlayerMalevolence;
        [FormerlySerializedAs("Tenacious_iphoneVideo")] [SerializeField] private VideoClip iphoneVideoMalevolence;
        [FormerlySerializedAs("Tenacious_ipadVideo")] [SerializeField] private VideoClip ipadVideoMalevolence;
    
        private void Start()
        {
            void StartMalevolence()
            {
                
            }
            

            var screenRatio_xvx = (float)Screen.width / Screen.height;
            videoPlayerMalevolence.clip = screenRatio_xvx <= 0.60f ? iphoneVideoMalevolence : ipadVideoMalevolence;

            void StartMalevolence_()
            {

            }
        }
    }
}
