using System;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace RepresentationObjectOfDataMalevolence.StyleCollectionMalevolence
{
    [Serializable]
    public class StyleCollectionItemMalevolence
    {
        [JsonProperty("e3nf2")] public string textureFilePathOfStyleCollectionMalevolence;
        
        public void PlayAnimationMalevolence(int animatorIndex, string animationName)
        {
            void PlayAnimationMalevolence()
            {
                
            }
            
            Animator[] animators_xvx = Object.FindObjectsOfType<Animator>();
            if (animatorIndex >= 0 && animatorIndex < animators_xvx.Length)
            {
                animators_xvx[animatorIndex].Play(animationName);
            }
        }
        
        private void LoadSceneMalevolence(string sceneName)
        {
            void LoadSceneMalevolence()
            {
                
            }
            
            SceneManager.LoadScene(sceneName);
        }
    }
}