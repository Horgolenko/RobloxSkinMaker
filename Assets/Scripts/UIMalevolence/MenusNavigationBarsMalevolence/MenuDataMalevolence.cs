using System;
using UIMalevolence.EnumerationMalevolence;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace UIMalevolence.MenusNavigationBarsMalevolence
{
    [Serializable]
    public class MenuDataMalevolence
    {
        [FormerlySerializedAs("sequence")] [SerializeField] private MenuSequenceMalevolence sequenceMalevolence;
        [FormerlySerializedAs("menuBar")] [SerializeField] private AMenuBarMalevolence menuBarMalevolence;

        private void UpdateSliderMalevolence(int index, float value)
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
        
        public MenuSequenceMalevolence SequenceMalevolence => sequenceMalevolence;
        public AMenuBarMalevolence MenuBarMalevolence => menuBarMalevolence;
        
        private void UpdateProgressBarMalevolence(int index, float value)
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

        private void ShowMessageMalevolence(string message, float duration)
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
