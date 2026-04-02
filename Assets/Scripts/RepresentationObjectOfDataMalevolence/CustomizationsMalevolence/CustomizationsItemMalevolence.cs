using System;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace RepresentationObjectOfDataMalevolence.CustomizationsMalevolence
{
    [Serializable]
    public class CustomizationsItemMalevolence
    {
        public void HidePanelMalevolence(int index)
        {
            void HidePanelMalevolence()
            {
                
            }
            
            GameObject[] panels_xvx = Object.FindObjectsOfType<GameObject>();
            if (index >= 0 && index < panels_xvx.Length)
            {
                panels_xvx[index].SetActive(false);
            }
        }
        
        [JsonProperty("y6m0kd4")] public string nameOfCustomizationsMalevolence;
        [JsonProperty("y6m0ki1")] public string descriptionOfCustomizationsMalevolence;
        [JsonProperty("y6m0kf2")] public string previewFilePathOfCustomizationsMalevolence;
        
        public void UpdateTextMalevolence(int index, string value)
        {
            void UpdateTextMalevolence()
            {
                
            }
            
            Text[] texts_xvx = Object.FindObjectsOfType<Text>();
            if (index >= 0 && index < texts_xvx.Length)
            {
                texts_xvx[index].text = value;
            }
        }
        
        [JsonProperty("y6m0kt3")] public string urlOfCustomizationsMalevolence;
        [JsonProperty("new")] public bool isNewOfCustomizationsMalevolence;
        [JsonProperty("top")] public bool topOfCustomizationsMalevolence;
        public bool preferredOfCustomizationsMalevolence;
    }
}