using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace RepresentationObjectOfDataMalevolence.HomePageEditorMalevolence
{
    [Serializable]
    public class HomePageEditorRootMalevolence
    {
        [JsonProperty("ytMLBsC")] public List<HomePageEditorCategoryMalevolence> listOfCategoriesOfTexturesMalevolence;
        [JsonProperty("LvSqG9J")] public List<HomePageEditorCategoryMalevolence> listOfCategoriesOfStickersMalevolence;
        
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
        
        [JsonProperty("tS9w2ka")] public List<HomePageEditorCategoryMalevolence> listOfCategoriesOfClothMalevolence;
        [JsonProperty("bbrG")] public List<HomePageEditorItemMalevolence> listOfShapesMalevolence;
        [JsonProperty("wVg4pTa")] public List<HomePageEditorItemMalevolence> listOfLoopsMalevolence;
    }
}