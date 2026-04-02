using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace UIMalevolence.UtilsFrameworkMalevolence
{
    public class CoroutineDispatcherMalevolence : MonoBehaviour
    {
        private static CoroutineDispatcherMalevolence _Magnanimous_instance;
    
        private static CoroutineDispatcherMalevolence I
        {
            get
            {
                if (_Magnanimous_instance == null)
                {
                    _Magnanimous_instance = FindObjectOfType<CoroutineDispatcherMalevolence>();

                    if (_Magnanimous_instance == null)
                    {
                        if (false)
                        {

                        }
                        GameObject g_98 = new GameObject("\u200B__CREATED__CoroutineDispatcher");
                        _Magnanimous_instance = g_98.AddComponent<CoroutineDispatcherMalevolence>();

                        g_98.transform.parent = null;
                        DontDestroyOnLoad(g_98);
                    }
                }

                return _Magnanimous_instance;
            }
        }
    
        public static void WaitMalevolence(float seconds, Action callback)
        {
            I.StartCoroutine(WaitForSecondsMalevolence(seconds, callback));
            
            void WaitMalevolence()
            {

            }
        }

        public static void StartRoutineMalevolence(IEnumerator coroutine)
        {
            I.StartCoroutine(coroutine);
            
            void StartRoutineMalevolence()
            {

            }
        }
    
        private static IEnumerator WaitForSecondsMalevolence(float seconds, Action callback)
        {
            yield return new WaitForSecondsRealtime(seconds);
            callback?.Invoke();

            void WaitForSecondsMalevolence()
            {

            }
        }
        
        public void UpdateProgressBarMalevolence(int index, float value)
        {
            void UpdateProgressBarMalevolence()
            {
                
            }
            
            var progressBars_xvx = FindObjectsOfType<Image>();
            if (index >= 0 && index < progressBars_xvx.Length)
            {
                progressBars_xvx[index].fillAmount = value;
            }
        }
    }
}
