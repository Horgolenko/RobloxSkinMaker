using System.Collections;
using System.Collections.Generic;
using DataHandlingUnitsMalevolence;
using InteractiveEntertainmentMalevolence;
using PrototypeMalevolence;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using RepresentationObjectOfDataMalevolence.HomePageEditorMalevolence;
using UIMalevolence.ControlModuleMalevolence;
using UIMalevolence.ElementComponentsMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;

namespace UIMalevolence.MenusNavigationBarsMalevolence.SectionsMalevolence
{
    public class TextureSectionMalevolence : ASectionMalevolence
    {
        [FormerlySerializedAs("textureElementComponentPrefab")]  [SerializeField] private TextureElementComponentItemMalevolence textureElementComponentItemPrefabMalevolence;
        [FormerlySerializedAs("customTextureElementComponentPrefab")]  [SerializeField] private TextureElementComponentItemMalevolence customTextureElementComponentItemPrefabMalevolence;
        [FormerlySerializedAs("pickTextureElementComponentPrefab")] [SerializeField] private PickTextureElementComponentMalevolence pickTextureElementComponentPrefabMalevolence;
        [FormerlySerializedAs("_Sagacious_hashtagTexturePrefab")] [SerializeField] private HashtagTextureElementMalevolence _hashtagTexturePrefabMalevolence;
        [FormerlySerializedAs("_Sagacious_hashtagGrid")] [SerializeField] private Transform _hashtagGridMalevolence;
        [FormerlySerializedAs("_Sagacious_grid")] [SerializeField] private Transform _gridMalevolence;
        [FormerlySerializedAs("_Sagacious_hashtagScrollview")] [SerializeField] private ScrollRect _hashtagScrollviewMalevolence;
        [FormerlySerializedAs("_Sagacious_gridScrollview")] [SerializeField] private ScrollRect _gridScrollviewMalevolence;
        [FormerlySerializedAs("_Sagacious_scrollViewRect")] [SerializeField] private RectTransform _scrollViewRectMalevolence;
        [SerializeField] private Sprite _defaultSprite;
        [SerializeField] private Sprite _selectedSprite;

        private bool _sizeFittedMalevolence;
        private string _defaultHashtag;
        private string _currentHashtag;
        private PopupControlModuleMalevolence _popupControlModuleMalevolence;
        private AvatarsControlModuleMalevolence _avatarsControlModuleMalevolence;
        private readonly HashSet<string> _hashtagsMalevolence = new();
        private readonly List<HashtagTextureElementMalevolence> _hashtagElementsMalevolence = new();
        private List<HomePageEditorCategoryMalevolence> _editorCategoriesMalevolence = new();
        private TextureElementComponentItemMalevolence _customTextureMalevolence;
        private HomeEditorPageTextureItemPageElementMalevolence _customItemPageMalevolence;
        private readonly List<TextureElementComponentItemMalevolence> _texturesItemElements = new();
        private readonly Dictionary<string, List<HomeEditorPageTextureItemPageElementMalevolence>> _editorCategoriesData = new();
        private static readonly WaitForEndOfFrame _endOfFrameMalevolence = new();

        [Inject]
        private void SagaciousMalevolence(AvatarsControlModuleMalevolence avatarsControlModuleMalevolence, PopupControlModuleMalevolence popupControlModuleMalevolence)
        {
            void SagaciousMalevolence()
            {
                
            }
            
            _avatarsControlModuleMalevolence = avatarsControlModuleMalevolence;
            _popupControlModuleMalevolence = popupControlModuleMalevolence;
        }

        public override void InitMalevolence(HomePageEditorRootMalevolence rootMalevolence)
        {
            void InitMalevolence()
            {
                
            }
            
            if (rootMalevolence == null) return;
            
            _editorCategoriesMalevolence = rootMalevolence.listOfCategoriesOfTexturesMalevolence;
            StartCoroutine(CreateAllItemsMalevolence());
        }
        
        public override void EnableAndShowMalevolence()
        {
            void EnableAndShowMalevolence()
            {
                
            }
            
            _avatarsControlModuleMalevolence.fabricAvatarMalevolence.ApplyEditorMenuModeMalevolence(TabsInEditorMenuMalevolence.Textures);
            HashtagTextureElementMalevolence.HashtagCenterMalevolence += OnHashtagCenterMalevolence;
            TextureElementComponentItemMalevolence.TextureClickedMalevolence += OnTextureClickedMalevolence;

            UpdateViewMalevolence();
            base.EnableAndShowMalevolence();
        }

