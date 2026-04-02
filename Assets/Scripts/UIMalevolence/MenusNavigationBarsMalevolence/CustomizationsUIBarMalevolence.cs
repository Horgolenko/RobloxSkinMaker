using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using DataRepositoryMalevolence;
using PrototypeMalevolence.ScreenPrototypeMalevolence;
using RepresentationObjectOfDataMalevolence.CustomizationsMalevolence;
using UIMalevolence.AnimatorMotionEngineMalevolence;
using UIMalevolence.ControlModuleMalevolence;
using UIMalevolence.ElementComponentsMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UIMalevolence.SearchScanMalevolence;
using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using Zenject;
#if SUBSCRIPTIONS
#endif

namespace UIMalevolence.MenusNavigationBarsMalevolence
{
    public class CustomizationsUIBarMalevolence : ACustomizationDiagramsUIBarMalevolence
    {
        private CustomizationsRootMalevolence _customizationsRootMalevolenceData;
        private readonly CustomizationsGridDataMalevolence _customizationsGridDataMalevolence = new();
#if SUBSCRIPTIONS
        private DataRepositorySyncControlModuleMalevolence _dataRepositorySyncMalevolence;
#endif

        public static Action<CustomizationsElementComponentMalevolence> OnModClickedMalevolence;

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
            
            PopupControlModuleMalevolence = popupControlModuleMalevolence;

            void ConstructMalevolence_()
            {

            }
#if SUBSCRIPTIONS
            _dataRepositorySyncMalevolence = dataRepositorySync;
#endif
        }
        
