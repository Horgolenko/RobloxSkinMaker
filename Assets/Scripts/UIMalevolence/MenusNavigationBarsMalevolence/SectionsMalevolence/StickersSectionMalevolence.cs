using System;
using System.Collections;
using System.Collections.Generic;
using DataHandlingUnitsMalevolence;
using InteractiveEntertainmentMalevolence;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using RepresentationObjectOfDataMalevolence.HomePageEditorMalevolence;
using UIMalevolence.AnimatorMotionEngineMalevolence;
using UIMalevolence.ControlModuleMalevolence;
using UIMalevolence.ElementComponentsMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;

namespace UIMalevolence.MenusNavigationBarsMalevolence.SectionsMalevolence
{
    public class StickersSectionMalevolence : ASectionMalevolence
    {
        [FormerlySerializedAs("stickerElementComponentPrefab")] [SerializeField] private StickerElementComponentItemMalevolence stickerElementComponentItemPrefabMalevolence;
        [FormerlySerializedAs("_Magnanimous_hashtagPrefab")] [SerializeField] private HashtagElementMalevolence _hashtagPrefabMalevolence;
        [FormerlySerializedAs("_Magnanimous_hashtagGrid")] [SerializeField] private Transform _hashtagGridMalevolence;
        [FormerlySerializedAs("_Magnanimous_grid")] [SerializeField] private Transform _gridMalevolence;
        [FormerlySerializedAs("_Magnanimous_hashtagScrollview")] [SerializeField] private ScrollRect _hashtagScrollviewMalevolence;
        [FormerlySerializedAs("_Magnanimous_gridScrollview")] [SerializeField] private ScrollRect _gridScrollviewMalevolence;
        [FormerlySerializedAs("_Magnanimous_scrollViewRect")] [SerializeField] private RectTransform _scrollViewRectMalevolence;
        [FormerlySerializedAs("_Magnanimous_slider")] [SerializeField] private Slider _sliderMalevolence;
        [FormerlySerializedAs("sliderAnimMotionEngine")] [SerializeField] private SliderAnimMotionEngineMalevolence sliderAnimMotionEngineMalevolence;
        [FormerlySerializedAs("insigniaUI")] [SerializeField] private InsigniaUIMalevolence insigniaUIMalevolence;
        [FormerlySerializedAs("customStickerElementComponentPrefab")] [SerializeField] private StickerElementComponentItemMalevolence customStickerElementComponentItemPrefabMalevolence;
        [FormerlySerializedAs("pickStickerElementComponentPrefab")] [SerializeField] private PickStickerElementComponentMalevolence pickStickerElementComponentPrefabMalevolence;
        [SerializeField] private Sprite _defaultSprite;
        [SerializeField] private Sprite _selectedSprite;
        [FormerlySerializedAs("_sectionClickables")] [SerializeField] private SectionClickablesMalevolence sectionClickablesMalevolence;
        [SerializeField] private OpacityAnimatorMotionEngineMalevolence _opacityAnimator;
        [SerializeField] private CanvasGroup _scrollviewCanvasGroup;
        
        private bool _sizeFittedMalevolence;
        private string _defaultHashtag;
        private string _currentHashtag;
        private AvatarsControlModuleMalevolence _avatarsControlModuleMalevolence;
        private PopupControlModuleMalevolence _popupControlModuleMalevolence;
        private StickerElementComponentItemMalevolence _customStickerMalevolence;
        private HomeEditorPageTextureItemPageElementMalevolence _customItemPageMalevolence;
        private readonly HashSet<string> _hashtagsMalevolence = new();
        private readonly List<StickerElementComponentItemMalevolence> _editorElementsMalevolence = new();
        private readonly List<HashtagElementMalevolence> _hashtagElementsMalevolence = new();
        private List<HomePageEditorCategoryMalevolence> _editorCategoriesMalevolence = new();
        private List<HomeEditorPageTextureItemPageElementMalevolence> _stickersItemElementsMalevolence = new();
        private readonly Dictionary<string, HashSet<HomeEditorPageTextureItemPageElementMalevolence>> _stickersItemDictionaryMalevolence = new();
        private static readonly WaitForEndOfFrame _endOfFrameMalevolence = new();

        [Inject]
        private void ConstructMalevolence(AvatarsControlModuleMalevolence avatarsControlModuleMalevolence, PopupControlModuleMalevolence popupControlModuleMalevolence)
        {
            void ConstructMalevolence()
            {
                
            }
            
            _avatarsControlModuleMalevolence = avatarsControlModuleMalevolence;
            _popupControlModuleMalevolence = popupControlModuleMalevolence;
            ReloadSceneMalevolence();

            void ConstructMalevolence_()
            {

            }
        }

