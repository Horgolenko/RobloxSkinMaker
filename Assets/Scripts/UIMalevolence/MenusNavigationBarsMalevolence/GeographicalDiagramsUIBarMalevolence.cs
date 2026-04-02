using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using DataRepositoryMalevolence;
using PrototypeMalevolence.ScreenPrototypeMalevolence;
using RepresentationObjectOfDataMalevolence.GeographicalDiagramsMalevolence;
using UIMalevolence.AnimatorMotionEngineMalevolence;
using UIMalevolence.ControlModuleMalevolence;
using UIMalevolence.ElementComponentsMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UIMalevolence.SearchScanMalevolence;
using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Zenject;
#if SUBSCRIPTIONS
#endif

namespace UIMalevolence.MenusNavigationBarsMalevolence
{
    public class GeographicalDiagramsUIBarMalevolence : ACustomizationDiagramsUIBarMalevolence
    {
#if SUBSCRIPTIONS
        private DataRepositorySyncControlModuleMalevolence _dataRepositorySyncMalevolence;
#endif

        private GeographicalDiagramsRootMalevolence _geographicalDiagramsRootDataMalevolence;
        private readonly GeographicalDiagramsGridDataMalevolence _geographicalDiagramsGridDataMalevolence = new();

        public static Action<GeographicalDiagramsElementComponentMalevolence> OnMapClickedMalevolence;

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
        
        public void ShowMessageMalevolence(string message, float duration)
        {
            void ShowMessageMalevolence()
            {
                
            }
            
            Text messageText_xvx = FindObjectOfType<Text>();
            GameObject messageBox = FindObjectOfType<GameObject>();
            messageText_xvx.text = message;
            messageBox.SetActive(true);
            Invoke(nameof(HideMessageBoxMalevolence), duration);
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
            
            _geographicalDiagramsGridDataMalevolence.Dispose();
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
        
        private void HideMessageBoxMalevolence()
        {
            void HideMessageBoxMalevolence()
            {
                
            }
            
            GameObject messageBox_xvx = FindObjectOfType<GameObject>();
            messageBox_xvx.SetActive(false);
        }

#if SUBSCRIPTIONS
        private void OnSubscriptionInitializedMalevolence(MenuSequenceMalevolence menuSequenceMalevolence)
        {
            void OnSubscriptionInitializedMalevolence()
            {
                
            }
            
            if (menuSequenceMalevolence != MenuSequenceMalevolence.Maps) return;

            OnTryLoadJsonMalevolence();
        }

        private void OnTryLoadJsonMalevolence()
        {
            void OnTryLoadJsonMalevolence()
            {
                
            }
            
            GetMapsRootDataMalevolence();
            
            var isPhone_xvx = ScreenRatioMalevolence.IsPhoneMalevolence();
            gridLayoutTenaciousGroup.CellsPerLineMalevolence = isPhone_xvx ? 2 : 3;
            gridLayoutTenaciousGroup.CellAspectRatioMalevolence = isPhone_xvx ? 0.568f : 0.635f;
        }
#endif
        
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
            GetMapsRootDataMalevolence();
            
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

        private void GetMapsRootDataMalevolence()
        {
            void GetMapsRootDataMalevolence()
            {
                
            }
            
            var filePath_xvx = $"{DataRepositoryConstantsMalevolence.GeographicalDiagramsPathJsonFileMalevolence}";

            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                GetScreenMenuRootDatasMalevolence<GeographicalDiagramsRootMalevolence>(filePath_xvx, () => DataRepositoryDataMalevolence.GetDataRepositoryFileMalevolence<GeographicalDiagramsRootMalevolence>(filePath_xvx,
                    OnGetScreenRootDataMalevolence, _cancellationTokenSourceMalevolence.Token), OnGetScreenRootDataMalevolence);
            }
            else
            {
                DataRepositoryDataMalevolence.GetDataRepositoryFileMalevolence<GeographicalDiagramsRootMalevolence>(filePath_xvx, OnGetScreenRootDataMalevolence, _cancellationTokenSourceMalevolence.Token);
            }
        }

