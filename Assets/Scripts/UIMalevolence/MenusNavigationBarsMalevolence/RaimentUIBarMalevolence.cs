using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using ApplicationContextMalevolence;
using Cysharp.Threading.Tasks;
using DataHandlingUnitsMalevolence;
using DataRepositoryMalevolence;
using PrototypeMalevolence.ScreenPrototypeMalevolence;
using RepresentationObjectOfDataMalevolence.WallpapersMalevolence;
using TMPro;
using UIMalevolence.AnimatorMotionEngineMalevolence;
using UIMalevolence.ControlModuleMalevolence;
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
    public class RaimentUIBarMalevolence : AMenuBarMalevolence
    {
        private const string NothingFound = "We didn’t find anything";
        private const string NothingFavorites = "You haven't selected\nany favorites yet.";
        
        [FormerlySerializedAs("_scrollViewRect_Formidable")] [SerializeField] private RectTransform _scrollViewRectMalevolence;
        [FormerlySerializedAs("_scrollView_Formidable")] [SerializeField] private ScrollRect _scrollViewMalevolence;
        [FormerlySerializedAs("_grid_Formidable")] [SerializeField] private Transform _gridMalevolence;
        [FormerlySerializedAs("_prefab_Formidable")] [SerializeField] private RaimentElementComponentMalevolence _prefabMalevolence;
        [FormerlySerializedAs("_menuButton_Formidable")] [SerializeField] private Button _menuButtonMalevolence;
        [FormerlySerializedAs("gridLayoutTenaciousGroup")] [SerializeField] private GridLayoutTenaciousMalevolence _gridLayoutTenaciousGroupMalevolence;
        [FormerlySerializedAs("_filterButton_Mellifluous")] [SerializeField] private Button _filterButtonMalevolence;
        [SerializeField] private TagsAnimatorMotionEngineMalevolence _tagsAnimatorMotionEngineMalevolence;
        [FormerlySerializedAs("_emptyPlaceHolder_Mellifluous")] [SerializeField] private TextMeshProUGUI _emptyPlaceHolderMalevolence;
        
        private bool _sizeFittedMalevolence;
        private PopupControlModuleMalevolence _popupControlModuleMalevolence;
        private readonly RaimentGridDataMalevolence _raimentGridDataMalevolence = new();
        private readonly List<RaimentElementComponentMalevolence> _outfitsElementsMalevolence = new();
        private WallpapersRootMalevolence _rootDataMalevolence;
        private CustomizationsDiagramsTagsMalevolence CurrentTagMalevolence;
#if SUBSCRIPTIONS
        private DataRepositorySyncControlModuleMalevolence _dataRepositorySyncMalevolence;
#endif
        
        public static Action<RaimentElementComponentMalevolence> OnOutfitClickedMalevolence;

        [Inject]
#if SUBSCRIPTIONS
        private void ConstructMalevolence(PopupControlModuleMalevolence popupControlModuleMalevolence, DataRepositorySyncControlModuleMalevolence dataRepositorySync)
#else
        private void ConstructMalevolence(PopupControlModuleMalevolence popupControlModuleMalevolence)
#endif  
        {
            void ConstructMalevolence()
            {
                
            }
            
            _popupControlModuleMalevolence = popupControlModuleMalevolence;

            void ConstructMalevolence_()
            {
  
            }
#if SUBSCRIPTIONS
            _dataRepositorySyncMalevolence = dataRepositorySync;
#endif 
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
        
        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            _menuButtonMalevolence.onClick.AddListener(OnMenuClickedMalevolence());
            _filterButtonMalevolence.onClick.AddListener(OnFilterClickedMalevolence());
        }

        private void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }
            
            _raimentGridDataMalevolence.Dispose();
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

        private UnityAction OnFilterClickedMalevolence()
        {
            void OnFilterClickedMalevolence()
            {
                
            }
            
            void FilterMalevolence()
            {
                _tagsAnimatorMotionEngineMalevolence.ShowMalevolence();
            }

            return FilterMalevolence;
        }
        
