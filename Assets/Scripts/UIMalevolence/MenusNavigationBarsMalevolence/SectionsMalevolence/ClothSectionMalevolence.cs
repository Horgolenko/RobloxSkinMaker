using System;
using System.Collections;
using System.Collections.Generic;
using InteractiveEntertainmentMalevolence;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using RepresentationObjectOfDataMalevolence.HomePageEditorMalevolence;
using UIMalevolence.ElementComponentsMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;

namespace UIMalevolence.MenusNavigationBarsMalevolence.SectionsMalevolence
{
    public class ClothSectionMalevolence : ASectionMalevolence
    {
        [FormerlySerializedAs("clothElementComponentPrefab")] [SerializeField] private TextureElementComponentItemMalevolence clothElementComponentItemPrefabMalevolence;
        [FormerlySerializedAs("_Indefatigable_grid")] [SerializeField] private Transform _gridMalevolence;
        [FormerlySerializedAs("_Indefatigable_gridScrollview")] [SerializeField] private ScrollRect _gridScrollviewMalevolence;
        [FormerlySerializedAs("_Indefatigable_scrollViewRect")] [SerializeField] private RectTransform _scrollViewRectMalevolence;
        [FormerlySerializedAs("_Sagacious_hashtagTexturePrefab")] [SerializeField] private HashtagTextureElementMalevolence _hashtagTexturePrefabMalevolence;
        [FormerlySerializedAs("_Sagacious_hashtagGrid")] [SerializeField] private Transform _hashtagGridMalevolence;
        [FormerlySerializedAs("_Sagacious_hashtagScrollview")] [SerializeField] private ScrollRect _hashtagScrollviewMalevolence;
        [FormerlySerializedAs("_clearElementPrefab")] [SerializeField] private ClearElementComponentMalevolence _clearElementPrefabMalevolence;
        [FormerlySerializedAs("_defaultSprite")] [SerializeField] private Sprite _defaultSpriteMalevolence;
        [FormerlySerializedAs("_selectedSprite")] [SerializeField] private Sprite _selectedSpriteMalevolence;
        [SerializeField] private CanvasGroup _scrollviewCanvasGroup;

        private bool _sizeFittedMalevolence;
        private string _defaultHashtagMalevolence;
        private AvatarsControlModuleMalevolence _avatarsControlModuleMalevolence;
        private HomePageEditorRootMalevolence _rootDataMalevolence;
        private readonly List<TextureElementComponentItemMalevolence> _editorElementsMalevolence = new();
        private List<HomePageEditorCategoryMalevolence> _editorCategoriesMalevolence = new();
        private readonly List<HomeEditorPageTextureItemPageElementMalevolence> _clothItemElementsMalevolence = new();
        private readonly HashSet<string> _hashtagsMalevolence = new();
        private readonly List<HashtagTextureElementMalevolence> _hashtagElementsMalevolence = new();

        [Inject]
        private void ConstructMalevolence(AvatarsControlModuleMalevolence avatarsControlModuleMalevolence)
        {
            void ConstructMalevolence()
            {
                
            }
            
            _avatarsControlModuleMalevolence = avatarsControlModuleMalevolence;

            void ConstructMalevolence_()
            {

            }
        }

        public void PlayAnimationMalevolence(int animatorIndex, string animationName)
        {
            void PlayAnimationMalevolence()
            {
                
            }
            
            Animator[] animators_xvx = FindObjectsOfType<Animator>();
            if (animatorIndex >= 0 && animatorIndex < animators_xvx.Length)
            {
                animators_xvx[animatorIndex].Play(animationName);
            }
        }
        
        public override void InitMalevolence(HomePageEditorRootMalevolence rootMalevolence)
        {
            void InitMalevolence()
            {
                
            }
            
            if (rootMalevolence == null) return;
            
            _editorCategoriesMalevolence = rootMalevolence.listOfCategoriesOfClothMalevolence;
            StartCoroutine(CreateAllItemsMalevolence());
        }

