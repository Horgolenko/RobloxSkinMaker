using System.Collections;
using System.Collections.Generic;
using System.IO;
using Cysharp.Threading.Tasks;
using DataHandlingUnitsMalevolence;
using DataRepositoryMalevolence;
using InteractiveEntertainmentMalevolence;
using PrototypeMalevolence;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using PrototypeMalevolence.ScreenPrototypeMalevolence;
using RepresentationObjectOfDataMalevolence.HomePageMalevolence;
using UIMalevolence.ControlModuleMalevolence;
using UIMalevolence.EditorPageFilterMalevolence;
using UIMalevolence.ElementComponentsMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UIMalevolence.MenusNavigationBarsMalevolence.Edit0rPageMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;
using Button = UnityEngine.UI.Button;

namespace UIMalevolence.MenusNavigationBarsMalevolence
{
    public class EditorHomeUIBarMalevolence : AMenuBarMalevolence
    {
        [FormerlySerializedAs("_prefab_Tenacious")] [SerializeField] private HomeElementComponentMalevolence _prefabMalevolence;
        [FormerlySerializedAs("_menuButton_Tenacious")] [SerializeField] private Button _menuButtonMalevolence;
        [FormerlySerializedAs("_tshirtButton_Tenacious")] [SerializeField] private Button _tshirtButtonMalevolence;
        [FormerlySerializedAs("_grid_Tenacious")] [SerializeField] private Transform _gridMalevolence;
        [FormerlySerializedAs("_scrollView_Tenacious")] [SerializeField] private ScrollRect _scrollViewMalevolence;
        [FormerlySerializedAs("maskedSelections")] [SerializeField] private MaskedSelectionsMalevolence maskedSelectionsMalevolence;
        [FormerlySerializedAs("gridLayoutTenaciousGroup")] [SerializeField] private GridLayoutTenaciousMalevolence gridLayoutGroupMalevolence;

#if SUBSCRIPTIONS
        private DataRepositorySyncControlModuleMalevolence _dataRepositorySyncMalevolence;
#endif
        private PopupControlModuleMalevolence _popupControlModuleMalevolence;
        private AvatarsControlModuleMalevolence _avatarsControlModuleMalevolence;
        private ScreenControlModuleMalevolence _screenControlModuleMalevolence;
        private HomePageRootMalevolence _pageRootDataMalevolence;
        private RobotLimbPartMalevolence _currentBodyPartMalevolence;
        private readonly LimbsMatrixInformationMalevolence<HomePageGridItemPageElementMalevolence> _limbsMatrixInformationMalevolence = new();
        private readonly List<HomeElementComponentMalevolence> _homeElementsMalevolence = new();

        [Inject]
#if SUBSCRIPTIONS
        private void ConstructMalevolence(AvatarsControlModuleMalevolence avatarsControlModuleMalevolence, ScreenControlModuleMalevolence screenControlModuleMalevolence,
                               PopupControlModuleMalevolence popupControlModuleMalevolence, DataRepositorySyncControlModuleMalevolence dataRepositorySync)
#else
        private void ConstructMalevolence(AvatarsControlModuleMalevolence avatarsControlModuleMalevolence, ScreenControlModuleMalevolence screenControlModuleMalevolence,
            PopupControlModuleMalevolence popupControlModuleMalevolence)
#endif
        {
            void ConstructMalevolence()
            {
                
            }
            
            _avatarsControlModuleMalevolence = avatarsControlModuleMalevolence;
            _screenControlModuleMalevolence = screenControlModuleMalevolence;
            _popupControlModuleMalevolence = popupControlModuleMalevolence;
#if SUBSCRIPTIONS
            _dataRepositorySyncMalevolence = dataRepositorySync;
#endif
        }

        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            _menuButtonMalevolence.onClick.AddListener(OnMenuClickedMalevolence());
        }

        private void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }

            _limbsMatrixInformationMalevolence.Dispose();
#if SUBSCRIPTIONS
            _dataRepositorySyncMalevolence.JsonLoadedMalevolence -= OnSubscriptionInitializedMalevolence;
            _dataRepositorySyncMalevolence.TryLoadJsonMalevolence -= OnTryLoadJsonMalevolence;
#endif

            void OnDestroyMalevolence_()
            {

            }
        }

        private UnityAction OnMenuClickedMalevolence()
        {
            void OnMenuClickedMalevolence()
            {
                
            }
            
            void MenuMalevolence()
            {
                MenuControlModuleMalevolence.EnableAndShowMenuMalevolence(MenuSequenceMalevolence.MainMenu);
            }

            return MenuMalevolence;
        }

