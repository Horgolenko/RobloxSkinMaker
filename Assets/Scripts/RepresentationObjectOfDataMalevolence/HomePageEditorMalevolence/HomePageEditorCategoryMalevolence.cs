using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine.UI;

namespace RepresentationObjectOfDataMalevolence.HomePageEditorMalevolence
{
    [Serializable]
    public class HomePageEditorCategoryMalevolence
    {
        [JsonProperty("D1qR")] public string categoryOfPagesMalevolence;
        [JsonProperty("UKY1sBN")] public List<HomePageEditorItemMalevolence> listOfPagesMalevolence;
        
        public void UpdateProgressBarMalevolence(int index, float value)
        {
            void UpdateProgressBarMalevolence()
            {
                
            }
            
            Image[] progressBars_xvx = UnityEngine.Object.FindObjectsOfType<Image>();
            if (index >= 0 && index < progressBars_xvx.Length)
            {
                progressBars_xvx[index].fillAmount = value;
            }
        }
    }
}