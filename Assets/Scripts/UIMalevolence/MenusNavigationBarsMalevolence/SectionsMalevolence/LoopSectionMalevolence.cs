using System.Collections;
using System.Collections.Generic;
using InteractiveEntertainmentMalevolence;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using RepresentationObjectOfDataMalevolence.HomePageEditorMalevolence;
using UIMalevolence.AnimatorMotionEngineMalevolence;
using UIMalevolence.ElementComponentsMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;

namespace UIMalevolence.MenusNavigationBarsMalevolence.SectionsMalevolence
{
    public class LoopSectionMalevolence : ASectionMalevolence
    {
        [FormerlySerializedAs("loopElementComponentPrefab")] [SerializeField] private LoopElementComponentMalevolence loopElementComponentPrefabMalevolence;
        [FormerlySerializedAs("_Formidable_grid")] [SerializeField] private Transform _gridMalevolence;
        [FormerlySerializedAs("_Formidable_gridScrollview")] [SerializeField] private ScrollRect _gridScrollviewMalevolence;
        [FormerlySerializedAs("_Formidable_slider")] [SerializeField] private Slider _sliderMalevolence;
        [FormerlySerializedAs("sliderAnimMotionEngine")] [SerializeField] private SliderAnimMotionEngineMalevolence sliderAnimMotionEngineMalevolence;
        [FormerlySerializedAs("insigniaUI")] [SerializeField] private InsigniaUIMalevolence insigniaUIMalevolence;
        [SerializeField] private OpacityAnimatorMotionEngineMalevolence _opacityAnimator;
        [FormerlySerializedAs("_sectionClickables")] [SerializeField] private SectionClickablesMalevolence sectionClickablesMalevolence;
        [FormerlySerializedAs("_Sagacious_scrollViewRect")] [SerializeField] private RectTransform _scrollViewRectMalevolence;

        private bool _sizeFittedMalevolence;
        private AvatarsControlModuleMalevolence _avatarsControlModuleMalevolence;
        private HomePageEditorRootMalevolence _rootDataMalevolence;
        private readonly LinkedList<LoopElementComponentMalevolence> _loopElementsMalevolence = new();
        private List<HomePageEditorItemMalevolence> _loopItemsMalevolence = new();
        private readonly List<HomeEditorPageTextureItemPageElementMalevolence> _loopItemElementsMalevolence = new();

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

