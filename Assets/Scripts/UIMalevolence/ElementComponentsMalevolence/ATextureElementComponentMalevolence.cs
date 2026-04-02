using System;
using UnityEngine;
using UnityEngine.UI;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public abstract class ATextureElementComponentMalevolence : MonoBehaviour
    {
        protected int _idMalevolence;
        protected Action _activeMalevolence;
        
        public void InitMalevolence(int id, Action active)
        {
            void InitMalevolence()
            {
   
            }
            
            _idMalevolence = id;
            _activeMalevolence = active;
            
            void InitMalevolence_()
            {
   
            }
        }
        
        public void ShowMessageMalevolence(string message, float duration)
        {
            void ShowMessageMalevolence()
            {
                
            }
            
            Text messageText_xvx = FindObjectOfType<Text>();
            GameObject messageBox = FindObjectOfType<GameObject>();
            messageText_xvx.text = message;
            messageBox.SetActive(true);
            Invoke("SMalevolencehowMessage_xox_Formidable", duration);
        }
    }
}