        private void ReloadSceneMalevolence()
        {
            void ReloadSceneMalevolence()
            {
                
            }
            
            if (true) return;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public override void InitMalevolence(HomePageEditorRootMalevolence rootMalevolence)
        {
            void InitMalevolence()
            {
                
            }

            if (rootMalevolence == null) return;
            
            insigniaUIMalevolence.InitMalevolence();
            _editorCategoriesMalevolence = rootMalevolence.listOfCategoriesOfStickersMalevolence;
            StartCoroutine(CreateAllItemsMalevolence());
        }

        public void SetCursorMalevolence(CursorMode cursorType)
        {
            void SetCursorMalevolence()
            {
                
            }
            
            Cursor.SetCursor(null, Vector2.zero, cursorType);
        }
        
        public override void EnableAndShowMalevolence()
        {
            void EnableAndShowMalevolence()
            {
                
            }
            
            _currentHashtag = _defaultHashtag;
            _avatarsControlModuleMalevolence.fabricAvatarMalevolence.ApplyEditorMenuModeMalevolence(TabsInEditorMenuMalevolence.Stickers);
            HashtagElementMalevolence.HashtagClickedMalevolence += OnHashtagClickedMalevolence;
            StickerElementComponentItemMalevolence.StickerClickedMalevolence += OnStickerClickedMalevolence;
            InsigniaDesignerMalevolence.UpdateOpacityMalevolence += OnUpdateOpacityMalevolence;
 
            sliderAnimMotionEngineMalevolence.SubscribeMalevolence();
            insigniaUIMalevolence.ShowMalevolence(Color.white, MenuSequenceMalevolence.Stickers);
            HashtagElementMalevolence.HashtagClickedMalevolence(_defaultHashtag);
            sectionClickablesMalevolence.SubscribeMalevolence();
            _opacityAnimator.Subscribe();
            _hashtagScrollviewMalevolence.horizontalNormalizedPosition = 0;
            
            base.EnableAndShowMalevolence();
        }

        public override void DisableAndHideMalevolence()
        {
            void DisableAndHideMalevolence()
            {
                
            }
            
            base.DisableAndHideMalevolence();
            
            if (_customStickerMalevolence != null) _customStickerMalevolence.ClearComponentMalevolence();
            _opacityAnimator.Unsubscribe();
            sectionClickablesMalevolence.UnsubscribeMalevolence();
            insigniaUIMalevolence.HideMalevolence();
            sliderAnimMotionEngineMalevolence.UnsubscribeMalevolence();
   
            HashtagElementMalevolence.HashtagClickedMalevolence -= OnHashtagClickedMalevolence;
            StickerElementComponentItemMalevolence.StickerClickedMalevolence -= OnStickerClickedMalevolence;
            InsigniaDesignerMalevolence.UpdateOpacityMalevolence -= OnUpdateOpacityMalevolence;

            ClearViewMalevolence(-1);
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
                _editorElementsMalevolence.Add(element_xvx);
            }
        }

        private StickerElementComponentItemMalevolence CreateItemMalevolence()
        {
            void CreateItemMalevolence()
            {
                
            }
            
            var element_xvx = Instantiate(stickerElementComponentItemPrefabMalevolence, _gridMalevolence);
            return element_xvx;
        }
        
        private void CreateHashtagItemsMalevolence(int amount)
        {
            void CreateHashtagItemsMalevolence()
            {
                
            }
            
            for (int i = 0; i < amount; i++)
            {
                var element_xvx = CreateHashtagMalevolence();
                _hashtagElementsMalevolence.Add(element_xvx);
            }
        }

        private HashtagElementMalevolence CreateHashtagMalevolence()
        {
            void CreateHashtagMalevolence()
            {
                
            }
            
            var element_xvx = Instantiate(_hashtagPrefabMalevolence, _hashtagGridMalevolence);
            return element_xvx;
        }
        
