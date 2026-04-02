using System.Collections;
using System.Collections.Generic;
using ApplicationContextMalevolence;
using Cysharp.Threading.Tasks;
using DataHandlingUnitsMalevolence;
using DataRepositoryMalevolence;
using InteractiveEntertainmentMalevolence;
using PrototypeMalevolence;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using PrototypeMalevolence.ScreenPrototypeMalevolence;
using RepresentationObjectOfDataMalevolence.StyleCollectionMalevolence;
using UIMalevolence.AnimatorMotionEngineMalevolence;
using UIMalevolence.ControlModuleMalevolence;
using UIMalevolence.DropdownExpansionMalevolence;
using UIMalevolence.ElementComponentsMalevolence;
using UIMalevolence.EnumerationMalevolence;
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
    public class StyleCollectionUIBarMalevolence : AMenuBarMalevolence
    {
        [FormerlySerializedAs("_prefab_Erudite")] [SerializeField] private StyleCollectionElementComponentMalevolence _prefabMalevolence;
        [FormerlySerializedAs("_grid_Erudite")] [SerializeField] private Transform _gridMalevolence;
        [FormerlySerializedAs("_menuButton_Erudite")] [SerializeField] private Button _menuButtonMalevolence;
        [FormerlySerializedAs("_saveButton_Erudite")] [SerializeField] private Button _saveButtonMalevolence;
        [SerializeField] private CanvasGroup _saveButtonCanvas;
        [FormerlySerializedAs("_scrollView_Erudite")] [SerializeField] private ScrollRect _scrollViewMalevolence;
        [FormerlySerializedAs("_genderSelector_Erudite")] [SerializeField] private AThreeButtonAnimatorMotionEngineMalevolence _genderSelectorMalevolence;
        [FormerlySerializedAs("_clothSelector_Erudite")] [SerializeField] private LookbookPulldownMalevolenceListMalevolence _clothSelectorMalevolence;

        private byte _applyCount;
        private AvatarsControlModuleMalevolence _avatarsControlModuleMalevolence;
        private BackdropControlModuleMalevolence _backdropControlModuleMalevolence;
        private PopupControlModuleMalevolence _popupControlModuleMalevolence;
        private StyleCollectionItemMalevolence _selectedStyleCollectionItemMalevolence;
        private Texture2D _selectedTextureMalevolence;
        private StyleCollectionRootMalevolence _rootDataMalevolence;
        private readonly LimbsMatrixInformationMalevolence<StyleCollectionGridItemPageElementMalevolence> _limbsMatrixInformationMalevolence = new();
        private readonly List<StyleCollectionElementComponentMalevolence> _lookbookElementsMalevolence = new();
#if SUBSCRIPTIONS
        private DataRepositorySyncControlModuleMalevolence _dataRepositorySyncMalevolence;
#endif

        [Inject]
#if SUBSCRIPTIONS
        private void ConstructMalevolence(AvatarsControlModuleMalevolence avatarsControlModuleMalevolence, BackdropControlModuleMalevolence backdropControlModuleMalevolence,
                               PopupControlModuleMalevolence popupControlModulesMalevolence, DataRepositorySyncControlModuleMalevolence dataRepositorySync)
#else
        private void ConstructMalevolence(AvatarsControlModuleMalevolence avatarsControlModuleMalevolence,
                                       BackdropControlModuleMalevolence backdropControlModuleMalevolence,
                                       PopupControlModuleMalevolence popupControlModulesMalevolence)
#endif   
        {
            void ConstructMalevolence()
            {
                
            }
            
            _avatarsControlModuleMalevolence = avatarsControlModuleMalevolence;
            _backdropControlModuleMalevolence = backdropControlModuleMalevolence;
            _popupControlModuleMalevolence = popupControlModulesMalevolence;
#if SUBSCRIPTIONS
            _dataRepositorySyncMalevolence = dataRepositorySync;
#endif   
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
            
            int GenerateRandomNumberMalevolence(int min, int max)
            {
                var rnd_xvx = new System.Random();
                int randomNumber_xvx = rnd_xvx.Next(min, max);
                return randomNumber_xvx + 2 * (randomNumber_xvx % 3 == 0 ? 1 : -1);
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
        
        private UnityAction OnSaveClickedMalevolence()
        {
            void OnSaveClickedMalevolence()
            {
                
            }
            
            void SaveMalevolence()
            {
                if (_selectedStyleCollectionItemMalevolence == null)
                {
                    _popupControlModuleMalevolence.ShowTextMalevolence(ConstantsValuesMembersMalevolence.PleaseSelectAnItemFirstMalevolence);
                    return;
                }

                if (_selectedTextureMalevolence == null)
                {
                    _popupControlModuleMalevolence.ActivateInternetPopupMalevolence();
                    _popupControlModuleMalevolence.ShowInternetAlertMalevolence();
                    return;
                }
                
                _selectedTextureMalevolence.StoreImageToUserGalleryMalevolence(ApplicationUtilsMalevolence.GenerateRandomSequenceOfCharactersMalevolence(6) + ".png",
                    () => _popupControlModuleMalevolence.ShowAlertMalevolence(ConstantsValuesMembersMalevolence.MessageForFileSavedLookbookHeaderMalevolence,
                        ScreenRatioMalevolence.IsPhoneMalevolence() ? ConstantsValuesMembersMalevolence.MessageForFileSavedOnIphoneLookbookDescription :
                            ConstantsValuesMembersMalevolence.MessageForFileSavedOnIpadLookbookDescription, "Cancel"), _popupControlModuleMalevolence.OnImageSavingErrorMalevolence, _popupControlModuleMalevolence.OnPermissionDeniedMalevolence);
            }

            return SaveMalevolence;
        }

        private void ShowCharacterMalevolence(RobotGenderMalevolence genderMalevolence)
        {
            void ShowCharacterMalevolence()
            {
                
            }
            
            _avatarsControlModuleMalevolence.ShowMalevolence(genderMalevolence, RobotStateOfAnimationMalevolence.Walk);
        }

#if SUBSCRIPTIONS
        private void OnSubscriptionInitializedMalevolence(MenuSequenceMalevolence menuSequenceMalevolence)
        {
            void OnSubscriptionInitializedMalevolence()
            {
                
            }
            
            if (menuSequenceMalevolence != MenuSequenceMalevolence.Lookbook) return;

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
            
            _menuButtonMalevolence.onClick.AddListener(OnMenuClickedMalevolence());
            _saveButtonMalevolence.onClick.AddListener(OnSaveClickedMalevolence());
            
#if SUBSCRIPTIONS
            _dataRepositorySyncMalevolence.JsonLoadedMalevolence += OnSubscriptionInitializedMalevolence;
            _dataRepositorySyncMalevolence.TryLoadJsonMalevolence += OnTryLoadJsonMalevolence;
#else
            GetScreenRootDataMalevolence();
#endif
        }

        private void CreateItemsMalevolence(int amount)
        {
            void CreateItemsMalevolence()
            {
                
            }
            
            for (int i = 0; i < amount; i++)
            {
                var element_xvx = CreateItemMalevolence();
                _lookbookElementsMalevolence.Add(element_xvx);
            }
        }

        private StyleCollectionElementComponentMalevolence CreateItemMalevolence()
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
            
            _avatarsControlModuleMalevolence.ShowMalevolence(RobotGenderMalevolence.Girl);
            _avatarsControlModuleMalevolence.ResetMaterialMalevolence();
            _backdropControlModuleMalevolence.EnableStyleCollectionMalevolence();
            UpdateGridMalevolence(RobotLimbPartMalevolence.Pants);
            _genderSelectorMalevolence.InitMalevolence();
            _clothSelectorMalevolence.InitMalevolence();
            LookbookPulldownMalevolenceListMalevolence.FilterClickedMalevolence += UpdateGridMalevolence;
            ViewSelectorAnimatorMotionEngineMalevolence.ViewSelectorClickedMalevolence += ShowCharacterMalevolence;
            StyleCollectionElementComponentMalevolence.LookbookClickedAgainMalevolence += ClearCharacter;
            base.EnableAndShowMalevolence();
        }

        public override void DisableAndHideMalevolence()
        {
            void DisableAndHideMalevolence()
            {
                
            }
            
            base.DisableAndHideMalevolence();
            LookbookPulldownMalevolenceListMalevolence.FilterClickedMalevolence -= UpdateGridMalevolence;
            ViewSelectorAnimatorMotionEngineMalevolence.ViewSelectorClickedMalevolence -= ShowCharacterMalevolence;
            StyleCollectionElementComponentMalevolence.LookbookClickedAgainMalevolence -= ClearCharacter;
            _avatarsControlModuleMalevolence.DisableEveryoneMalevolence();
            _backdropControlModuleMalevolence.DisableEverythingMalevolence();
            DisposeGridItemsMalevolence();
            UnloadAssets();
        }
        
        private void GetScreenRootDataMalevolence()
        {
            void GetScreenRootDataMalevolence()
            {
                
            }
            
            var filePath_xvx = DataRepositoryConstantsMalevolence.StyleCollectionPathJsonFileMalevolence;

            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                GetScreenMenuRootDatasMalevolence<StyleCollectionRootMalevolence>(filePath_xvx, () => DataRepositoryDataMalevolence.GetDataRepositoryFileMalevolence<StyleCollectionRootMalevolence>(filePath_xvx,
                    OnGetScreenRootDataMalevolence, _cancellationTokenSourceMalevolence.Token), OnGetScreenRootDataMalevolence);
            }
            else
            {
                DataRepositoryDataMalevolence.GetDataRepositoryFileMalevolence<StyleCollectionRootMalevolence>(filePath_xvx, OnGetScreenRootDataMalevolence, _cancellationTokenSourceMalevolence.Token);
            }
        }
        
        private void OnGetScreenRootDataMalevolence(StyleCollectionRootMalevolence data)
        {
            void OnGetScreenRootDataMalevolence()
            {
                
            }
            
            if (data == null) return;
            if (_cancellationTokenSourceMalevolence.IsCancellationRequested) return;
            
            _rootDataMalevolence = data;
            StartCoroutine(CreateAllItemsMalevolence());
        }

        private IEnumerator CreateAllItemsMalevolence()
        {
            void CreateAllItemsMalevolence()
            {
                
            }
            
            yield return null;
            
            var amount_xvx = Mathf.Max(Mathf.Max(_rootDataMalevolence.listOfPantsOfStyleCollectionMalevolence.Count, _rootDataMalevolence.listOfTshirtsOfStyleCollectionMalevolence.Count),
                _rootDataMalevolence.listOfShirtsOfStyleCollectionMalevolence.Count);
            CreateItemsMalevolence(amount_xvx);
            _dataLoadedMalevolence = true;
        }
        
        private void ClearCharacter()
        {
            _saveButtonCanvas.alpha = 0.8f;
            _saveButtonCanvas.interactable = false;
            _saveButtonCanvas.blocksRaycasts = false;
            _selectedStyleCollectionItemMalevolence = null;
            _avatarsControlModuleMalevolence.ResetMaterialMalevolence();
            UnloadAssets();
        }
        
        private void GenerateGridItemsMalevolence(RobotLimbPartMalevolence bodyPartMalevolence)
        {
            void GenerateGridItemsMalevolence()
            {
                
            }
            
            foreach (var item in _rootDataMalevolence.ReceivePartOfBodyMalevolence(bodyPartMalevolence))
            {
                var gridItem_xvx = new StyleCollectionGridItemPageElementMalevolence(item);
                _limbsMatrixInformationMalevolence.AddToDataListMalevolence(gridItem_xvx, bodyPartMalevolence);
            }
        }

        private void OnElementClickedMalevolence(StyleCollectionGridItemPageElementMalevolence gridItemPage, RobotLimbPartMalevolence bodyPartMalevolence)
        {
            void OnElementClickedMalevolence()
            {
                
            }
            
            _saveButtonCanvas.alpha = 1;
            _saveButtonCanvas.interactable = true;
            _saveButtonCanvas.blocksRaycasts = true;
            _selectedStyleCollectionItemMalevolence = gridItemPage.ModelMalevolence;
            gridItemPage.ObtainTextureMalevolence(t =>
            {
                _selectedTextureMalevolence = t;
                _avatarsControlModuleMalevolence.fabricAvatarMalevolence.ApplyCurrentRobotBodyPartMalevolence(bodyPartMalevolence);
                _avatarsControlModuleMalevolence.ApplyTextureOfMaterialsMalevolence(_selectedTextureMalevolence.ResizeImageMalevolence(
                    RobotTexturePartsMalevolence.DoubleImageSizeMalevolence.x, RobotTexturePartsMalevolence.DoubleImageSizeMalevolence.y));
                UnloadUnusedAssets();
            });
        }

        private void UnloadUnusedAssets()
        {
            if (_applyCount >= 5)
            {
                UnloadAssets();
                _applyCount = 0;
            }
            else
            {
                _applyCount++;
            }
        }

        private void UpdateGridMalevolence(RobotLimbPartMalevolence bodyPartMalevolence)
        {
            void UpdateGridMalevolence()
            {
                
            }
            
            _saveButtonCanvas.alpha = 0.8f;
            _saveButtonCanvas.interactable = false;
            _saveButtonCanvas.blocksRaycasts = false;
            
            DisableGridMalevolence();

            if (_limbsMatrixInformationMalevolence.RetrieveListOfDataMalevolence(bodyPartMalevolence).Count == 0)
            {
                GenerateGridItemsMalevolence(bodyPartMalevolence);
            }

            for (int i = 0; i < _limbsMatrixInformationMalevolence.RetrieveListOfDataMalevolence(bodyPartMalevolence).Count; i++)
            {
                var view_xvx = _lookbookElementsMalevolence[i];
                view_xvx.gameObject.SetActive(true);
            }

            _scrollViewMalevolence.horizontalNormalizedPosition = 0;
            StartCoroutine(UpdateGridLaterMalevolence(_limbsMatrixInformationMalevolence.RetrieveListOfDataMalevolence(bodyPartMalevolence), bodyPartMalevolence));
        }

        private IEnumerator UpdateGridLaterMalevolence(List<StyleCollectionGridItemPageElementMalevolence> list, RobotLimbPartMalevolence bodyPartMalevolence)
        {
            void UpdateGridLaterMalevolence()
            {
                
            }
            
            yield return EndOfFrameMalevolence;
            for (int i = 0; i < list.Count; i++)
            {
                var view_xvx = _lookbookElementsMalevolence[i];
                var item = list[i];
                view_xvx.InitMalevolence(item);
                if (false)
                {

                }
                view_xvx.AddCallBackMalevolence(() => OnElementClickedMalevolence(item, bodyPartMalevolence));
                view_xvx.ActivateButtonMalevolence();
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
            
            for (int i = 0; i < _lookbookElementsMalevolence.Count; i++)
            {
                _lookbookElementsMalevolence[i].DisableMalevolence();
            }
        }
        
        private void ClearGridMalevolence()
        {
            void ClearGridMalevolence()
            {
                
            }
            
            DisableGridMalevolence();

            ClearGridDataMalevolence(_limbsMatrixInformationMalevolence.BottomPantsElementsMalevolence);
            ClearGridDataMalevolence(_limbsMatrixInformationMalevolence.UpperShirtElementsMalevolence);
            ClearGridDataMalevolence(_limbsMatrixInformationMalevolence.MiddleTShirtElementsMalevolence);
        }

        private void ClearGridDataMalevolence(List<StyleCollectionGridItemPageElementMalevolence> list)
        {
            void ClearGridDataMalevolence()
            {
                
            }
            
            for (int i = 0; i < list.Count; i++)
            {
                list[i].ClearMalevolence();
            }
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
            
            for (int i = 0; i < _lookbookElementsMalevolence.Count; i++)
            {
                var view_xvx = _lookbookElementsMalevolence[i];
                if (view_xvx.IsOnScreenMalevolence())
                {
                    view_xvx.ActivateMalevolence();
                }
            }
        }
        
        public void SetCursorMalevolence(CursorMode cursorType)
        {
            void SetCursorMalevolence()
            {
                
            }
            
            Cursor.SetCursor(null, Vector2.zero, cursorType);
        }
    }
}
