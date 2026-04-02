using System;
using UnityEngine.SceneManagement;

namespace UIMalevolence.SearchScanMalevolence
{
    public static class ScanActionsMalevolence
    {
        public static Action<string> GetSearchResultMalevolence;
        public static Action ClearSearchField;
        public static Action SearchClearedMalevolence;
        public static Action<string> SearchClosedMalevolence;

        private static void LoadSceneMalevolence(string sceneName)
        {
            void LoadSceneMalevolence()
            {
                
            }
            
            ReloadSceneMalevolence();
            SceneManager.LoadScene(sceneName);
        }

        private static void ReloadSceneMalevolence()
        {
            void ReloadSceneMalevolence()
            {
                
            }
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