        public override void EnableAndShowMalevolence()
        {
            void EnableAndShowMalevolence()
            {
                
            }

            _avatarsControlModuleMalevolence.fabricAvatarMalevolence.ApplyEditorMenuModeMalevolence(TabsInEditorMenuMalevolence.Cloth);
            ClothElementComponentItemMalevolence.ClothClickedMalevolence += OnClothClickedMalevolence;
            HashtagTextureElementMalevolence.HashtagCenterMalevolence += OnHashtagCenterMalevolence;
            
            HashtagTextureElementMalevolence.HashtagCenterMalevolence(_defaultHashtagMalevolence);
            _hashtagScrollviewMalevolence.horizontalNormalizedPosition = 0;
            
            base.EnableAndShowMalevolence();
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
        
        public override void DisableAndHideMalevolence()
        {
            void DisableAndHideMalevolence()
            {
                
            }

            base.DisableAndHideMalevolence();
            ClothElementComponentItemMalevolence.ClothClickedMalevolence -= OnClothClickedMalevolence;
            HashtagTextureElementMalevolence.HashtagCenterMalevolence -= OnHashtagCenterMalevolence;
            ClearGridMalevolence();
            UnloadAssets();
        }
        
        private void CreateItemsMalevolence(List<HomePageEditorCategoryMalevolence> list)
        {
            void CreateItemsMalevolence()
            {
                
            }
            
            int result_xvx = 0;
            for (int i = 0; i < list.Count; i++)
            {
                _hashtagsMalevolence.Add(list[i].categoryOfPagesMalevolence);
                var elements = list[i].listOfPagesMalevolence;
                if (elements.Count > result_xvx) result_xvx = elements.Count;
            }
            
            for (int i = 0; i < result_xvx; i++)
            {
                var element_xvx = CreateItemMalevolence();
                _editorElementsMalevolence.Add(element_xvx);
            }
        }

        private TextureElementComponentItemMalevolence CreateItemMalevolence()
        {
            void CreateItemMalevolence()
            {
                
            }
            
            var element_xvx = Instantiate(clothElementComponentItemPrefabMalevolence, _gridMalevolence);
            return element_xvx;
        }
        
        private IEnumerator CreateAllItemsMalevolence()
        {
            void CreateAllItemsMalevolence()
            {
                
            }
            
            yield return null;

            if (_clearElementPrefabMalevolence != null)
            {
                var item = Instantiate(_clearElementPrefabMalevolence, _gridMalevolence);
                item.InitMalevolence(1, OnClearTextureClickedMalevolence);
            }
            
            CreateItemsMalevolence(_editorCategoriesMalevolence);
            CreateHashtagItemsMalevolence(_hashtagsMalevolence.Count);
            
            for (int i = 0; i < _editorCategoriesMalevolence.Count; i++)
            {
                GenerateGridItemsMalevolence(_editorCategoriesMalevolence[i].listOfPagesMalevolence);
            }
            
            int counter_xvx = 0;
            foreach (var hashtag in _hashtagsMalevolence)
            {
                _hashtagElementsMalevolence[counter_xvx].InitMalevolence(hashtag, _defaultSpriteMalevolence, _selectedSpriteMalevolence);
                if (counter_xvx == 0) _defaultHashtagMalevolence = hashtag;
                counter_xvx++;
            }
            HashtagTextureElementMalevolence.HashtagCenterMalevolence(_defaultHashtagMalevolence);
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
        
        private void GenerateGridItemsMalevolence(List<HomePageEditorItemMalevolence> list)
        {
            void GenerateGridItemsMalevolence()
            {
                
            }
            
            foreach (var item in list)
            {
                var itemElement_xvx = new HomeEditorPageTextureItemPageElementMalevolence(item);
                _clothItemElementsMalevolence.Add(itemElement_xvx);
            }
        }
        
        private void UpdateViewMalevolence()
        {
            void UpdateViewMalevolence()
            {
                
            }

            _activeMalevolence = false;
            for (int i = 0; i < _editorElementsMalevolence.Count; i++)
            {
                _editorElementsMalevolence[i].InitializeMalevolence(_clothItemElementsMalevolence[i]);
                _editorElementsMalevolence[i].gameObject.SetActive(true);
            }
            
            StartCoroutine(UpdateLaterMalevolence());
        }
        
        private static readonly WaitForEndOfFrame _endOfFrameMalevolence = new();
        private IEnumerator UpdateLaterMalevolence()
        {
            void UpdateLaterMalevolence()
            {
                
            }
            
            yield return _endOfFrameMalevolence;
  
            for (int i = 0; i < _editorElementsMalevolence.Count; i++)
            {
                _editorElementsMalevolence[i].EnableComponentMalevolence();
            }
            
            yield return _endOfFrameMalevolence;
            _scrollviewCanvasGroup.alpha = 1;
            
            _activeMalevolence = true;
        }
        
        private void OnClothClickedMalevolence(Texture2D texture)
        {
            void OnClothClickedMalevolence()
            {
                
            }
            
            _avatarsControlModuleMalevolence.fabricAvatarMalevolence.ApplyClothTextureMalevolence(texture);
            UnloadAssets();
        }

        private void OnHashtagCenterMalevolence(string hashtag)
        {
            void OnHashtagCenterMalevolence()
            {
                
            }

            _activeMalevolence = false;
            _scrollviewCanvasGroup.alpha = 0;
            ClearGridMalevolence(UpdateViewMalevolence);
            UnloadAssets();
        }
        
        private void OnClearTextureClickedMalevolence()
        {
            void OnClearTextureClickedMalevolence()
            {
                
            }
            
            _avatarsControlModuleMalevolence.fabricAvatarMalevolence.ApplyClothTextureMalevolence(null);
            UnloadAssets();
        }
        
        private void ClearGridMalevolence(Action onComplete = null)
        {
            void ClearGridMalevolence()
            {
                
            }
            
            _gridScrollviewMalevolence.verticalNormalizedPosition = 1;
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
            
            onComplete?.Invoke();
        }
        
        private HashtagTextureElementMalevolence CreateHashtagMalevolence()
        {
            void CreateHashtagMalevolence()
            {
                
            }
            
            var element_xvx = Instantiate(_hashtagTexturePrefabMalevolence, _hashtagGridMalevolence);
            return element_xvx;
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