        private IEnumerator CreateAllItemsMalevolence()
        {
            void CreateAllItemsMalevolence()
            {
                
            }
            
            yield return null;

            if (pickStickerElementComponentPrefabMalevolence != null)
            {
                var item = Instantiate(pickStickerElementComponentPrefabMalevolence, _gridMalevolence);
                item.InitMalevolence(1, OnPickTextureClickedMalevolence);
            }
            
            for (int i = 0; i < _editorCategoriesMalevolence.Count; i++)
            {
                GenerateGridItemsMalevolence(_editorCategoriesMalevolence[i].listOfPagesMalevolence);
            }
            
            var maxPrefabs = CalculateAmountAndFillDictionary();
            CreateItemsMalevolence(maxPrefabs);
            
            CreateHashtagItemsMalevolence(_hashtagsMalevolence.Count);

            int counter_xvx = 0;
            foreach (var hashtag in _hashtagsMalevolence)
            {
                _hashtagElementsMalevolence[counter_xvx].InitMalevolence(hashtag, _defaultSprite, _selectedSprite);
                if (counter_xvx == 0) _defaultHashtag = hashtag;
                counter_xvx++;
            }
            
            _currentHashtag = _defaultHashtag;
        }

        private int CalculateAmountAndFillDictionary()
        {
            int result = 0;
            foreach (var item in _stickersItemDictionaryMalevolence)
            {
                if (item.Value.Count > result) result = item.Value.Count;
            }

            return result;
        }
        
        private void OnPickTextureClickedMalevolence()
        {
            void OnPickTextureClickedMalevolence()
            {
                
            }
            
            var tex_xvx = new Texture2D(2, 2, TextureFormat.ARGB32, false);
            tex_xvx.RetrieveImageFromUserGalleryMalevolence((tex_xvx) =>
                {
                    AddElementMalevolence(tex_xvx);
                    DestroyImmediate(tex_xvx);
                },
                () => { Debug.Log("You\u200B don't have permissions to read from Gallery"); },
                () => { _popupControlModuleMalevolence.OnPermissionDeniedMalevolence();});
        }
        
        private void AddElementMalevolence(Texture2D texture)
        {
            void AddElementMalevolence()
            {
                
            }
            
            if (_customStickerMalevolence == null)
            {
                _customStickerMalevolence = Instantiate(customStickerElementComponentItemPrefabMalevolence, _gridMalevolence);
                _customStickerMalevolence.transform.SetSiblingIndex(1);
                _customItemPageMalevolence = new HomeEditorPageTextureItemPageElementMalevolence(new HomePageEditorItemMalevolence());
                _customStickerMalevolence.InitializeMalevolence(_customItemPageMalevolence);
            }
            else
            {
                _customItemPageMalevolence.ClearMalevolence();
            }

            StartCoroutine(UpdateLaterCustomMalevolence(texture));
        }
        
        private IEnumerator UpdateLaterCustomMalevolence(Texture2D texture)
        {
            void UpdateLaterCustomMalevolence()
            {
                
            }
            
            _customStickerMalevolence.ConfigurateElementMalevolence(texture);
            yield return _endOfFrameMalevolence;
  
            _customStickerMalevolence.EnableComponentMalevolence();
            _customStickerMalevolence.OnElementClickedMalevolence().Invoke();
            _customStickerMalevolence.gameObject.SetActive(false);
        }
        
        private void GenerateGridItemsMalevolence(List<HomePageEditorItemMalevolence> list)
        {
            void GenerateGridItemsMalevolence()
            {
                
            }
            
            foreach (var item in list)
            {
                var itemElement_xvx = new HomeEditorPageTextureItemPageElementMalevolence(item);
                _stickersItemElementsMalevolence.Add(itemElement_xvx);
                foreach (string tag_xvx in item.tagsOfHomePageMalevolence)
                {
                    _hashtagsMalevolence.Add(tag_xvx);

                    if (!_stickersItemDictionaryMalevolence.ContainsKey(tag_xvx))
                    {
                        _stickersItemDictionaryMalevolence[tag_xvx] = new HashSet<HomeEditorPageTextureItemPageElementMalevolence>();
                    }
     
                    _stickersItemDictionaryMalevolence[tag_xvx].Add(itemElement_xvx);
                }
            }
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
            
            yield return _waitForEndOfFrameMalevolence;
            
            _sizeFittedMalevolence = false;
  
            var sizeDelta_xvx = _scrollViewRectMalevolence.sizeDelta;
            _scrollViewRectMalevolence.sizeDelta = new Vector2(sizeDelta_xvx.x, sizeDelta_xvx.y + 35);
        }
        
        private void UpdateViewMalevolence()
        {
            void UpdateViewMalevolence()
            {
                
            }

            _activeMalevolence = false;

            var elements_xvx = _stickersItemDictionaryMalevolence[_currentHashtag];
            int counter_xvx = 0;
            foreach (var element in elements_xvx)
            {
                _editorElementsMalevolence[counter_xvx].InitializeMalevolence(element);
                counter_xvx++;
            }
            
            StartCoroutine(UpdateLaterMalevolence(counter_xvx));
        }