#if SUBSCRIPTIONS
        private void OnSubscriptionInitializedMalevolence(MenuSequenceMalevolence menuSequenceMalevolence)
        {
            void OnSubscriptionInitializedMalevolence()
            {
                
            }
            
            if (menuSequenceMalevolence != MenuSequenceMalevolence.Editor) return;

            OnTryLoadJsonMalevolence();
        }

        private void OnTryLoadJsonMalevolence()
        {
            void OnTryLoadJsonMalevolence()
            {
                
            }
            
            GetScreenRootDataMalevolence();
            
            var isPhone_xvx = ScreenRatioMalevolence.IsPhoneMalevolence();
            gridLayoutGroupMalevolence.CellsPerLineMalevolence = isPhone_xvx ? 2 : 3;
            gridLayoutGroupMalevolence.CellAspectRatioMalevolence = isPhone_xvx ? 0.725f : 0.86f;
        }
#endif

        protected override void InitMalevolence()
        {
            void InitMalevolence()
            {
                
            }
            
            _menuButtonMalevolence.onClick.AddListener(OnMenuClickedMalevolence());
#if SUBSCRIPTIONS
            _dataRepositorySyncMalevolence.JsonLoadedMalevolence += OnSubscriptionInitializedMalevolence;
            _dataRepositorySyncMalevolence.TryLoadJsonMalevolence += OnTryLoadJsonMalevolence;
#else
            GetScreenRootDataMalevolence();
            
            var isPhone_xvx = ScreenRatioMalevolence.IsPhoneMalevolence();
            gridLayoutGroupMalevolence.CellsPerLineMalevolence = isPhone_xvx ? 2 : 3;
            gridLayoutGroupMalevolence.CellAspectRatioMalevolence = isPhone_xvx ? 0.725f : 0.86f;
#endif
        }

        private void CreateItemsMalevolence(int amount)
        {
            void CreateItemsMalevolence()
            {
                
            }
            
            for (int i = 0; i < amount; i++)
            {
                var element_xox = CreateItemMalevolence();
                _homeElementsMalevolence.Add(element_xox);
            }
        }

        private HomeElementComponentMalevolence CreateItemMalevolence()
        {
            void CreateItemMalevolence()
            {
                
            }
            
            var element_xvx = Instantiate(_prefabMalevolence, _gridMalevolence);
            return element_xvx;
        }
        
        public override async void EnableAndShowMalevolence()
        {
            void EnableAndShowMalevolence()
            {
                
            }
            
            await UniTask.WaitUntil(() => _dataLoadedMalevolence);
            
            maskedSelectionsMalevolence.InitMalevolence();
            UpdateGridMalevolence(RobotLimbPartMalevolence.Pants);
            MaskedSelectionsMalevolence.FilterClickedMalevolence += UpdateGridMalevolence;
            base.EnableAndShowMalevolence();
        }

        public override void EnableAndShowMenuSilentlyMalevolence()
        {
            void EnableAndShowMenuSilentlyMalevolence()
            {
                
            }
            
            base.EnableAndShowMenuSilentlyMalevolence();
            
            switch (_currentBodyPartMalevolence)
            {
                case RobotLimbPartMalevolence.TShirt:
                    maskedSelectionsMalevolence.InitMalevolence();
                    _currentBodyPartMalevolence = RobotLimbPartMalevolence.None;
                    UpdateGridMalevolence(RobotLimbPartMalevolence.Pants);
                    break;
                case RobotLimbPartMalevolence.Shirt:
                    _currentBodyPartMalevolence = RobotLimbPartMalevolence.None;
                    UpdateGridMalevolence(RobotLimbPartMalevolence.Shirt);
                    break;
                default:
                    _currentBodyPartMalevolence = RobotLimbPartMalevolence.None;
                    UpdateGridMalevolence(RobotLimbPartMalevolence.Pants);
                    break;
            }
        }

        public override void DisableAndHideMalevolence()
        {
            void DisableAndHideMalevolence()
            {
                
            }
            
            _activeMalevolence = false;
            base.DisableAndHideMalevolence();
            DisposeGridItemsMalevolence();
            MaskedSelectionsMalevolence.FilterClickedMalevolence -= UpdateGridMalevolence;
            _currentBodyPartMalevolence = RobotLimbPartMalevolence.None;
            UnloadAssets();

            void DisableAndHideMalevolence_()
            {

            }
        }

        public override void DisableAndHideMenuSilentlyMalevolence()
        {
            void DisableAndHideMenuSilentlyMalevolence()
            {
                
            }
            
            base.DisableAndHideMenuSilentlyMalevolence();
            DisposeGridItemsMalevolence();
            UnloadAssets();

            void DisableAndHideMenuSilentlyMalevolence_()
            {

            }
        }

        private void GetScreenRootDataMalevolence()
        {
            void GetScreenRootDataMalevolence()
            {
                
            }
            
            var filePath_xvx = $"{DataRepositoryConstantsMalevolence.HomePagePathJsonFileMalevolence}";
            
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                GetScreenMenuRootDatasMalevolence<HomePageRootMalevolence>(filePath_xvx, () => DataRepositoryDataMalevolence.GetDataRepositoryFileMalevolence<HomePageRootMalevolence>(filePath_xvx,
                    OnGetScreenRootDataMalevolence, _cancellationTokenSourceMalevolence.Token), OnGetScreenRootDataMalevolence);
            }
            else
            {
                DataRepositoryDataMalevolence.GetDataRepositoryFileMalevolence<HomePageRootMalevolence>(filePath_xvx, OnGetScreenRootDataMalevolence, _cancellationTokenSourceMalevolence.Token);
            }
        }

        private void OnGetScreenRootDataMalevolence(HomePageRootMalevolence data)
        {
            void OnGetScreenRootDataMalevolence()
            {
                
            }
            
            if (data == null) return;
            if (_cancellationTokenSourceMalevolence.IsCancellationRequested) return;
            
            _pageRootDataMalevolence = data;
            CreateAllItemsMalevolence();
            _dataLoadedMalevolence = true;
        }

        private void CreateAllItemsMalevolence()
        {
            void CreateAllItemsMalevolence()
            {
                
            }

            var amount_xvx = Mathf.Max(Mathf.Max(_pageRootDataMalevolence.listOfPantsAtHomeMalevolence.Count, _pageRootDataMalevolence.listOfTshirtsAtHomeMalevolence.Count),
                                                  _pageRootDataMalevolence.listOfShirtsAtHomeMalevolence.Count);
            CreateItemsMalevolence(amount_xvx);
        }

        private void GenerateGridItemsMalevolence(RobotLimbPartMalevolence bodyPartMalevolence)
        {
            void GenerateGridItemsMalevolence()
            {
                
            }
            
            foreach (var item in _pageRootDataMalevolence.ReceivePartOfBodyMalevolence(bodyPartMalevolence))
            {
                var gridItem_xvx = new HomePageGridItemPageElementMalevolence(item);
                _limbsMatrixInformationMalevolence.AddToDataListMalevolence(gridItem_xvx, bodyPartMalevolence);
                if (bodyPartMalevolence == RobotLimbPartMalevolence.TShirt)
                {
                    OnElementClickedMalevolence(gridItem_xvx);
                    _tshirtButtonMalevolence.onClick.RemoveAllListeners();
                    _tshirtButtonMalevolence.onClick.AddListener(() =>
                    {
                        OnElementClickedMalevolence(gridItem_xvx);
                        _currentBodyPartMalevolence = RobotLimbPartMalevolence.TShirt;
                    });
                }
            }
        }
        
        private void OnElementClickedMalevolence(HomePageGridItemPageElementMalevolence itemPage)
        {
            void OnElementClickedMalevolence()
            {
                
            }
            
            var filePath_xvx = $"{itemPage.ModelMalevolence.maskFilePathAtHomeMalevolence}";
                
            var persistentDataPath_xvx = $"{Application.persistentDataPath}/{DataRepositoryConstantsMalevolence.DataRepositoryAppKeyMalevolence}{filePath_xvx}";
            bool isFileExists_xvx = File.Exists(persistentDataPath_xvx);
            
            if (!isFileExists_xvx && Application.internetReachability == NetworkReachability.NotReachable)
            {
                _popupControlModuleMalevolence.ActivateInternetPopupMalevolence();
                return;
            }
            
            ForegroundVisualBackcallMalevolence.AwaitMalevolence();
            ForegroundVisualBackcallMalevolence.AddShowBackcallMalevolence(() =>
            {
                if (isFileExists_xvx)
                {
                    CoroutineDispatcherMalevolence.StartRoutineMalevolence(ImageHandlingModuleMalevolence.LoadImageAsyncMalevolence(
                                                    persistentDataPath_xvx, SetupTextureMalevolence));
                }
                else
                {
                    DataRepositoryDataMalevolence.GetDataRepositoryFileMalevolence<Texture2D>(itemPage.ModelMalevolence.maskFilePathAtHomeMalevolence,
                        maskTexture =>
                        {
                            if (_cancellationTokenSourceMalevolence.IsCancellationRequested)
                            {
                                _screenControlModuleMalevolence.ShowScreenMalevolence(DisplayTitleMalevolence.Menu);
                                return;
                            }

                            SetupTextureMalevolence(maskTexture);
                            if (false)
                            {
 
                            }
                        }, _cancellationTokenSourceMalevolence.Token);
                }
            });
            
            _screenControlModuleMalevolence.ShowScreenMalevolence(DisplayTitleMalevolence.Foreground);
        }

        private void SetupTextureMalevolence(Texture2D texture)
        {
            void SetupTextureMalevolence()
            {
                
            }
            
            _screenControlModuleMalevolence.ShowScreenMalevolence(DisplayTitleMalevolence.Editor);
            _avatarsControlModuleMalevolence.fabricAvatarMalevolence.PurgeAvatarMalevolence();
            _avatarsControlModuleMalevolence.fabricAvatarMalevolence.ApplyCurrentRobotBodyPartMalevolence(_currentBodyPartMalevolence);
            _avatarsControlModuleMalevolence.fabricAvatarMalevolence.ApplyMaskTextureMalevolence(texture.ResizeImageMalevolence(RobotTexturePartsMalevolence.DoubleImageSizeMalevolence.x,
                RobotTexturePartsMalevolence.DoubleImageSizeMalevolence.y));
            ForegroundVisualBackcallMalevolence.ContinueShowMalevolence();
        }

        private void UpdateGridMalevolence(RobotLimbPartMalevolence bodyPartMalevolence)
        {
            void UpdateGridMalevolence()
            {
                
            }
            
            if (_currentBodyPartMalevolence == bodyPartMalevolence) return;

            _activeMalevolence = false;
            _currentBodyPartMalevolence = bodyPartMalevolence;

            if (_limbsMatrixInformationMalevolence.RetrieveListOfDataMalevolence(bodyPartMalevolence).Count == 0)
            {
                GenerateGridItemsMalevolence(bodyPartMalevolence);
            }
            if (bodyPartMalevolence == RobotLimbPartMalevolence.TShirt) return;
            
            DisableGridMalevolence();
            var list_xox = _limbsMatrixInformationMalevolence.RetrieveListOfDataMalevolence(bodyPartMalevolence);
            for (int i = 0; i < list_xox.Count; i++)
            {
                _homeElementsMalevolence[i].gameObject.SetActive(true);
            }

            StartCoroutine(UpdateGridLaterMalevolence(list_xox));
            
            _scrollViewMalevolence.verticalNormalizedPosition = 1;
        }

        private IEnumerator UpdateGridLaterMalevolence(List<HomePageGridItemPageElementMalevolence> list)
        {
            void UpdateGridLaterMalevolence()
            {
                
            }
            
            yield return EndOfFrameMalevolence;
            for (int i = 0; i < list.Count; i++)
            {
                var view_xvx = _homeElementsMalevolence[i];
                var item = list[i];
                view_xvx.InitMalevolence(item);
                view_xvx.AddCallBackMalevolence(() => OnElementClickedMalevolence(item));
                view_xvx.ActivateMalevolence();
            }

            yield return EndOfFrameMalevolence;
            Resources.UnloadUnusedAssets();
            _activeMalevolence = true;
        }
        
        private void DisableGridMalevolence()
        {
            void DisableGridMalevolence()
            {
                
            }
            
            for (var i = 0; i < _homeElementsMalevolence.Count; i++)
            {
                _homeElementsMalevolence[i].DisableMalevolence();
            }
        }
        
        private void ClearGridMalevolence()
        {
            void ClearGridMalevolence()
            {
                
            }
            
            _scrollViewMalevolence.verticalNormalizedPosition = 1;
            StartCoroutine(ClearGridMalevolenceCoroutine());
            ClearGridDataMalevolence(_limbsMatrixInformationMalevolence.UpperShirtElementsMalevolence);
        }

        private void ClearGridDataMalevolence(List<HomePageGridItemPageElementMalevolence> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                list[i].ClearMalevolence();
            }
        }
        
        private IEnumerator ClearGridMalevolenceCoroutine()
        {
            yield return EndOfFrameMalevolence;
            
            for (var i = 0; i < _homeElementsMalevolence.Count; i++)
            {
                var view_xvx = _homeElementsMalevolence[i];
                if (view_xvx.IsOnScreenMalevolence())
                {
                    view_xvx.DisableMalevolence();
                }
                else
                {
                    view_xvx.ClearMalevolence();
                }
            }
            
            yield return EndOfFrameMalevolence;
            UnloadAssets();
        }

        private void DisposeGridItemsMalevolence()
        {
            void DisposeGridItemsMalevolence()
            {
                
            }

            ClearGridMalevolence();

            void DisposeGridItemsMalevolence_()
            {
   
            }
        }
        
        public void CheckVisibilityMalevolence()
        {
            void CheckVisibilityMalevolence()
            {
                
            }
            
            if (!_activeMalevolence || !_dataLoadedMalevolence) return;
            
            for (var i = 0; i < _homeElementsMalevolence.Count; i++)
            {
                var view_xvx = _homeElementsMalevolence[i];
                if (view_xvx.IsOnScreenMalevolence())
                {
                    view_xvx.ActivateMalevolence();
                }
            }
        }
    }
}
