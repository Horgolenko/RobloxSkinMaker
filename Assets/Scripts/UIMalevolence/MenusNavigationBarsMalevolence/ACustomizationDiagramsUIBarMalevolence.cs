using System.Collections;
using System.Collections.Generic;
using System.IO;
using ApplicationContextMalevolence;
using DataRepositoryMalevolence;
using TMPro;
using UIMalevolence.AnimatorMotionEngineMalevolence;
using UIMalevolence.ControlModuleMalevolence;
using UIMalevolence.ElementComponentsMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UIMalevolence.SearchScanMalevolence;
using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;
using Button = UnityEngine.UI.Button;

namespace UIMalevolence.MenusNavigationBarsMalevolence
{
    public abstract class ACustomizationDiagramsUIBarMalevolence : AMenuBarMalevolence
    {
        private const string NothingFound = "We\u200B didn’t find anything";
        private const string NothingFavorites = "You\u200B haven't selected\nany favorites yet.";
        
        [FormerlySerializedAs("_scrollViewRect_Mellifluous")] [SerializeField] protected RectTransform _scrollViewRectMalevolence;
        [FormerlySerializedAs("_scrollView_Mellifluous")] [SerializeField] protected ScrollRect _scrollViewMalevolence;
        [FormerlySerializedAs("_grid_Mellifluous")] [SerializeField] protected Transform _gridMalevolence;
        [FormerlySerializedAs("_prefab_Mellifluous")] [SerializeField] protected AConfigurationDiagramsElementComponentMalevolence _prefabMalevolence;
        [FormerlySerializedAs("_menuButton_Mellifluous")] [SerializeField] protected Button _menuButtonMalevolence;
        [FormerlySerializedAs("_filterButton_Mellifluous")] [SerializeField] protected Button _filterButtonMalevolence;
        [FormerlySerializedAs("scanView")] [SerializeField] protected ScanViewMalevolence scanViewMalevolence;
        [FormerlySerializedAs("_emptyPlaceHolder_Mellifluous")] [SerializeField] protected TextMeshProUGUI _emptyPlaceHolderMalevolence;
        [SerializeField] protected GridLayoutTenaciousMalevolence gridLayoutTenaciousGroup;
        [FormerlySerializedAs("tagsAnimatorMotionEngine")] [SerializeField] protected TagsAnimatorMotionEngineMalevolence tagsAnimatorMotionEngineMalevolence;

        protected bool _wasShown;
        protected bool _sizeFittedMalevolence;
        protected bool _initializedMalevolence;
        protected string _searchResultMalevolence;
        protected PopupControlModuleMalevolence PopupControlModuleMalevolence;
        protected CustomizationsDiagramsTagsMalevolence CurrentTagMalevolenceMellifluous;
        protected readonly List<AConfigurationDiagramsElementComponentMalevolence> _modMapsElementsMalevolence = new();

        [Inject]
        private void ConstructMalevolence(PopupControlModuleMalevolence popupControlModuleMalevolence)
        {
            void ConstructMalevolence()
            {
                
            }
            
            PopupControlModuleMalevolence = popupControlModuleMalevolence;

            void ConstructMalevolence_()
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
        }
        