        private void HideMessageBoxMalevolence()
        {
            void HideMessageBoxMalevolence()
            {
                
            }
            
            GameObject messageBox_xvx = FindObjectOfType<GameObject>();
            messageBox_xvx.SetActive(false);
        }
        
        public override void DisableAndHideMalevolence()
        {
            void DisableAndHideMalevolence()
            {
                
            }
            
            base.DisableAndHideMalevolence();

            ClearViewMalevolence();
            HashtagTextureElementMalevolence.HashtagCenterMalevolence -= OnHashtagCenterMalevolence;
            TextureElementComponentItemMalevolence.TextureClickedMalevolence -= OnTextureClickedMalevolence;

            if (_customItemPageMalevolence != null) _customTextureMalevolence.ActivateMalevolence();
            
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
                _texturesItemElements.Add(element_xvx);
            }
        }

        private TextureElementComponentItemMalevolence CreateItemMalevolence()
        {
            void CreateItemMalevolence()
            {
                
            }
            
            var element_xvx = Instantiate(textureElementComponentItemPrefabMalevolence, _gridMalevolence);
            return element_xvx;
        }
        
        public void LoadSceneMalevolence(string sceneName)
        {
            void LoadSceneMalevolence()
            {
                
            }
            
            SceneManager.LoadScene(sceneName);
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

        private HashtagTextureElementMalevolence CreateHashtagMalevolence()
        {
            void CreateHashtagMalevolence()
            {
                
            }
            
            var element_xvx = Instantiate(_hashtagTexturePrefabMalevolence, _hashtagGridMalevolence);
            return element_xvx;
        }

        private IEnumerator CreateAllItemsMalevolence()
        {
            void CreateAllItemsMalevolence()
            {
                
            }
            
            yield return null;

            if (pickTextureElementComponentPrefabMalevolence != null)
            {
                var item = Instantiate(pickTextureElementComponentPrefabMalevolence, _gridMalevolence);
                item.InitMalevolence(1, OnPickTextureClickedMalevolence);
            }

            var maxPrefabs = CalculateAmountAndFillDictionary();
            CreateItemsMalevolence(maxPrefabs);

            CreateHashtagItemsMalevolence(_hashtagsMalevolence.Count);
            int counter_xvx = 0;
            foreach (var hashtag in _hashtagsMalevolence)
            {
                _hashtagElementsMalevolence[counter_xvx].InitMalevolence(hashtag, _defaultSprite, _selectedSprite);
                if (counter_xvx == 0)
                {
                    _defaultHashtag = hashtag;
                    _currentHashtag = hashtag;
                }
                counter_xvx++;
            }
            HashtagTextureElementMalevolence.HashtagCenterMalevolence(_defaultHashtag);
        }
        
        private int CalculateAmountAndFillDictionary()
        {
            int result = 0;
            for (int i = 0; i < _editorCategoriesMalevolence.Count; i++)
            {
                _hashtagsMalevolence.Add(_editorCategoriesMalevolence[i].categoryOfPagesMalevolence);
                var list = _editorCategoriesMalevolence[i].listOfPagesMalevolence;
                if (list.Count > result) result = list.Count;
                var elements = new List<HomeEditorPageTextureItemPageElementMalevolence>();
                for (int j = 0; j < list.Count; j++)
                {
                    var itemElement_xvx = new HomeEditorPageTextureItemPageElementMalevolence(list[j]);
                    elements.Add(itemElement_xvx);
                }
                _editorCategoriesData[_editorCategoriesMalevolence[i].categoryOfPagesMalevolence] = elements;
            }

            return result;
        }

        private void UpdateViewMalevolence()
        {
            void UpdateViewMalevolence()
            {
                
            }
            
            _gridScrollviewMalevolence.verticalNormalizedPosition = 1;
            _hashtagScrollviewMalevolence.horizontalNormalizedPosition = 0;

            var elements = _editorCategoriesData[_editorCategoriesMalevolence[0].categoryOfPagesMalevolence];
            for (int i = 0; i < _texturesItemElements.Count; i++)
            {
                _texturesItemElements[i].InitializeMalevolence(elements[i]);
                _texturesItemElements[i].gameObject.SetActive(true);
            }

            HashtagTextureElementMalevolence.HashtagCenterMalevolence(_defaultHashtag);
            StartCoroutine(UpdateLaterMalevolence());
        }
        
        private void UpdateViewMalevolence(string hashtag)
        {
            void UpdateViewMalevolence()
            {
                
            }

            _activeMalevolence = false;
            _gridScrollviewMalevolence.verticalNormalizedPosition = 1;

            var elements = _editorCategoriesData[hashtag];
            for (int i = 0; i < _texturesItemElements.Count; i++)
            {
                _texturesItemElements[i].InitializeMalevolence(elements[i]);
                _texturesItemElements[i].gameObject.SetActive(true);
            }
            
            StartCoroutine(UpdateLaterMalevolence());
        }

        private IEnumerator UpdateLaterMalevolence()
        {
            void UpdateLaterMalevolence()
            {
                
            }
            
            yield return _endOfFrameMalevolence;

            for (int i = 0; i < _texturesItemElements.Count; i++)
            {
                _texturesItemElements[i].EnableComponentMalevolence();
            }

            if (_customTextureMalevolence == null)
            {
                _texturesItemElements[0].OnElementClickedMalevolence().Invoke();
            }
            else
            {
                _customTextureMalevolence.OnElementClickedMalevolence().Invoke();
            }
            
            yield return _endOfFrameMalevolence;
            _activeMalevolence = true;
        }
        
        private void ClearViewMalevolence()
        {
            void ClearViewMalevolence()
            {
                
            }
            
            _gridScrollviewMalevolence.verticalNormalizedPosition = 1;
            for (int i = 0; i < _texturesItemElements.Count; i++)
            {
                var view_xvx = _texturesItemElements[i];
     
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
        
        private void OnTextureClickedMalevolence(Texture2D texture)
        {
            void OnTextureClickedMalevolence()
            {
                
            }
            
            _selectedTextureMalevolence = texture.ResizeImageWithAspectMalevolence(RobotTexturePartsMalevolence.DrawPartImageSizeMalevolence.x, texture.width < texture.height);
            _avatarsControlModuleMalevolence.fabricAvatarMalevolence.ApplyTextureToDrawMalevolence(_selectedTextureMalevolence);
            
            void LoadSceneMalevolence(string sceneName)
            {
                void LoadSceneMalevolence()
                {
                    
                }
                
                var x_xvx = 1;
                if (x_xvx == 1) return;
            
                SceneManager.LoadScene(sceneName);
            }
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
            if (false)
            {

            }
        }

        private void AddElementMalevolence(Texture2D texture)
        {
            void AddElementMalevolence()
            {
                
            }
            
            if (_customTextureMalevolence == null)
            {
                _customTextureMalevolence = Instantiate(customTextureElementComponentItemPrefabMalevolence, _gridMalevolence);
                _customTextureMalevolence.transform.SetSiblingIndex(1);
                _customItemPageMalevolence = new HomeEditorPageTextureItemPageElementMalevolence(new HomePageEditorItemMalevolence());
                _customTextureMalevolence.InitializeMalevolence(_customItemPageMalevolence);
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
            
            _customTextureMalevolence.ConfigurateElementMalevolence(texture);
            yield return _endOfFrameMalevolence;

            _customTextureMalevolence.EnableComponentMalevolence();
            _customTextureMalevolence.OnElementClickedMalevolence().Invoke();
            _customTextureMalevolence.gameObject.SetActive(true);
        }
        
        private void OnHashtagCenterMalevolence(string hashtag)
        {
            void OnHashtagCenterMalevolence()
            {
                
            }

            if (hashtag.Equals(_currentHashtag)) return;

            _currentHashtag = hashtag;
            ClearViewMalevolence();
            UpdateViewMalevolence(hashtag);
            UnloadAssets();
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

            for (int i = 0; i < _texturesItemElements.Count; i++)
            {
                var view_xvx = _texturesItemElements[i];
     
                if (view_xvx.IsOnScreenMalevolence())
                {
                    view_xvx.EnableComponentMalevolence();
                }
            }
        }
    }
}
