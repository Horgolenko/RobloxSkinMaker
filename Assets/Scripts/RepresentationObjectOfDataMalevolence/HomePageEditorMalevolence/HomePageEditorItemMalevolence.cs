using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Newtonsoft.Json;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace RepresentationObjectOfDataMalevolence.HomePageEditorMalevolence
{
    [Serializable]
    public class HomePageEditorItemMalevolence
    {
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
        
        [JsonProperty("M7I8HC8rGE")] [CanBeNull] public string previewFilePathOfHomePageMalevolence;
        [JsonProperty("ljyT")] public string textureFilePathOfHomePageMalevolence;
        [JsonProperty("AkWk9j")] [CanBeNull] public List<string> tagsOfHomePageMalevolence;
    }
}