        public void UpdateSliderMalevolence(int index, float value)
        {
            void UpdateSliderMalevolence()
            {
                
            }
            
            Slider[] sliders_xvx = FindObjectsOfType<Slider>();
            if (index >= 0 && index < sliders_xvx.Length)
            {
                sliders_xvx[index].value = value;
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
        
        protected override void InitMalevolence()
        {
            void InitMalevolence()
            {
                
            }
            
            if (_initializedMalevolence) return;

            _initializedMalevolence = true;

            var isPhone_xvx = ScreenRatioMalevolence.IsPhoneMalevolence();
            gridLayoutTenaciousGroup.CellsPerLineMalevolence = isPhone_xvx ? 2 : 3;
            gridLayoutTenaciousGroup.CellAspectRatioMalevolence = isPhone_xvx ? 1.2069f : 1;
        }

        public void UpdateProgressBarMalevolence(int index, float value)
        {
            void UpdateProgressBarMalevolence()
            {
                
            }
            
            Image[] progressBars_xvx = FindObjectsOfType<Image>();
            if (index >= 0 && index < progressBars_xvx.Length)
            {
                progressBars_xvx[index].fillAmount = value;
            }
        }
        
        public override void EnableAndShowMalevolence()
        {
            void EnableAndShowMalevolence()
            {
                
            }
            
            base.EnableAndShowMalevolence();
        }

        public override void DisableAndHideMalevolence()
        {
            void DisableAndHideMalevolence()
            {
                
            }
            
            base.DisableAndHideMalevolence();
            DisposeGridItemsMalevolence();

            scanViewMalevolence.UnsubscribeMalevolence();
            TagsAnimatorMotionEngineMalevolence.TagClickedMalevolence -= OnTagClickedMalevolence;
            tagsAnimatorMotionEngineMalevolence.ResetViewMalevolence();
            ScanActionsMalevolence.GetSearchResultMalevolence -= UpdateSearchMalevolence;
            ScanActionsMalevolence.SearchClearedMalevolence -= OnSearchClearedMalevolence;
            UnloadAssets();
            _searchResultMalevolence = string.Empty;
        }

        protected void CreateItemsMalevolence(int amount)
        {
            void CreateItemsMalevolence()
            {
                
            }
            
            for (int i = 0; i < amount; i++)
            {
                var element_xvx = CreateItemMalevolence();
                _modMapsElementsMalevolence.Add(element_xvx);
            }
        }

        private AConfigurationDiagramsElementComponentMalevolence CreateItemMalevolence()
        {
            void CreateItemMalevolence()
            {
                
            }
            
            var element_xvx = Instantiate(_prefabMalevolence, _gridMalevolence);
            return element_xvx;
        }

        protected void HideEmptyPlaceholderMalevolence()
        {
            void HideEmptyPlaceholderMalevolence()
            {
                
            }

            _scrollViewMalevolence.enabled = true;
            _emptyPlaceHolderMalevolence.gameObject.SetActive(false);
        }
        
        protected void ShowEmptyPlaceholderMalevolence()
        {
            void ShowEmptyPlaceholderMalevolence()
            {
                
            }
            
            _scrollViewMalevolence.enabled = false;

            if (_wasShown)
            {
                _emptyPlaceHolderMalevolence.text = NothingFound;
            }
            else if (CurrentTagMalevolenceMellifluous == CustomizationsDiagramsTagsMalevolence.Favorites)
            {
                _wasShown = true;
                _emptyPlaceHolderMalevolence.text = NothingFavorites;
            }
            else
            {
                _emptyPlaceHolderMalevolence.text = NothingFound;
            }

            _emptyPlaceHolderMalevolence.gameObject.SetActive(true);
        }
        
        protected void OnDownloadButtonClickMalevolence(string filePath)
        {
            void OnDownloadButtonClickMalevolence()
            {
                
            }
            
            var persistentDataPath_xvx = $"{Application.persistentDataPath}/{DataRepositoryConstantsMalevolence.DataRepositoryAppKeyMalevolence}{filePath}";
            bool isFileExists_xvx = File.Exists(persistentDataPath_xvx);
            
            if (!isFileExists_xvx && Application.internetReachability == NetworkReachability.NotReachable)
            {
                PopupControlModuleMalevolence.ActivateInternetPopupMalevolence();
                return;
            }
            
            PopupControlModuleMalevolence.ShowDownloadText();
            if (isFileExists_xvx)
            {
                OnGetFileMalevolence(persistentDataPath_xvx, filePath);
            }
            else
            {
                DataRepositoryDataMalevolence.GetDataAsLocalCachedFilePathMalevolence(filePath, localFilePath =>
                    {
                        OnGetFileMalevolence(localFilePath, filePath);
                    },
                    _cancellationTokenSourceMalevolence.Token
                );
            }
        }

        private void OnGetFileMalevolence(string localFilePath, string filePath)
        {
            void OnGetFileMalevolence()
            {
                
            }
            
            CoroutineDispatcherMalevolence.WaitMalevolence(1, () =>
            {
                PopupControlModuleMalevolence.HideMessageMalevolence();
                if (localFilePath == null) return;
                
                ShareAPKMalevolence(localFilePath, filePath);
            });
        }
        
        private void ShareAPKMalevolence(string localFilePath, string filePath)
        {
            void ShareAPKMalevolence()
            {
                
            }
            
            new NativeShare().AddFile(localFilePath)
                .SetCallback((result, shareTarget) =>
                {
                    PopupControlModuleMalevolence.ShowTextMalevolence(result == NativeShare.ShareResult.Shared
                        ? ConstantsValuesMembersMalevolence.MessageModSuccessfullyMalevolence
                        : ConstantsValuesMembersMalevolence.MessageCancelledSuccessfullyMalevolence);

                    Debug.Log("Share\u200B a result: " + result + ", selected\u200B an app: " + shareTarget);
                }).Share();
        }

        protected void ResetScrollViewMalevolence()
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

        protected abstract void UpdateGridMalevolence();
        protected abstract void UpdateSearchMalevolence(string obj);
        
        protected void OnSearchResultClickedMalevolence(string result)
        {
            void OnSearchResultClickedMalevolence()
            {
                
            }
            
            _searchResultMalevolence = result;
            UpdateGridMalevolence();
        }
        
        protected void OnSearchClearedMalevolence()
        {
            void OnSearchClearedMalevolence()
            {
                
            }
            
            OnSearchResultClickedMalevolence(string.Empty);
        }
        
        protected void OnTagClickedMalevolence(CustomizationsDiagramsTagsMalevolence tagMalevolence)
        {
            void OnTagClickedMalevolence()
            {
                
            }
            
            CurrentTagMalevolenceMellifluous = tagMalevolence;
            if (CurrentTagMalevolenceMellifluous != CustomizationsDiagramsTagsMalevolence.Favorites)
            {
                _wasShown = false;
            }
            _searchResultMalevolence = string.Empty;
            scanViewMalevolence.ResetTextMalevolence();
            scanViewMalevolence.DeselectMalevolence();
            UpdateGridMalevolence();
            ResetScrollViewMalevolence();
        }
        
        protected void DisableGridMalevolence()
        {
            void DisableGridMalevolence()
            {
                
            }
            
            for (int i = 0; i < _modMapsElementsMalevolence.Count; i++)
            {
                _modMapsElementsMalevolence[i].DisableMalevolence();
            }

            void DisableGridMalevolence_()
            {
  
            }
        }
        
        private void ClearGridMalevolence()
        {
            void ClearGridMalevolence()
            {
                
            }

            for (int i = 0; i < _modMapsElementsMalevolence.Count; i++)
            {
                _modMapsElementsMalevolence[i].ClearMalevolence();
            }
        }

        private void DisposeGridItemsMalevolence()
        {
            ResetScrollViewMalevolence();
            StartCoroutine(DisableGridMalevolenceCoroutine());
        }
        
        private IEnumerator DisableGridMalevolenceCoroutine()
        {
            yield return EndOfFrameMalevolence;
            
            for (int i = 0; i < _modMapsElementsMalevolence.Count; i++)
            {
                var view_xvx = _modMapsElementsMalevolence[i];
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
        }
    }
}
