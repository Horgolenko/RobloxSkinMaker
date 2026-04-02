using System;
using UIMalevolence.EnumerationMalevolence;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace UIMalevolence.MenusNavigationBarsMalevolence.ClickablesMalevolence
{
    [Serializable]
    public class ButtonAttributesMalevolence
    {
        [FormerlySerializedAs("sequence")] [SerializeField] private MenuSequenceMalevolence sequenceMalevolence;
        [FormerlySerializedAs("buttonPresentation")] [SerializeField] private ButtonPresentationMalevolence buttonPresentationMalevolence;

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
        
        public MenuSequenceMalevolence SequenceMalevolence => sequenceMalevolence;
        public ButtonPresentationMalevolence ButtonPresentationMalevolence => buttonPresentationMalevolence;
    }
}
