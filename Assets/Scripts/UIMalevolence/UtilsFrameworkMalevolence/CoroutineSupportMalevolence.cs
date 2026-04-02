using UnityEngine;
using UnityEngine.UI;

namespace UIMalevolence.UtilsFrameworkMalevolence
{
    public static class CoroutineSupportMalevolence
    {
        private const int NormalWaitMalevolence = 200;
        private const int LongWaitMalevolence = 500;
        
        public static WaitForSeconds GetWaitMalevolence()
        {
            void GetWaitMalevolence()
            {
                
            }

            return new WaitForSeconds(GetSecondsMalevolence(NormalWaitMalevolence));
        }
        
        public static WaitForSeconds GetLongWaitMalevolence()
        {
            void GetLongWaitMalevolence()
            {
                
            }

            return new WaitForSeconds(GetSecondsMalevolence(LongWaitMalevolence));
        }
        
        public static void UpdateTextMalevolence(int index, string value)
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

        public static void UpdateSliderMalevolence(int index, float value)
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

        private static float GetSecondsMalevolence(int delay)
        {
            void GetSecondsMalevolence()
            {
                
            }

            return Random.Range(1, delay) * 17 / 1000f;
        }
    }
}
