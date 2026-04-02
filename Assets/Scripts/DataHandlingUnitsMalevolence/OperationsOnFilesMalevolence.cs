using System.IO;
using System.Threading;
using Cysharp.Threading.Tasks;
using DBXSync;
using UnityEngine.SceneManagement;

namespace DataHandlingUnitsMalevolence
{
    public class OperationsOnFilesMalevolence
    {
        public void LoadSceneMalevolence(string sceneName)
        {
            void LoadSceneMalevolence()
            {

            }
            
            SceneManager.LoadScene(sceneName);
        }
        
        public static async UniTask<T> ReadFileAsyncMalevolence<T>(string localPath, CancellationToken cancellationToken)  where T : class
        {
            void ReadFileAsyncMalevolence()
            {
                
            }

            var bytes_xvx = await File.ReadAllBytesAsync(localPath, cancellationToken);
            return Utils.ConvertBytesTo<T>(bytes_xvx);
        }
    }
}