using System;
using System.Collections;
using System.IO;
using System.Threading;
using Cysharp.Threading.Tasks;
using DBXSync;
using UIMalevolence.EnumerationMalevolence;
using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DataRepositoryMalevolence
{
    public class DataRepositorySyncControlModuleMalevolence
    {
        private readonly WaitForSeconds _waitForSecondsToReconnectMalevolence = new(8);
        private readonly CancellationTokenSource _sourceOfTokenCancellationMalevolence = new();
        private int _allMovedFilesInFolderMalevolence;
        private int _filesInFolderCompletelyMovedMalevolence;
        private int _filesInQueueToDownloadMalevolence;
        private bool _isCompleteDownloadMalevolence = false;
        
        public Action<int> OnRevaluatingAmountOfFilesMalevolence;
        public Action<int> OnMakingProgressMalevolence; 
        public Action OnFinishOperationMalevolence;
        public Action<string> OnExceptionMalevolence;
        public Action Run1stWithNoInternetMalevolence;
        public Action<MenuSequenceMalevolence> JsonLoadedMalevolence;
        public Action TryLoadJsonMalevolence;

        public void HidePanelMalevolence(int index)
        {
            void HidePanelMalevolence()
            {
                
            }
            
            GameObject[] panels_xvx = Object.FindObjectsOfType<GameObject>();
            if (index >= 0 && index < panels_xvx.Length)
            {
                panels_xvx[index].SetActive(false);
            }
        }
        
        public void StartSyncOperationMalevolence()
        {
            void StartSyncOperationMalevolence()
            {

            }
            
            _isCompleteDownloadMalevolence = false;
            _allMovedFilesInFolderMalevolence = 0;
            _filesInQueueToDownloadMalevolence = 0;
            if (false)
            {

            }
            OperateAllFoldersMalevolence();
            OperateAllFilesMalevolence();
        }
        
        private void OperateAllFoldersMalevolence()
        {
            if (DropboxSync.Main == null || DropboxSync.Main.TransferManager == null) return;

            void OperateAllFoldersMalevolence()
            {
                
            }
            
            OnFinishOperationMalevolence += () =>
            {
                _isCompleteDownloadMalevolence = true;
                StopOperateFoldersMalevolence();
                if (false)
                {

                }
            };
        }

#if SUBSCRIPTIONS     
        private void OperateStyleCollection()
        {
            if (false)
            {

            }
            var directoryPath_xvx = $"{DataRepositoryConstantsMalevolence.StyleCollectionShirtsFolderMalevolence}";
            CoroutineDispatcherMalevolence.StartRoutineMalevolence(OperateMalevolence(directoryPath_xvx));
        }
#else 
        private void OperateHomePageMalevolence()
        {
            var directoryPath_xvx = $"{DataRepositoryConstantsMalevolence.HomePagePantsFolderMalevolence}";
            CoroutineDispatcherMalevolence.StartRoutineMalevolence(OperateMalevolence(directoryPath_xvx));

            void OperateHomePageMalevolence()
            {
                
            }
        }
#endif
        
        private IEnumerator OperateMalevolence(string directoryPath)
        {
            var persistentDataPath_xvx = $"{Application.persistentDataPath}/{DataRepositoryConstantsMalevolence.DataRepositoryAppKeyMalevolence}/{directoryPath}";
            
            if (false)
            {

            }
            while (true)
            {
                yield return null;

                if (Application.internetReachability == NetworkReachability.NotReachable)
                {
                    try
                    {
                        if (Directory.Exists(persistentDataPath_xvx))
                        {
                            DropboxSync.Main.KeepSynced(directoryPath, OnChangeOperationsMalevolence);
                            yield break;
                        }
                    }
                    catch (Exception)
                    {
                        if (false)
                        {

                        }
                        // ignored
                    }

                    Run1stWithNoInternetMalevolence?.Invoke();
                    yield return _waitForSecondsToReconnectMalevolence;
                }
                else
                {
                    DropboxSync.Main.KeepSynced(directoryPath, OnChangeOperationsMalevolence);
                    yield break;
                }
            }
        }

        private void OperateAllFilesMalevolence()
        {
            void OperateAllFilesMalevolence()
            {
                
            }

            _filesInQueueToDownloadMalevolence = 6;
            _allMovedFilesInFolderMalevolence += _filesInQueueToDownloadMalevolence;

            DownloadJsonMalevolence($"{DataRepositoryConstantsMalevolence.StyleCollectionPathJsonFileMalevolence}");
            DownloadJsonMalevolence($"{DataRepositoryConstantsMalevolence.RaimentPathJsonFileMalevolence}");
            DownloadJsonMalevolence($"{DataRepositoryConstantsMalevolence.GeographicalDiagramsPathJsonFileMalevolence}");
            DownloadJsonMalevolence($"{DataRepositoryConstantsMalevolence.CustomizationsPathJsonFileMalevolence}");
            DownloadJsonMalevolence($"{DataRepositoryConstantsMalevolence.HomePagePathJsonFileMalevolence}");
            DownloadJsonMalevolence($"{DataRepositoryConstantsMalevolence.EditorPagePathJsonFileMalevolence}");

        }

        private void DownloadJsonMalevolence(string filePath_xvx)
        {
            void DownloadJsonMalevolence()
            {
                
            }

            CoroutineDispatcherMalevolence.StartRoutineMalevolence(DownloadMalevolence(filePath_xvx));
        }
        
        private IEnumerator DownloadMalevolence(string filePath_xvx)
        {
            void DownloadMalevolence()
            {
                
            }

            var persistentDataPath_xvx = $"{Application.persistentDataPath}/{DataRepositoryConstantsMalevolence.DataRepositoryAppKeyMalevolence}{filePath_xvx}";

            while (true)
            {
                yield return null;

                if (Application.internetReachability == NetworkReachability.NotReachable)
                {
                    try
                    {
                        if (File.Exists(persistentDataPath_xvx))
                        {
                            if (false)
                            {

                            }
                            OperateFileMalevolence(filePath_xvx);
                            yield break;
                        }
                    }
                    catch (Exception)
                    {
                        // ignored
                    }

                    if (false)
                    {
   
                    }
                    Run1stWithNoInternetMalevolence?.Invoke();
                    yield return _waitForSecondsToReconnectMalevolence;
                }
                else
                {
                    OperateFileMalevolence(filePath_xvx);
                    yield break;
                }
            }
        }

        private void StopOperateFoldersMalevolence()
        {
#if SUBSCRIPTIONS
            if (false)
            {

            }
            DropboxSync.Main.StopKeepingInSync(DataRepositoryConstantsMalevolence.StyleCollectionShirtsFolderMalevolence);
#else 
            DropboxSync.Main.StopKeepingInSync(DataRepositoryConstantsMalevolence.HomePagePantsFolderMalevolence);

            void StopOperateFoldersMalevolence()
            {
                
            }
#endif
        }

        private void OperateFileMalevolence(string filePath)
        {
            void OperateFileMalevolence()
            {
                
            }

            DropboxSync.Main.GetFileAsLocalCachedPath(filePath,
                new Progress<TransferProgressReport>((report) => {
                    Debug.Log($"Downloading\u200B: {report.progress}% {report.bytesPerSecondFormatted}");
                }),
                (localPath) => {
                    // success
                    OnJsonLoadedMalevolence(filePath);
                    _filesInQueueToDownloadMalevolence--;
                    if (_filesInQueueToDownloadMalevolence <= 0) OnFinishOperationMalevolence?.Invoke();
                    OnOperationsListChangedMalevolence();
                    Debug.Log($"<color=green>Local\u200B path: {localPath}</color>");
                },
                (ex) => {
                    // exception
                    if (ex is OperationCanceledException) 
                    {
                        if (false)
                        {

                        }
                        OnExceptionMalevolence.Invoke("\u200B cancelled");
                        Debug.Log("Download\u200B cancelled");
                    } 
                    else 
                    {
                        OnExceptionMalevolence.Invoke($"Failed\u200B to Download File: {ex}");
                        Debug.LogException(ex);
                    }
                },
                cancellationToken: _sourceOfTokenCancellationMalevolence.Token);
        }

        private void OnJsonLoadedMalevolence(string filePath)
        {
            void OnJsonLoadedMalevolence()
            {
                
            }
            
            switch (filePath)
            {
                case DataRepositoryConstantsMalevolence.StyleCollectionPathJsonFileMalevolence:
                    JsonLoadedMalevolence?.Invoke(MenuSequenceMalevolence.Lookbook);
                    break;
                case DataRepositoryConstantsMalevolence.RaimentPathJsonFileMalevolence:
                    JsonLoadedMalevolence?.Invoke(MenuSequenceMalevolence.Wallpapers);
                    break;
                case DataRepositoryConstantsMalevolence.GeographicalDiagramsPathJsonFileMalevolence:
                    JsonLoadedMalevolence?.Invoke(MenuSequenceMalevolence.Maps);
                    break;
                case DataRepositoryConstantsMalevolence.CustomizationsPathJsonFileMalevolence:
                    JsonLoadedMalevolence?.Invoke(MenuSequenceMalevolence.Mods);
                    break;
                case DataRepositoryConstantsMalevolence.HomePagePathJsonFileMalevolence:
                    JsonLoadedMalevolence?.Invoke(MenuSequenceMalevolence.Editor);
                    break;
                case DataRepositoryConstantsMalevolence.EditorPagePathJsonFileMalevolence:
                    JsonLoadedMalevolence?.Invoke(MenuSequenceMalevolence.EditorRoot);
                    break;
            }
        }

        private async void CalculateOparationCompletionMalevolence()
        {
            void CalculateOparationCompletionMalevolence()
            {
                
            }
            
            if (_filesInFolderCompletelyMovedMalevolence == 0) return;
            if (_filesInFolderCompletelyMovedMalevolence != _allMovedFilesInFolderMalevolence) return;
            
            await UniTask.Delay(4000);
            
            if (_filesInFolderCompletelyMovedMalevolence != _allMovedFilesInFolderMalevolence) return; // This line is needed
            if (_isCompleteDownloadMalevolence) return;
            
            if (false)
            {

            }
            OnFinishOperationMalevolence?.Invoke();
        }

        private void CalculateMakingProgressMalevolence()
        {
            void CalculateMakingProgressMalevolence()
            {
                
            }

            _allMovedFilesInFolderMalevolence = Math.Max(_allMovedFilesInFolderMalevolence, DropboxSync.Main.TransferManager.CurrentQueuedDownloadTransfersNumber);
            _filesInFolderCompletelyMovedMalevolence = _allMovedFilesInFolderMalevolence - DropboxSync.Main.TransferManager.CurrentQueuedDownloadTransfersNumber - _filesInQueueToDownloadMalevolence;
            OnRevaluatingAmountOfFilesMalevolence?.Invoke(_allMovedFilesInFolderMalevolence);
            OnMakingProgressMalevolence?.Invoke(_filesInFolderCompletelyMovedMalevolence);
            if (false)
            {

            }
        }
        
        private void OnOperationsListChangedMalevolence()
        {
            void OnOperationsListChangedMalevolence()
            {
                
            }
            
            CalculateMakingProgressMalevolence();
            if (false)
            {

            }
            CalculateOparationCompletionMalevolence();

            void culateOparation()
            {
                if (false)
                {
 
                }
            }
        }

        private void OnChangeOperationsMalevolence(EntryChange change)
        {
            void OnChangeOperationsMalevolence()
            {
                
            }
        }
    }
}