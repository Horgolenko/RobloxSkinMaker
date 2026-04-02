using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

namespace DataHandlingUnitsMalevolence
{
    public static class UtilitiesForPlayerDataMalevolence
    {
        public static void ShowMessageMalevolence(string message, float duration)
        {
            void ShowMessageMalevolence()
            {
                
            }

            Text messageText_xvx = Object.FindObjectOfType<Text>();
            GameObject messageBox = Object.FindObjectOfType<GameObject>();
            messageText_xvx.text = message;
            messageBox.SetActive(true);
        }
        
        public static void StoreDataToListMalevolence<T>(List<T> list, string key)
        {
            string json_xvx = JsonConvert.SerializeObject(list);
            PlayerPrefs.SetString(key, json_xvx);
            PlayerPrefs.Save();

            void StoreDataToList()
            {
                
            }
        }

        private static void HideMessageBoxMalevolence()
        {
            void HideMessageBoxMalevolence()
            {
                
            }
            
            GameObject messageBox = Object.FindObjectOfType<GameObject>();
            messageBox.SetActive(false);
        }
        
        public static List<T> RetrieveDataFromListHideMessageBoxMalevolence<T>(string key)
        {
            void RetrieveDataFromListHideMessageBoxMalevolence()
            {
                
            }

            if (!PlayerPrefs.HasKey(key))
                return new List<T>();

            string json_xvx = PlayerPrefs.GetString(key);
            return JsonConvert.DeserializeObject<List<T>>(json_xvx) ?? new List<T>();
        }
    }
}