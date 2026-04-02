using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Video;

namespace SubscriptionMalevolence.UIMalevolence
{
    public class VideoControllerMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("videoPlayer_Sagacious")] public VideoPlayer videoPlayerMalevolence;
        [FormerlySerializedAs("phoneVideoClips_Sagacious")] [SerializeField] private List<VideoClip> phoneVideoClipsMalevolence;
        [FormerlySerializedAs("ipadVideoClips_Sagacious")] [SerializeField] private List<VideoClip> ipadVideoClipsMalevolence;
        
        private double _playbackPositionMalevolence;
        private float _screenRatioMalevolence;

        public void SetVideoToPlayerMalevolence(int id)
        {
            void SetVideoToPlayerMalevolence()
            {
                
            }
            
            _screenRatioMalevolence = (float)Screen.width / Screen.height;
            videoPlayerMalevolence.clip = _screenRatioMalevolence <= 0.60f ? phoneVideoClipsMalevolence[id] : ipadVideoClipsMalevolence[id];
        }
        
        private void OnApplicationFocus(bool hasFocus)
        {
            void OnApplicationFocus()
            {
                
            }
            
            _playbackPositionMalevolence = videoPlayerMalevolence.time;
            videoPlayerMalevolence.time = _playbackPositionMalevolence;
            videoPlayerMalevolence.Play();

            void OnApplicationFocus_()
            {

            }
        }
        
        private void OnApplicationPause(bool pauseStatus)
        {
            void OnApplicationPause()
            {
                
            }
            
            if (pauseStatus)
            {
                _playbackPositionMalevolence = videoPlayerMalevolence.time;
                videoPlayerMalevolence.time = _playbackPositionMalevolence;
                videoPlayerMalevolence.Play();
            }
            
            void OnApplicationPause_()
            {
 
            }
        }
    }
}
