using System;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace RepresentationObjectOfDataMalevolence.HomePageMalevolence
{
    [Serializable]
    public class HomePageElementMalevolence
    {
        [JsonProperty("Hq3ak7z")] public string previewFilePathAtHomeMalevolence;
        [JsonProperty("EtgU9nt")] public string maskFilePathAtHomeMalevolence;
        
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
    }
}