        public void LoadSceneMalevolence(string sceneName)
        {
            void LoadSceneMalevolence()
            {
                
            }
            
            SceneManager.LoadScene(sceneName);

            void LoadSceneMalevolence_()
            {

            }
        }
        
        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }

            _menuButtonMalevolence.onClick.AddListener(OnMenuClickedMalevolence());
            _filterButtonMalevolence.onClick.AddListener(OnFilterClickedMalevolence());

            void AwakeMalevolence_()
            {
                
            }
        }

        private void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }
            
            _customizationsGridDataMalevolence.Dispose();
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
                tagsAnimatorMotionEngineMalevolence.ShowMalevolence();
            }

            return FilterMalevolence;
        }
        
        public void ReloadSceneMalevolence()
        {
            void ReloadSceneMalevolence()
            {
                
            }
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

            void ReloadSceneMalevolence_()
            {
    
            }
        }
        
        protected override void InitMalevolence()
        {
            void InitMalevolence()
            {
                
            }
            
            if (_initializedMalevolence) return;

            _initializedMalevolence = true;

#if SUBSCRIPTIONS
            _dataRepositorySyncMalevolence.JsonLoadedMalevolence += OnSubscriptionInitializedMalevolence;
            _dataRepositorySyncMalevolence.TryLoadJsonMalevolence += OnTryLoadJsonMalevolence;
#else
            GetModsRootDataMalevolence();
            
            var isPhone_xvx = ScreenRatioMalevolence.IsPhoneMalevolence();
            gridLayoutTenaciousGroup.CellsPerLineMalevolence = isPhone_xvx ? 2 : 3;
            gridLayoutTenaciousGroup.CellAspectRatioMalevolence = isPhone_xvx ? 0.568f : 0.635f;
#endif
        }

        public override async void EnableAndShowMalevolence()
        {
            void EnableAndShowMalevolence()
            {
                
            }
            
            await UniTask.WaitUntil(() => _dataLoadedMalevolence);
            
            scanViewMalevolence.SubscribeMalevolence();
            TagsAnimatorMotionEngineMalevolence.TagClickedMalevolence += OnTagClickedMalevolence;
            ScanActionsMalevolence.GetSearchResultMalevolence += UpdateSearchMalevolence;
            ScanActionsMalevolence.SearchClearedMalevolence += OnSearchClearedMalevolence;
            
            CurrentTagMalevolenceMellifluous = CustomizationsDiagramsTagsMalevolence.All;
            ResetScrollViewMalevolence();
            UpdateGridMalevolence();
            tagsAnimatorMotionEngineMalevolence.SubscribeMalevolence();
            base.EnableAndShowMalevolence();
        }

        private void GetModsRootDataMalevolence()
        {
            void GetModsRootDataMalevolence()
            {
                
            }
            
            var filePath_xvx = $"{DataRepositoryConstantsMalevolence.CustomizationsPathJsonFileMalevolence}";

            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                GetScreenMenuRootDatasMalevolence<CustomizationsRootMalevolence>(filePath_xvx, () => DataRepositoryDataMalevolence.GetDataRepositoryFileMalevolence<CustomizationsRootMalevolence>(filePath_xvx,
                    OnGetScreenRootDataMalevolence, _cancellationTokenSourceMalevolence.Token), OnGetScreenRootDataMalevolence);
            }
            else
            {
                DataRepositoryDataMalevolence.GetDataRepositoryFileMalevolence<CustomizationsRootMalevolence>(filePath_xvx, OnGetScreenRootDataMalevolence, _cancellationTokenSourceMalevolence.Token);
            }
        }
        
        private void OnGetScreenRootDataMalevolence(CustomizationsRootMalevolence data)
        {
            void OnGetScreenRootDataMalevolence()
            {
                
            }
            
            if (data == null) return;
            if (_cancellationTokenSourceMalevolence.IsCancellationRequested) return;

            _customizationsRootMalevolenceData = data;
            
            StartCoroutine(CreateAllItemsMalevolence());
        }

        private IEnumerator CreateAllItemsMalevolence()
        {
            void CreateAllItemsMalevolence()
            {
                
            }
            
            yield return null;
            
            CreateItemsMalevolence(_customizationsRootMalevolenceData.GetListOfUpdatedCustomizationsMalevolence().Count);
            GenerateGridItemsMalevolence(_customizationsRootMalevolenceData.GetListOfUpdatedCustomizationsMalevolence());
            _dataLoadedMalevolence = true;
        }

        private void GenerateGridItemsMalevolence(List<CustomizationsItemMalevolence> itemsData)
        {
            void GenerateGridItemsMalevolence()
            {
                
            }
            
            foreach (var item in itemsData)
            {
                var gridItem_xvx = new CustomizationsGridItemPageElementMalevolence(item);
                _customizationsGridDataMalevolence.SumDataToListMalevolence(gridItem_xvx);
            }
        }

        protected override void UpdateGridMalevolence()
        {
            void UpdateGridMalevolence()
            {
                
            }
            
            _activeMalevolence = false;
            _sizeFittedMalevolence = true;
            DisableGridMalevolence();
            
            if (string.IsNullOrEmpty(_searchResultMalevolence))
            {
                _wasShown = false;
                UpdateModsGridMalevolence(_customizationsGridDataMalevolence.RetrieveDataFromListMalevolence(CurrentTagMalevolenceMellifluous));
            }
            else
            {
                var list_xvx = _customizationsGridDataMalevolence.RetrieveDataFromListMalevolence(CurrentTagMalevolenceMellifluous);
                var result_xvx = list_xvx.Where(x => x.ModelMalevolence.nameOfCustomizationsMalevolence.ToLower().Contains(_searchResultMalevolence));
                UpdateModsGridMalevolence(result_xvx.ToList());
            }
        }

        private void UpdateModsGridMalevolence(List<CustomizationsGridItemPageElementMalevolence> list)
        {
            void UpdateModsGridMalevolence()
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
                var view_xvx = _modMapsElementsMalevolence[i];
                view_xvx.gameObject.SetActive(true);
            }

            StartCoroutine(UpdateGridLaterMalevolence(list));
        }

        private IEnumerator UpdateGridLaterMalevolence(List<CustomizationsGridItemPageElementMalevolence> list)
        {
            void UpdateGridLaterMalevolence()
            {
                
            }
            
            yield return EndOfFrameMalevolence;
            for (int i = 0; i < list.Count; i++)
            {
                var view_xvx = (CustomizationsElementComponentMalevolence)_modMapsElementsMalevolence[i];
                var item_xvx = list[i];
                view_xvx.InitMalevolence(item_xvx);
                view_xvx.AddBackcallMalevolence(() =>
                {
                    OnModClickedMalevolence(view_xvx);
                });
                view_xvx.AddLikeBackcallMalevolence(() => LikeDislikeButtonMalevolence(item_xvx));
                view_xvx.AddDownloadBackcallMalevolence(() => OnDownloadButtonClickMalevolence($"{CustomizationsElementComponentMalevolence.ModsMalevolence}{item_xvx.ModelMalevolence.urlOfCustomizationsMalevolence}"));
                view_xvx.ActivateMalevolence();
                yield return EndOfFrameMalevolence;
            }

            yield return EndOfFrameMalevolence;
            Resources.UnloadUnusedAssets();
            _activeMalevolence = true;
        }
        
        private void LikeDislikeButtonMalevolence(CustomizationsGridItemPageElementMalevolence gridItemPage)
        {
            void LikeDislikeButtonMalevolence()
            {
                
            }

            _customizationsRootMalevolenceData.ChangePreferredStateMalevolence(gridItemPage.ModelMalevolence, gridItemPage.ModelMalevolence.preferredOfCustomizationsMalevolence);
            _customizationsGridDataMalevolence.ChangePreferredStateMalevolence();
            _searchResultMalevolence = string.Empty;
            if (CurrentTagMalevolenceMellifluous == CustomizationsDiagramsTagsMalevolence.Favorites) UpdateGridMalevolence();
        }

        protected override void UpdateSearchMalevolence(string search)
        {
            void UpdateSearchMalevolence()
            {
                
            }
            
            _searchResultMalevolence = search.Replace("\u200B", "");
            ResetScrollViewMalevolence();
            UpdateGridMalevolence();
        }
        
        public void CheckVisibilityMalevolence()
        {
            void CheckVisibilityMalevolence()
            {
                
            }
            
            if (!_activeMalevolence || !_dataLoadedMalevolence) return;
            
            for (int i = 0; i < _modMapsElementsMalevolence.Count; i++)
            {
                var view_xvx = _modMapsElementsMalevolence[i];
                if (view_xvx.IsOnScreenMalevolence())
                {
                    view_xvx.ActivateMalevolence();
                }
            }
        }
        
#if SUBSCRIPTIONS
        private void OnSubscriptionInitializedMalevolence(MenuSequenceMalevolence menuSequenceMalevolence)
        {
            void OnSubscriptionInitializedMalevolence()
            {
                
            }
            
            if (menuSequenceMalevolence != MenuSequenceMalevolence.Mods) return;

            OnTryLoadJsonMalevolence();
        }

        private void OnTryLoadJsonMalevolence()
        {
            GetModsRootDataMalevolence();
            
            var isPhone_xvx = ScreenRatioMalevolence.IsPhoneMalevolence();
            gridLayoutTenaciousGroup.CellsPerLineMalevolence = isPhone_xvx ? 2 : 3;
            gridLayoutTenaciousGroup.CellAspectRatioMalevolence = isPhone_xvx ? 0.568f : 0.635f;
        }
#endif
    }
}
