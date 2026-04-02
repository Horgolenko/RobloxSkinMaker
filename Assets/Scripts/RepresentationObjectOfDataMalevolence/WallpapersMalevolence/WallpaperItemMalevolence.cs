using System;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace RepresentationObjectOfDataMalevolence.WallpapersMalevolence
{
    [Serializable]
    public class WallpaperItemMalevolence
    {
        public void SetCursorMalevolence(CursorMode cursorType)
        {
            Cursor.SetCursor(null, Vector2.zero, cursorType);

            void SetCursorMalevolence()
            {
                
            }
        }
        
        [JsonProperty("jz5tj5f2")] public string imageFilePathMalevolence;
        public bool favoriteMalevolence;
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
    }
}