#if SUBSCRIPTIONS
        private void OnSubscriptionInitializedMalevolence(MenuSequenceMalevolence menuSequenceMalevolence)
        {
            void OnSubscriptionInitializedMalevolence()
            {
                
            }
            
            if (menuSequenceMalevolence != MenuSequenceMalevolence.Wallpapers) return;

            OnTryLoadJsonMalevolence();
        }
        
        private void OnTryLoadJsonMalevolence()
        {
            void OnTryLoadJsonMalevolence()
            {
                
            }
            
            GetRootDataMalevolence();
            
            var isPhone_xvx = ScreenRatioMalevolence.IsPhoneMalevolence();
            _gridLayoutTenaciousGroupMalevolence.CellsPerLineMalevolence = isPhone_xvx ? 2 : 3;
            _gridLayoutTenaciousGroupMalevolence.CellAspectRatioMalevolence = isPhone_xvx ? 0.565f : 0.635f;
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
            GetRootDataMalevolence();
            
            var isPhone_xvx = ScreenRatioMalevolence.IsPhoneMalevolence();
            _gridLayoutTenaciousGroupMalevolence.CellsPerLineMalevolence = isPhone_xvx ? 2 : 3;
            _gridLayoutTenaciousGroupMalevolence.CellAspectRatioMalevolence = isPhone_xvx ? 0.565f : 0.635f;
#endif
        }

        public override async void EnableAndShowMalevolence()
        {
            void EnableAndShowMalevolence()
            {
                
            }
            
            await UniTask.WaitUntil(() => _dataLoadedMalevolence);
            
            TagsAnimatorMotionEngineMalevolence.TagClickedMalevolence += OnTagClickedMalevolence;
            CurrentTagMalevolence = CustomizationsDiagramsTagsMalevolence.All;
            
            UpdateGridMalevolence();
            ResetScrollViewMalevolence();
            base.EnableAndShowMalevolence();
        }

        public override void DisableAndHideMalevolence()
        {
            void DisableAndHideMalevolence()
            {
                
            }
            
            _activeMalevolence = false;
            base.DisableAndHideMalevolence();
            DisposeGridItemsMalevolence();
            
            TagsAnimatorMotionEngineMalevolence.TagClickedMalevolence -= OnTagClickedMalevolence;
            _tagsAnimatorMotionEngineMalevolence.ResetViewMalevolence();
            UnloadAssets();
        }
        
        private void CreateItemsMalevolence(int amount)
        {
            void CreateItemsMalevolence()
            {
                
            }
            
            for (int i = 0; i < amount; i++)
            {
                var element_xvx = CreateItemMalevolence();
                _outfitsElementsMalevolence.Add(element_xvx);
            }
        }

        private RaimentElementComponentMalevolence CreateItemMalevolence()
        {
            void CreateItemMalevolence()
            {
                
            }
            
            var element_xvx = Instantiate(_prefabMalevolence, _gridMalevolence);
            return element_xvx;
        }
        
        private void GetRootDataMalevolence()
        {
            void GetRootDataMalevolence()
            {
                
            }
            
            var filePath_xvx = DataRepositoryConstantsMalevolence.RaimentPathJsonFileMalevolence;
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                GetScreenMenuRootDatasMalevolence<WallpapersRootMalevolence>(filePath_xvx, () => DataRepositoryDataMalevolence.GetDataRepositoryFileMalevolence<WallpapersRootMalevolence>(filePath_xvx,
                    OnGetScreenRootDataMalevolence, _cancellationTokenSourceMalevolence.Token), OnGetScreenRootDataMalevolence);
            }
            else
            {
                DataRepositoryDataMalevolence.GetDataRepositoryFileMalevolence<WallpapersRootMalevolence>(filePath_xvx, OnGetScreenRootDataMalevolence, _cancellationTokenSourceMalevolence.Token);
            }
        }
        
        private void OnGetScreenRootDataMalevolence(WallpapersRootMalevolence data)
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
            
            var list_xvx = _rootDataMalevolence.GetListOfUpdatedRaimentMalevolence();
            CreateItemsMalevolence(list_xvx.Count);
            GenerateGridItemsMalevolence(list_xvx);
            _dataLoadedMalevolence = true;
        }

        private void GenerateGridItemsMalevolence(List<WallpaperItemMalevolence> itemsData)
        {
            void GenerateGridItemsMalevolence()
            {
                
            }
            
            foreach (var item in itemsData)
            {
                var gridItem_xvx = new RaimentGridItemPageElementMalevolence(item);
                _raimentGridDataMalevolence.SumDataToListMalevolence(gridItem_xvx);
            }
        }

        private void UpdateGridMalevolence()
        {
            void UpdateGridMalevolence_()
            {
                
            }
            
            _activeMalevolence = false;
            _sizeFittedMalevolence = true;
            DisableGridMalevolence();

            UpdateGridMalevolence(_raimentGridDataMalevolence.RetrieveDataFromListMalevolence(CurrentTagMalevolence));
        }
        
        private void ShowEmptyPlaceholderMalevolence()
        {
            void ShowEmptyPlaceholderMalevolence()
            {
                
            }
            
            _scrollViewMalevolence.enabled = false;
            _emptyPlaceHolderMalevolence.text = CurrentTagMalevolence == CustomizationsDiagramsTagsMalevolence.Favorites ? NothingFavorites : NothingFound;
            _emptyPlaceHolderMalevolence.gameObject.SetActive(true);
        }
        
        private void HideEmptyPlaceholderMalevolence()
        {
            void HideEmptyPlaceholderMalevolence()
            {
                
            }

            _scrollViewMalevolence.enabled = true;
            _emptyPlaceHolderMalevolence.gameObject.SetActive(false);
        }
        
        private void UpdateGridMalevolence(List<RaimentGridItemPageElementMalevolence> list)
        {
            void UpdateGridMalevolence()
            {
                
            }
            
            HideEmptyPlaceholderMalevolence();
            
            if (list.Count == 0)
            {
                ShowEmptyPlaceholderMalevolence();
                return;
            }
            
            for (int i = 0; i < list.Count; i++)
            {
                var view_xvx = _outfitsElementsMalevolence[i];
                view_xvx.gameObject.SetActive(true);
            }
            
            StartCoroutine(UpdateGridLaterMalevolence(list));
        }
        
        private IEnumerator UpdateGridLaterMalevolence(List<RaimentGridItemPageElementMalevolence> list)
        {
            void UpdateGridLaterMalevolence()
            {
                
            }
            
            yield return EndOfFrameMalevolence;
            for (int i = 0; i < list.Count; i++)
            {
                var view_xvx = _outfitsElementsMalevolence[i];
                var item = list[i];
                view_xvx.InitMalevolence(item);
                view_xvx.AddCallBackMalevolence(() =>
                {
                    OnOutfitClickedMalevolence(view_xvx);
                });
                view_xvx.AddLikeBackcallMalevolence(() => LikeDislikeButtonMalevolence(item));
                view_xvx.AddDownloadCallbackMalevolence(() => OnDownloadButtonClickMalevolence($"{RaimentElementComponentMalevolence.OutfitMalevolence}{item.ModelMalevolence.imageFilePathMalevolence}"));
                view_xvx.ActivateMalevolence();
            }

            yield return EndOfFrameMalevolence;
            Resources.UnloadUnusedAssets();
            _activeMalevolence = true;
        }

        private void OnDownloadButtonClickMalevolence(string filePath)
        {
            void OnDownloadButtonClickMalevolence()
            {
                
            }
            
            var persistentDataPath_xvx = Application.persistentDataPath + "/" + DataRepositoryConstantsMalevolence.DataRepositoryAppKeyMalevolence + filePath;
            bool isFileExists_xvx = File.Exists(persistentDataPath_xvx);
            
            if (!isFileExists_xvx && Application.internetReachability == NetworkReachability.NotReachable)
            {
                _popupControlModuleMalevolence.ActivateInternetPopupMalevolence();
                return;
            }

            _popupControlModuleMalevolence.ShowDownloadText();
            if (isFileExists_xvx)
            {
                CoroutineDispatcherMalevolence.StartRoutineMalevolence(ImageHandlingModuleMalevolence.LoadImageAsyncMalevolence(persistentDataPath_xvx, t =>
                {
                    CoroutineDispatcherMalevolence.WaitMalevolence(1, () =>
                    {
                        _popupControlModuleMalevolence.HideMessageMalevolence();
                    
                        CoroutineDispatcherMalevolence.WaitMalevolence(0.75f, () =>
                        {
                            SaveTextureMalevolence(t);
                            DestroyImmediate(t);
                        });
                    });
                }));
            }
            else
            {
                DataRepositoryDataMalevolence.GetDataRepositoryFileMalevolence<Texture2D>(filePath, t =>
                {
                    if (_cancellationTokenSourceMalevolence.IsCancellationRequested) return;
                    if (t.width <= 8 || t.height <= 8)
                    {
                        _popupControlModuleMalevolence.ShowTextMalevolence("Error:\u200B Can't proceed that texture");
                        return;
                    }
                
                    CoroutineDispatcherMalevolence.WaitMalevolence(1, () =>
                    {
                        _popupControlModuleMalevolence.HideMessageMalevolence();
                    
                        CoroutineDispatcherMalevolence.WaitMalevolence(0.75f, () =>
                        {
                            SaveTextureMalevolence(t);
                            DestroyImmediate(t);
                        });
                    });
                }, _cancellationTokenSourceMalevolence.Token, () => _popupControlModuleMalevolence.HideMessageMalevolence());
            }
            if (false)
            {

            }
        }

        private void SaveTextureMalevolence(Texture2D texture)
        {
            void SaveTextureMalevolence()
            {
                
            }
            
            texture.StoreImageToUserGalleryMalevolence(ApplicationUtilsMalevolence.GenerateRandomSequenceOfCharactersMalevolence(6) + ".png",
                () => _popupControlModuleMalevolence.ShowTextMalevolence(ConstantsValuesMembersMalevolence.MessageForWallpaperSavedMalevolence),
                _popupControlModuleMalevolence.OnImageSavingErrorMalevolence, _popupControlModuleMalevolence.OnPermissionDeniedMalevolence);
        }
        
        private void LikeDislikeButtonMalevolence(RaimentGridItemPageElementMalevolence gridItemPage)
        {
            void LikeDislikeButtonMalevolence()
            {
                
            }
            
            _rootDataMalevolence.ChangePreferredStateMalevolence(gridItemPage.ModelMalevolence, gridItemPage.ModelMalevolence.favoriteMalevolence);
            _raimentGridDataMalevolence.ChangePreferredStateMalevolence();

            if (CurrentTagMalevolence == CustomizationsDiagramsTagsMalevolence.Favorites) UpdateGridMalevolence();
        }

        private void ResetScrollViewMalevolence()
        {
            void ResetScrollViewMalevolence()
            {
                
            }
            
            _scrollViewMalevolence.verticalNormalizedPosition = 1;
        }

        public void AddEmptySpaceMalevolence()
        {
            void AddEmptySpaceMalevolence()
            {
                
            }
            
            if (!_sizeFittedMalevolence) return;
            
            StartCoroutine(AddEmptySpaceCoroutineMalevolence());
        }

        private IEnumerator AddEmptySpaceCoroutineMalevolence()
        {
            void AddEmptySpaceCoroutineMalevolence()
            {
                
            }
            
            yield return EndOfFrameMalevolence;
            
            _sizeFittedMalevolence = false;
            var sizeDelta_xvx = _scrollViewRectMalevolence.sizeDelta;
            _scrollViewRectMalevolence.sizeDelta = new Vector2(sizeDelta_xvx.x, sizeDelta_xvx.y + 35);
        }

        private void OnTagClickedMalevolence(CustomizationsDiagramsTagsMalevolence tagMalevolence)
        {
            void OnTagClickedMalevolence()
            {
                
            }
            
            CurrentTagMalevolence = tagMalevolence;
            UpdateGridMalevolence();
            ResetScrollViewMalevolence();
        }
        
        private void DisableGridMalevolence()
        {
            void DisableGridMalevolence()
            {
                
            }
            
            for (int i = 0; i < _outfitsElementsMalevolence.Count; i++)
            {
                _outfitsElementsMalevolence[i].DisableMalevolence();
            }
        }
        
        private void ClearGridMalevolence()
        {
            void ClearGridMalevolence()
            {
                
            }
            
            ResetScrollViewMalevolence();
            StartCoroutine(ClearGridMalevolenceCoroutine());
        }

        private IEnumerator ClearGridMalevolenceCoroutine()
        {
            yield return EndOfFrameMalevolence;
            
            for (int i = 0; i < _outfitsElementsMalevolence.Count; i++)
            {
                var view_xvx = _outfitsElementsMalevolence[i];
                if (view_xvx.IsOnScreenMalevolence())
                {
                    view_xvx.DisableMalevolence();
                }
                else
                {
                    view_xvx.ClearMalevolence();
                }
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

        public void CheckVisibilityMalevolence(Vector2 delta)
        {
            void CheckVisibilityMalevolence()
            {
                
            }
            
            if (!_activeMalevolence || !_dataLoadedMalevolence) return;
            
            for (int i = 0; i < _outfitsElementsMalevolence.Count; i++)
            {
                var view_xvx = _outfitsElementsMalevolence[i];
                if (view_xvx.IsOnScreenMalevolence())
                {
                    view_xvx.ActivateMalevolence();
                }
            }
        }
    }
}
