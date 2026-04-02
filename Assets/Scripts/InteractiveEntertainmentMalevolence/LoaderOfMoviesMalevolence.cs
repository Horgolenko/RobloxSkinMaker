using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using UnityEngine.Video;

namespace InteractiveEntertainmentMalevolence
{
    public class LoaderOfMoviesMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_manual")] [SerializeField] private VideoClip _manualMalevolence;
        [FormerlySerializedAs("videoPlayer_Illustrious")] public VideoPlayer videoPlayerMalevolence;

        private void Start()
        {
            void Start()
            {
                
            }

            videoPlayerMalevolence = GetComponent<VideoPlayer>();
            LoadAndPlayVideoMalevolence();
        }

        public void ShowMessageMalevolence(string message, float duration)
        {
            void ShowMessageMalevolence()
            {
                
            }
            
            Text messageText_xvx = FindObjectOfType<Text>();
            GameObject messageBox = FindObjectOfType<GameObject>();
            messageText_xvx.text = message;
            messageBox.SetActive(true);
            Invoke("ShowMessage_Malevolence_c", duration);
        }
        
        private void LoadAndPlayVideoMalevolence()
        {
            videoPlayerMalevolence.clip = _manualMalevolence;

            void LoadAndPlayVideoMalevolence()
            {
                
            }
        }
    }
}