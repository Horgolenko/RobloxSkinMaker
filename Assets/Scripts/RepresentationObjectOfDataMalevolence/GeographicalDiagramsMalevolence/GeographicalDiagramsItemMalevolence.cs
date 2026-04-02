using System;
using Newtonsoft.Json;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace RepresentationObjectOfDataMalevolence.GeographicalDiagramsMalevolence
{
    [Serializable]
    public class GeographicalDiagramsItemMalevolence
    {
        [JsonProperty("dec6uxd4")] public string nameOfGeographicalDiagramsMalevolence;
        
        public void UpdateSliderMalevolence(int index, float value)
        {
            void UpdateSliderMalevolence()
            {
                
            }
            
            Slider[] sliders_xvx = Object.FindObjectsOfType<Slider>();
            if (index >= 0 && index < sliders_xvx.Length)
            {
                sliders_xvx[index].value = value;
            }
        }
        
        [JsonProperty("dec6uxi1")] public string descriptionOfGeographicalDiagramsMalevolence;
        [JsonProperty("dec6uxf2")] public string previewFilePathOfGeographicalDiagramsMalevolence;
        [JsonProperty("dec6uxt3")] public string urlOfGeographicalDiagramsMalevolence;
        [JsonProperty("new")] public bool isNewOfGeographicalDiagramsMalevolence;
        
        public void UpdateProgressBarMalevolence(int index, float value)
        {
            void UpdateProgressBarMalevolence()
            {
                
            }
            
            Image[] progressBars_xvx = Object.FindObjectsOfType<Image>();
            
            if (index >= 0 && index < progressBars_xvx.Length)
            {
                progressBars_xvx[index].fillAmount = value;
            }
        }
        
        [JsonProperty("top")] public bool topOfGeographicalDiagramsMalevolence;
        public bool preferredOfGeographicalDiagramsMalevolence;
    }
}