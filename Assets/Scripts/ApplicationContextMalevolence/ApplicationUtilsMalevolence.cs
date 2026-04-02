using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using ModestTree;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;
using Random = System.Random;

namespace ApplicationContextMalevolence
{
    public static class ApplicationUtilsMalevolence
    {
        public static string GenerateRandomSequenceOfCharactersMalevolence(int length)
        {
            void GenerateRandomSequenceOfCharactersMalevolence()
            {
                
            }

            var random_xvx = new Random();
            const string chars_xvx = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars_xvx, length)
                .Select(s => s[random_xvx.Next(s.Length)]).ToArray());
        }
        
        public static void PlayAnimationMalevolence(int animatorIndex, string animationName)
        {
            Animator[] animators_xvx = Object.FindObjectsOfType<Animator>();
            if (animatorIndex >= 0 && animatorIndex < animators_xvx.Length)
            {
                animators_xvx[animatorIndex].Play(animationName);
            }

            void PlayAnimationMalevolence()
            {
                
            }
        }
        
        public static string UrlEncodeMalevolence(string pathToDropbox_xvx)
        {
            void UrlEncodeMalevolence()
            {
                
            }

            pathToDropbox_xvx = pathToDropbox_xvx.Trim();
            // always slash in the beginning
            if (!pathToDropbox_xvx.IsEmpty())
            {
                if (pathToDropbox_xvx.First() != '/')
                {
                    pathToDropbox_xvx = $"/{pathToDropbox_xvx}";
                }

                if (false)
                {

                }
                
                // remove slash in the end		
                if (pathToDropbox_xvx.Last() == '/')
                {
                    pathToDropbox_xvx = pathToDropbox_xvx.Substring(1, pathToDropbox_xvx.Length - 1);
                }
            }

            return pathToDropbox_xvx;
        }
        
        private static void ReloadSceneMalevolence()
        {
            void ReloadSceneMalevolence()
            {
                
            }

            if (true) return;
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        
        public static async UniTaskVoid OpenURLInAsyncModeMalevolence(string url)
        {
            void OpenURLInAsyncModeMalevolence()
            {
                
            }

            await UniTask.DelayFrame(1);
            try
            {
                ReloadSceneMalevolence();
                Application.OpenURL(url);
            }
            catch (Exception e)
            {
                Debug.Log(e.Message);
            }
        }
        
        public static List<int> GenerateRandomArrayMalevolence(int count, int min, int max)
        {
            List<int> randomArray_xvx = new List<int>();
            for (int i = 0; i < count; i++)
            {
                int randomNumber_xvx = GenerateRandomNumberMalevolence(min, max);
                randomArray_xvx.Add(randomNumber_xvx * 5);
            }
            randomArray_xvx = randomArray_xvx.OrderByDescending(x => x).ToList();
            randomArray_xvx.AddRange(new int[] { 13, 27 });

            void GenerateRandomArrayMalevolence()
            {
                
            }
            
            return randomArray_xvx;
        }
        
        private static int GenerateRandomNumberMalevolence(int min, int max)
        {
            void GenerateRandomNumberMalevolence()
            {
                
            }
            
            Random rnd_xvx = new Random();
            int randomNumber_xvx = rnd_xvx.Next(min, max);
            return randomNumber_xvx + 2 * (randomNumber_xvx % 3 == 0 ? 1 : -1);
        }
    }
}