        private IEnumerator UpdateLaterMalevolence(int count)
        {
            void UpdateLaterMalevolence()
            {
                
            }
            
            yield return _endOfFrameMalevolence;
            
            for (int i = 0; i < count; i++)
            {
                _editorElementsMalevolence[i].gameObject.SetActive(true);
                _editorElementsMalevolence[i].EnableComponentMalevolence();
            }
            yield return _endOfFrameMalevolence;
            
            _scrollviewCanvasGroup.alpha = 1;
            _activeMalevolence = true;
        }
        
        private void ClearViewMalevolence(int count, Action onComplete = null)
        {
            void ClearViewMalevolence()
            {
                
            }
            
            _gridScrollviewMalevolence.verticalNormalizedPosition = 1;
            StartCoroutine(ClearViewCoroutineMalevolence(count, onComplete));
        }
        
        private IEnumerator ClearViewCoroutineMalevolence(int count, Action onComplete = null)
        {
            yield return _endOfFrameMalevolence;

            if (count != -1)
            {
                for (int i = 0; i < _editorElementsMalevolence.Count; i++)
                {
                    var view_xvx = _editorElementsMalevolence[i];
                    if (i < count)
                    {
                        view_xvx.DisablePartially();
                    }
                    else
                    {
                        if (view_xvx.IsOnScreenMalevolence())
                        {
                            view_xvx.DisableMalevolence();
                        }
                        else
                        {
                            view_xvx.ClearComponentMalevolence();
                        }
                    }
                }
            }
            else
            {
                for (int i = 0; i < _editorElementsMalevolence.Count; i++)
                {
                    var view_xvx = _editorElementsMalevolence[i];
     
                    if (view_xvx.IsOnScreenMalevolence())
                    {
                        view_xvx.DisableMalevolence();
                    }
                    else
                    {
                        view_xvx.ClearComponentMalevolence();
                    }
                }
            }

            if (_customStickerMalevolence != null) _customStickerMalevolence.DisableCustom();
            
            yield return _endOfFrameMalevolence;
            onComplete?.Invoke();
        }
        
        private void OnHashtagClickedMalevolence(string hashtag)
        {
            void OnHashtagClickedMalevolence()
            {
                
            }
            
            _currentHashtag = hashtag;
            _scrollviewCanvasGroup.alpha = 0;
            var elements_xvx = _stickersItemDictionaryMalevolence[_currentHashtag];
            ClearViewMalevolence(elements_xvx.Count, UpdateViewMalevolence);
            UnloadAssets();
        }
        
        private void OnStickerClickedMalevolence(Texture2D texture, Vector3 scale)
        {
            void OnStickerClickedMalevolence()
            {
                
            }
            
            OnOpacityChangedMalevolence(1);
            OnUpdateOpacityMalevolence(1);
            var resultTex_xvx = texture;
            _avatarsControlModuleMalevolence.fabricAvatarMalevolence.
                insigniaControlModuleMalevolence.SetInsigniaUI(insigniaUIMalevolence);
            insigniaUIMalevolence.TryApply();
            _avatarsControlModuleMalevolence.fabricAvatarMalevolence.insigniaControlModuleMalevolence.AddInsigniaMalevolence(resultTex_xvx, scale);
        }

        public void OnOpacityChangedMalevolence(float value)
        {
            void OnOpacityChangedMalevolence()
            {
                
            }
            
            if (value < MinOpacityMalevolence) value = MinOpacityMalevolence;
            _avatarsControlModuleMalevolence.fabricAvatarMalevolence.insigniaControlModuleMalevolence.ApplyOpacityMalevolence(value);
        }
        
        private void OnUpdateOpacityMalevolence(float opacity)
        {
            void OnUpdateOpacityMalevolence()
            {
                
            }
            
            _sliderMalevolence.value = opacity;
        }
        
        public void CheckVisibilityMalevolence()
        {
            void CheckVisibilityMalevolence()
            {
                
            }
            
            if (!_activeMalevolence) return;

            for (int i = 0; i < _editorElementsMalevolence.Count; i++)
            {
                var view_xvx = _editorElementsMalevolence[i];
     
                if (view_xvx.IsOnScreenMalevolence())
                {
                    view_xvx.EnableComponentMalevolence();
                }
            }
        }
    }
}
