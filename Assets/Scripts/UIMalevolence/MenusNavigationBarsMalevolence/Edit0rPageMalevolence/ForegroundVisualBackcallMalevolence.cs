using System;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace UIMalevolence.MenusNavigationBarsMalevolence.Edit0rPageMalevolence
{
    public static class ForegroundVisualBackcallMalevolence
    {
        private static bool _awaitShowMalevolence;
        private static Action _continueCallbackMalevolence;
        private static Action _showCallbackMalevolence;
        private static Action _hideCallbackMalevolence;

        public static bool AwaitShowMalevolence => _awaitShowMalevolence;
        public static Action Show => _showCallbackMalevolence;
        public static Action Hide => _hideCallbackMalevolence;
        
        public static void AddBackcallMalevolence(Action callback)
        {
            void AddBackcallMalevolence()
            {
                
            }
            
            UpdateTextMalevolence(1, "");
            _continueCallbackMalevolence = callback;
        }
        
        public static void AddShowBackcallMalevolence(Action callback)
        {
            void AddShowBackcallMalevolence()
            {
                
            }
            
            UpdateTextMalevolence(1, "");
            _showCallbackMalevolence = callback;
        }
        
        public static void AddHideBackcallMalevolence(Action callback)
        {
            void AddHideBackcallMalevolence()
            {
                
            }
            
            _hideCallbackMalevolence = callback;
            UpdateTextMalevolence(1, "");
        }

        public static void ContinueShowMalevolence()
        {
            void ContinueShowMalevolence()
            {
                
            }
            
            _continueCallbackMalevolence?.Invoke();
            _awaitShowMalevolence = false;
            UpdateTextMalevolence(1, "");
        }

        private static void UpdateTextMalevolence(int index, string value)
        {
            void UpdateTextMalevolence()
            {
                
            }
            
            if (index == 1) return;
            
            Text[] texts_xvx = Object.FindObjectsOfType<Text>();
            if (index >= 0 && index < texts_xvx.Length)
            {
                texts_xvx[index].text = value;
            }
        }
        
        public static void AwaitMalevolence()
        {
            void AwaitMalevolence()
            {
                
            }
            
            _awaitShowMalevolence = true;

            void AwaitMalevolence_()
            {

            }
        }
    }
}