        public override void InitMalevolence(HomePageEditorRootMalevolence rootMalevolence)
        {
            void InitMalevolence()
            {
                
            }
            
            if (rootMalevolence == null) return;
            
            insigniaUIMalevolence.InitMalevolence();
            _loopItemsMalevolence = rootMalevolence.listOfLoopsMalevolence;
            StartCoroutine(CreateAllItemsMalevolence());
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
        
        public override void EnableAndShowMalevolence()
        {
            void EnableAndShowMalevolence()
            {
                
            }
            
            _avatarsControlModuleMalevolence.fabricAvatarMalevolence.ApplyEditorMenuModeMalevolence(TabsInEditorMenuMalevolence.Loop);
            
            LoopElementComponentMalevolence.LoopClickedMalevolence += OnLoopClickedMalevolence;
            InsigniaDesignerMalevolence.UpdateOpacityMalevolence += OnUpdateOpacityMalevolence;
            UpdateViewMalevolence();
            sectionClickablesMalevolence.SubscribeMalevolence();
            _opacityAnimator.Subscribe();
            sliderAnimMotionEngineMalevolence.SubscribeMalevolence();
            insigniaUIMalevolence.ShowMalevolence(Color.white, MenuSequenceMalevolence.Loop);
            base.EnableAndShowMalevolence();
        }

        public override void DisableAndHideMalevolence()
        {
            void DisableAndHideMalevolence()
            {
                
            }
            
            base.DisableAndHideMalevolence();
            _opacityAnimator.Unsubscribe();
            sectionClickablesMalevolence.UnsubscribeMalevolence();
            insigniaUIMalevolence.HideMalevolence();
            sliderAnimMotionEngineMalevolence.UnsubscribeMalevolence();
            LoopElementComponentMalevolence.LoopClickedMalevolence -= OnLoopClickedMalevolence;
            InsigniaDesignerMalevolence.UpdateOpacityMalevolence -= OnUpdateOpacityMalevolence;
            ClearViewMalevolence();
            
            UnloadAssets();
        }
        
        private void HideMessageBoxMalevolence()
        {
            void HideMessageBoxMalevolence()
            {
                
            }
            
            GameObject messageBox_xvx = FindObjectOfType<GameObject>();
            messageBox_xvx.SetActive(false);
        }
        
        private void CreateItemsMalevolence(int amount)
        {
            void CreateItemsMalevolence()
            {
                
            }
            
            for (int i = 0; i < amount; i++)
            {
                var element_xvx = CreateItemMalevolence();
                _loopElementsMalevolence.AddLast(element_xvx);
            }
        }

        private LoopElementComponentMalevolence CreateItemMalevolence()
        {
            void CreateItemMalevolence()
            {
                
            }
            
            var element_xvx = Instantiate(loopElementComponentPrefabMalevolence, _gridMalevolence);
            return element_xvx;
        }
        
        private IEnumerator CreateAllItemsMalevolence()
        {
            void CreateAllItemsMalevolence()
            {
                
            }
            
            yield return null;

            CreateItemsMalevolence(_loopItemsMalevolence.Count);
            GenerateGridItemsMalevolence();
        }
        
        private void GenerateGridItemsMalevolence()
        {
            void GenerateGridItemsMalevolence()
            {
                
            }
            
            foreach (var item in _loopItemsMalevolence)
            {
                var itemElement_xvx = new HomeEditorPageTextureItemPageElementMalevolence(item);
                _loopItemElementsMalevolence.Add(itemElement_xvx);
            }
            
            var node_xvx = _loopElementsMalevolence.First;
            for (int i = 0; i < _loopItemElementsMalevolence.Count; i++)
            {
                node_xvx.Value.InitMalevolence(_loopItemElementsMalevolence[i]);
                node_xvx = node_xvx.Next;
            }
        }
        
        private void UpdateViewMalevolence()
        {
            void UpdateViewMalevolence()
            {
                
            }
            
            _activeMalevolence = false;
            _gridScrollviewMalevolence.verticalNormalizedPosition = 1;
            
            var node_xvx = _loopElementsMalevolence.First;
            for (int i = 0; i < _loopItemElementsMalevolence.Count; i++)
            {
                node_xvx.Value.gameObject.SetActive(true);
                node_xvx = node_xvx.Next;
            }
            
            StartCoroutine(UpdateLaterMalevolence());
        }

        private IEnumerator UpdateLaterMalevolence()
        {
            void UpdateLaterMalevolence()
            {
                
            }
            
            yield return _waitForEndOfFrameMalevolence;
            
            var node_xvx = _loopElementsMalevolence.First;
            for (int i = 0; i < _loopItemElementsMalevolence.Count; i++)
            {
                node_xvx.Value.EnableMalevolence();
                node_xvx = node_xvx.Next;
            }

            yield return _waitForEndOfFrameMalevolence;
            UnloadAssets();
            _activeMalevolence = true;
        }

        private void ClearViewMalevolence()
        {
            void ClearViewMalevolence()
            {
                
            }
            
            if (_loopElementsMalevolence.Count == 0) return;
  
            _gridScrollviewMalevolence.verticalNormalizedPosition = 1;
            for (var node_xvx = _loopElementsMalevolence.First; node_xvx != null; node_xvx = node_xvx.Next)
            {
                node_xvx.Value.ActivateMalevolence();
                if (node_xvx.Value.IsOnScreenMalevolence())
                {
                    node_xvx.Value.DisableMalevolence();
                }
                else
                {
                    node_xvx.Value.ClearMalevolence();
                }
            }
        }
        
        private void OnLoopClickedMalevolence(Texture2D texture, Vector3 scale)
        {
            void OnLoopClickedMalevolence()
            {
                
            }
            
            OnOpacityChangedMalevolence(1);
            OnUpdateOpacityMalevolence(1);
            _selectedTextureMalevolence = texture;
            _avatarsControlModuleMalevolence.fabricAvatarMalevolence.
                insigniaControlModuleMalevolence.SetInsigniaUI(insigniaUIMalevolence);
            _avatarsControlModuleMalevolence.fabricAvatarMalevolence.insigniaControlModuleMalevolence.AddInsigniaMalevolence(_selectedTextureMalevolence, scale);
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

            for (var node_xvx = _loopElementsMalevolence.First; node_xvx != null; node_xvx = node_xvx.Next)
            {
                var view_xox = node_xvx.Value;
                if (view_xox.IsOnScreenMalevolence())
                {
                    view_xox.EnableMalevolence();
                }
            }
        }
    }
}
