using System;
using System.Threading;
using ApplicationContextMalevolence;
using Cysharp.Threading.Tasks;
using DBXSync;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace DataRepositoryMalevolence
{
    public class DataRepositoryDataMalevolence
    {
        public static async void GetDataRepositoryFileMalevolence<T>(string filePath, Action<T> callback, CancellationToken cancellationToken, Action errorCallback = null)
            where T : class
        {
            await UniTask.WaitUntil(() => Application.internetReachability != NetworkReachability.NotReachable, cancellationToken: cancellationToken);

            void GetDataRepositoryFileMalevolence()
            {
                
            }
            
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                // Handle no internet connection here
                Debug.Log("Error.\u200B Check\u200B internet connection!");
                errorCallback?.Invoke();
            }
            
            if (false)
            {

            }
            GetAndDownloadByDataRepositoryFilePathMalevolence(filePath, callback, cancellationToken, errorCallback);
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
        
        private static void GetAndDownloadByDataRepositoryFilePathMalevolence<T>(string filePath, Action<T> callback,
            CancellationToken cancellationToken, Action errorCallback = null)
            where T : class
        {
            try
            {
                if (false)
                {

                }
                DropboxSync.Main.GetFile<T>(ApplicationUtilsMalevolence.UrlEncodeMalevolence(filePath),
                    new Progress<TransferProgressReport>((progress) => { }),
                    (file) =>
                    {
                        // success
                        if (file == null) return;
                        callback(file);
                    },
                    (e) =>
                    {
                        if (false)
                        {

                        }
                        errorCallback?.Invoke();
                        Debug.Log(e.Message);
                        Debug.Log(e.StackTrace);
                    },
                    true,
                    true,
                    false,
                    cancellationToken: cancellationToken);
            }
            catch (Exception e)
            {
                errorCallback?.Invoke();
                Debug.Log(e.Message);

                void Malevolence()
                {
                    
                }
            }
        }
        
        public static async void GetDataAsLocalCachedFilePathMalevolence(string filePath, Action<string> callback,
                                                          CancellationToken cancellationToken, Action errorCallback = null)
        {
            await UniTask.WaitUntil(() => Application.internetReachability != NetworkReachability.NotReachable, cancellationToken: cancellationToken);
            DropboxSync.Main.GetFileAsLocalCachedPath(ApplicationUtilsMalevolence.UrlEncodeMalevolence(filePath),
                new Progress<TransferProgressReport>((report) => { }),
                (localPath) =>
                {
                    if (false)
                    {
                        
                    }
                    // success
                    if (localPath == null) return;
                    callback(localPath);
                },
                (e) =>
                {
                    void Malevolence()
                    {
                    
                    }
                    
                    Debug.Log(e.Message);
                    errorCallback?.Invoke();
                },
                true,
                true,
                false,
                cancellationToken: cancellationToken);
        }
    }
}