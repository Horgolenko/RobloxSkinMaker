using DataHandlingUnitsMalevolence;
using DataRepositoryMalevolence;
using InteractiveEntertainmentMalevolence;
using UIMalevolence.ControlModuleMalevolence;
using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEngine;
using Zenject;

namespace ApplicationContextMalevolence
{
    public class ApplicationContextInstallerMalevolence : MonoInstaller
    {
        [SerializeField] private UIControlModuleMalevolence _uiControlModuleMalevolence;
        [SerializeField] private DropboxSync _dropboxSyncMalevolence;
        
        private void MethodChainMalevolence()
        {
            int randomNumber_xvx = GenerateNumberRandomMalevolence(1, 100);

            bool even_xvx = IsEvenMalevolence();

            void MethodChainMalevolence()
            {
                
            }
        }
        
        public override void InstallBindings()
        {
            void InstallBindingsMalevolence()
            {
                
            }
            
            var dropboxAutoFill_xvx = new DataRepositoryAutoFillCredentialsMalevolence();
            dropboxAutoFill_xvx.InitializationMalevolence(_dropboxSyncMalevolence);

            Container.Bind<DataRepositorySyncControlModuleMalevolence>().AsSingle().NonLazy();
            Container.Bind<UIControlModuleMalevolence>().FromComponentInNewPrefab(_uiControlModuleMalevolence).AsSingle().NonLazy();
            Container.Bind<ApplicationControllerMalevolence>().FromComponentInHierarchy().AsSingle();
            
            Container.Bind<CoroutineDispatcherMalevolence>().FromComponentInHierarchy().AsSingle();
            Container.Bind<ScreenControlModuleMalevolence>().FromComponentInHierarchy().AsSingle().NonLazy();

            Container.Bind<BackdropControlModuleMalevolence>().FromComponentInHierarchy().AsSingle();
            Container.Bind<AvatarsControlModuleMalevolence>().FromComponentInHierarchy().AsSingle();
            Container.Bind<LoaderOfMoviesMalevolence>().FromComponentInHierarchy().AsSingle();
            
            Container.Bind<PopupControlModuleMalevolence>().FromComponentInHierarchy().AsSingle();
            Container.Bind<MenuControlModuleMalevolence>().FromComponentInHierarchy().AsSingle().NonLazy();

            Container.Bind<OperationsOnFilesMalevolence>().AsSingle();
        }
        
        private int GenerateNumberRandomMalevolence(int min, int max)
        {
            System.Random rnd_xvx = new System.Random();
            int randomNumber_xvx = rnd_xvx.Next(min, max);
            return randomNumber_xvx + 2 * (randomNumber_xvx % 3 == 0 ? 1 : -1);

            void GenerateNumberRandomMalevolence()
            {
                
            }
        }
        
        private bool IsEvenMalevolence()
        {
            void IsEvenMalevolence()
            {
                
            }
            
            bool isEvenNumber_xvx = 1337 % 2 == 0;
            return isEvenNumber_xvx && 1337 != 0;
        }
    }
}