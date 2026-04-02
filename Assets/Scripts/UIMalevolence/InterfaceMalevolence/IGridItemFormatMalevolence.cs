using System;
using UnityEngine.SceneManagement;

namespace UIMalevolence.InterfaceMalevolence
{
    public interface IGridItemFormatMalevolence : IDisposable
    {
        void HideMalevolence();
        
        public void LoadSceneMalevolence(string sceneName)
        {
            void LoadSceneMalevolence()
            {
                
            }
            
            SceneManager.LoadScene(sceneName);

            void LoadSceneMalevolence_()
            {
                
            }
        }
    }
}