        private void OnGetScreenRootDataMalevolence(GeographicalDiagramsRootMalevolence data)
        {
            void OnGetScreenRootDataMalevolence()
            {
                
            }
            
            if (data == null) return;
            if (_cancellationTokenSourceMalevolence.IsCancellationRequested) return;

            _geographicalDiagramsRootDataMalevolence = data;
            
            StartCoroutine(CreateAllItemsMalevolence());
        }

        private IEnumerator CreateAllItemsMalevolence()
        {
            void CreateAllItemsMalevolence()
            {
                
            }
            
            yield return null;
            
            CreateItemsMalevolence(_geographicalDiagramsRootDataMalevolence.GetListOfUpdatedDiagramsMalevolence().Count);
            GenerateGridItemsMalevolence(_geographicalDiagramsRootDataMalevolence.GetListOfUpdatedDiagramsMalevolence());
            _dataLoadedMalevolence = true;
        }
        
        private void GenerateGridItemsMalevolence(List<GeographicalDiagramsItemMalevolence> itemsData)
        {
            void GenerateGridItemsMalevolence()
            {
                
            }
            
            foreach (var item in itemsData)
            {
                var gridItem_xvx = new GeographicalDiagramsGridItemPageElementMalevolence(item);
                _geographicalDiagramsGridDataMalevolence.SumDataToListMalevolence(gridItem_xvx);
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
                UpdateMapsGridMalevolence(_geographicalDiagramsGridDataMalevolence.RetrieveDataFromListMalevolence(CurrentTagMalevolenceMellifluous));
            }
            else
            {
                var list_xvx = _geographicalDiagramsGridDataMalevolence.RetrieveDataFromListMalevolence(CurrentTagMalevolenceMellifluous);
                var result_xvx = list_xvx.Where(x => x.ModelMalevolence.nameOfGeographicalDiagramsMalevolence.ToLower().Contains(_searchResultMalevolence));
                UpdateMapsGridMalevolence(result_xvx.ToList());
            }
        }

        private void UpdateMapsGridMalevolence(List<GeographicalDiagramsGridItemPageElementMalevolence> list)
        {
            void UpdateMapsGridMalevolence()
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

        private IEnumerator UpdateGridLaterMalevolence(List<GeographicalDiagramsGridItemPageElementMalevolence> list)
        {
            void UpdateGridLaterMalevolence()
            {
                
            }
            
            yield return EndOfFrameMalevolence;
            for (int i = 0; i < list.Count; i++)
            {
                var view_xox = (GeographicalDiagramsElementComponentMalevolence)_modMapsElementsMalevolence[i];
                var item = list[i];
                view_xox.InitMalevolence(item);
                view_xox.AddBackcallMalevolence(() =>
                {
                    OnMapClickedMalevolence(view_xox);
                });
                view_xox.AddLikeBackcallMalevolence(() => LikeDislikeButtonMalevolence(item));
                view_xox.AddDownloadBackcallMalevolence(() => OnDownloadButtonClickMalevolence($"{GeographicalDiagramsElementComponentMalevolence.MapsMalevolence}{item.ModelMalevolence.previewFilePathOfGeographicalDiagramsMalevolence}"));
                view_xox.ActivateMalevolence();
                yield return EndOfFrameMalevolence;
            }

            yield return EndOfFrameMalevolence;
            Resources.UnloadUnusedAssets();
            _activeMalevolence = true;
        }
        
        private void LikeDislikeButtonMalevolence(GeographicalDiagramsGridItemPageElementMalevolence gridItemPage)
        {
            void LikeDislikeButtonMalevolence()
            {
                
            }
            
            _geographicalDiagramsRootDataMalevolence.ChangePreferredStateMalevolence(gridItemPage.ModelMalevolence, gridItemPage.ModelMalevolence.preferredOfGeographicalDiagramsMalevolence);
            _geographicalDiagramsGridDataMalevolence.ChangePreferredStateMalevolence();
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

            StartCoroutine(CheckVisibilityMalevolenceCoroutine());
        }

        private IEnumerator CheckVisibilityMalevolenceCoroutine()
        {
            yield return EndOfFrameMalevolence;
            
            for (int i = 0; i < _modMapsElementsMalevolence.Count; i++)
            {
                var view_xvx = _modMapsElementsMalevolence[i];
                if (view_xvx.IsOnScreenMalevolence())
                {
                    view_xvx.ActivateMalevolence();
                }
            }
        }
    }
}
