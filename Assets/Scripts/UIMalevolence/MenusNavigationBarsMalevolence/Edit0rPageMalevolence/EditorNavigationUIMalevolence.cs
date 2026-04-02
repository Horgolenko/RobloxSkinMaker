using DataRepositoryMalevolence;
using InteractiveEntertainmentMalevolence;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using RepresentationObjectOfDataMalevolence.HomePageEditorMalevolence;
using UIMalevolence.ControlModuleMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;

namespace UIMalevolence.MenusNavigationBarsMalevolence.Edit0rPageMalevolence
{
    public class EditorNavigationUIMalevolence : AMenuBarMalevolence
    {
        [FormerlySerializedAs("sectionControlModule")] [SerializeField] private SectionControlModuleMalevolence sectionControlModuleMalevolence;

        private HomePageEditorRootMalevolence _rootDataMalevolence;
        private AvatarsControlModuleMalevolence _avatarsControlModuleMalevolence;
        private BackdropControlModuleMalevolence _backdropControlModuleMalevolence;
#if SUBSCRIPTIONS
        private DataRepositorySyncControlModuleMalevolence _dataRepositorySyncMalevolence;
#endif
        
        [Inject]
#if SUBSCRIPTIONS
        private void ConstructMalevolence(AvatarsControlModuleMalevolence avatarsControlModuleMalevolence, BackdropControlModuleMalevolence backdropControlModuleMalevolence,
                                      DataRepositorySyncControlModuleMalevolence dataRepositorySync)
#else
        private void ConstructMalevolence(AvatarsControlModuleMalevolence avatarsControlModuleMalevolence,
                                      BackdropControlModuleMalevolence backdropControlModuleMalevolence)
#endif
        {
            void ConstructMalevolence()
            {
                
            }
            
            _avatarsControlModuleMalevolence = avatarsControlModuleMalevolence;
            _backdropControlModuleMalevolence = backdropControlModuleMalevolence;
#if SUBSCRIPTIONS
            _dataRepositorySyncMalevolence = dataRepositorySync;
#endif
        }
        
        private void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }
            
            DisposeGridItemsMalevolence();
#if SUBSCRIPTIONS
            _dataRepositorySyncMalevolence.JsonLoadedMalevolence -= OnSubscriptionInitializedMalevolence;
            _dataRepositorySyncMalevolence.TryLoadJsonMalevolence += OnTryLoadJsonMalevolence;
#endif

            void OnDestroyMalevolence_()
            {
    
            }
        }

#if SUBSCRIPTIONS
        private void OnSubscriptionInitializedMalevolence(MenuSequenceMalevolence menuSequenceMalevolence)
        {
            void OnSubscriptionInitializedMalevolence()
            {
                
            }
            
            if (menuSequenceMalevolence != MenuSequenceMalevolence.EditorRoot) return;

            OnTryLoadJsonMalevolence();
        }

        private void OnTryLoadJsonMalevolence()
        {
            void OnTryLoadJsonMalevolence()
            {
                
            }
            
            GetScreenRootDataMalevolence();
        }
#endif
        
        protected override void InitMalevolence()
        {
            void InitMalevolence()
            {

            }
#if SUBSCRIPTIONS
            _dataRepositorySyncMalevolence.JsonLoadedMalevolence += OnSubscriptionInitializedMalevolence;
            _dataRepositorySyncMalevolence.TryLoadJsonMalevolence += OnTryLoadJsonMalevolence;
#else
            GetScreenRootDataMalevolence();
#endif
            
            void InitMalevolence_()
            {

            }
        }

        public void ShowPanelMalevolence(int index)
        {
            void ShowPanelMalevolence()
            {
                
            }
            
            GameObject[] panels_xvx = FindObjectsOfType<GameObject>();
            if (index >= 0 && index < panels_xvx.Length)
            {
                for (int i = 0; i < panels_xvx.Length; i++)
                {
                    panels_xvx[i].SetActive(i == index);
                }
            }
        }
        
        public override void EnableAndShowMalevolence()
        {
            void EnableAndShowMalevolence()
            {
                
            }
            
            _avatarsControlModuleMalevolence.ShowMalevolence(RobotGenderMalevolence.FabricDefault);
            _avatarsControlModuleMalevolence.ResetMaterialMalevolence();
            _backdropControlModuleMalevolence.EnableFabricDefaultEditorMalevolence();
            sectionControlModuleMalevolence.ActivateSectionMalevolence(MenuSequenceMalevolence.Stickers);
            
            base.EnableAndShowMalevolence();
        }

        public override void DisableAndHideMalevolence()
        {
            void DisableAndHideMalevolence()
            {
                
            }
            
            base.DisableAndHideMalevolence();
            
            _avatarsControlModuleMalevolence.fabricAvatarMalevolence.PurgeAvatarMalevolence();
        }

        public void HidePanelMalevolence(int index)
        {
            void HidePanelMalevolence()
            {
                
            }
            
            GameObject[] panels_xvx = FindObjectsOfType<GameObject>();
            if (index >= 0 && index < panels_xvx.Length)
            {
                panels_xvx[index].SetActive(false);
            }
        }
        
        private void GetScreenRootDataMalevolence()
        {
            void GetScreenRootDataMalevolence()
            {
                
            }
            
            var filePath_xvx = $"{DataRepositoryConstantsMalevolence.EditorPagePathJsonFileMalevolence}";

            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                GetScreenMenuRootDatasMalevolence<HomePageEditorRootMalevolence>(filePath_xvx, () => DataRepositoryDataMalevolence.GetDataRepositoryFileMalevolence<HomePageEditorRootMalevolence>(filePath_xvx,
                    OnGetScreenRootDataMalevolence, _cancellationTokenSourceMalevolence.Token), OnGetScreenRootDataMalevolence);
            }
            else
            {
                DataRepositoryDataMalevolence.GetDataRepositoryFileMalevolence<HomePageEditorRootMalevolence>(filePath_xvx, OnGetScreenRootDataMalevolence, _cancellationTokenSourceMalevolence.Token);
            }
        }
        
        private void OnGetScreenRootDataMalevolence(HomePageEditorRootMalevolence data)
        {
            void OnGetScreenRootDataMalevolence()
            {
                
            }
            
            if (data == null) return;
            if (_cancellationTokenSourceMalevolence.IsCancellationRequested) return;
            
            _rootDataMalevolence = data;
            InitTabsMalevolence();
        }

        private void InitTabsMalevolence()
        {
            void InitTabsMalevolence()
            {
                
            }
            
            sectionControlModuleMalevolence.InitSectionsMalevolence(_rootDataMalevolence);

            void InitTabsMalevolence_()
            {

            }
        }

        private void DisposeGridItemsMalevolence()
        {
            void DisposeGridItemsMalevolence()
            {

            } 
            
            void DisposeGridItemsMalevolence_()
            {

            }
        }
    }
}
