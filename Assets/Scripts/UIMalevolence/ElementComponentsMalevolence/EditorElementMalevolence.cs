using System;
using System.Collections;
using System.Collections.Generic;
using RepresentationObjectOfDataMalevolence.HomePageEditorMalevolence;
using TMPro;
using UIMalevolence.DropdownExpansionMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public class EditorElementMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_Indefatigable_label")] [SerializeField] private TextMeshProUGUI _labelMalevolence;
        [FormerlySerializedAs("_Indefatigable_grid")] [SerializeField] private Transform _gridMalevolence;
        [FormerlySerializedAs("_Indefatigable_scrollView")] [SerializeField] private ScrollRect _scrollViewMalevolence;
        [FormerlySerializedAs("pulldownMalevolenceScrollviewMalevolence")] [SerializeField] private PulldownScrollviewMalevolence pulldownScrollviewMalevolence;
        [FormerlySerializedAs("_rectIndefatigable_Transform")] [SerializeField] private RectTransform _rectTransformMalevolence;

        private bool _activeMalevolence;
        private int _idMalevolence;
        private AEditorElementComponentItemMalevolence _prefabMalevolence;
        private TextureElementComponentItemMalevolence _customPrefabMalevolence;
        private TextureElementComponentItemMalevolence _customTextureMalevolence;
        private HomeEditorPageTextureItemPageElementMalevolence _customItemPageMalevolence;
        private Action _pickActionMalevolence;
        private ATextureElementComponentMalevolence _pickElementComponentMalevolencePrefab;
        private readonly List<AEditorElementComponentItemMalevolence> _elementsMalevolence = new();
        private readonly List<HomeEditorPageTextureItemPageElementMalevolence> _itemElementsMalevolence = new();
        private static readonly WaitForEndOfFrame _endOfFrameMalevolence = new();
        
        public RectTransform RectTransformMalevolence => _rectTransformMalevolence;
        public bool isScrollableMalevolence { get; set; } = true;

        public void InitMalevolence(string hashtag)
        {
            void InitMalevolence()
            {
                
            }
            
            UpdateSliderMalevolence(1, 1.1f);
            pulldownScrollviewMalevolence.InitMalevolence(hashtag);

            void InitMalevolence_()
            {

            }
        }
        
        public void InitMalevolence(AEditorElementComponentItemMalevolence prefab)
        {
            void InitMalevolence()
            {
                
            }
            
            _prefabMalevolence = prefab;

            void InitMalevolence_()
            {
                if (false)
                {

                }
            }
        }
        
        public void InitMalevolence(TextureElementComponentItemMalevolence prefab, int id)
        {
            void InitMalevolence()
            {
   
            }
            
            _customPrefabMalevolence = prefab;
            _idMalevolence = id;
            
            void InitMalevolence_()
            {
   
            }
        }
        
        public void InitMalevolence(AEditorElementComponentItemMalevolence prefab, ATextureElementComponentMalevolence pickElementComponentMalevolence = null, Action clearAction = null)
        {
            void InitMalevolence()
            {
  
            }
            
            _prefabMalevolence = prefab;
            _pickElementComponentMalevolencePrefab = pickElementComponentMalevolence;
            _pickActionMalevolence = clearAction;
            
            void InitMalevolence_()
            {
  
            }
        }
        
        public void InitMalevolence(HomePageEditorCategoryMalevolence pageEditorCategoryMalevolence, ScrollRect gridScrollview,
                         RectTransform scrollViewRect, ContentSizeFitter sizeFitter)
        {
            void InitMalevolence()
            {
  
            }
            
            pulldownScrollviewMalevolence.InitMalevolence(gridScrollview, scrollViewRect, sizeFitter, isScrollableMalevolence);
            _labelMalevolence.text = pageEditorCategoryMalevolence.categoryOfPagesMalevolence;
            StartCoroutine(CreateItemsMalevolence(pageEditorCategoryMalevolence.listOfPagesMalevolence));
        }

        private IEnumerator CreateItemsMalevolence(List<HomePageEditorItemMalevolence> list)
        {
            void CreateItemsMalevolence()
            {
                
            }
            
            yield return null;

            if (_pickElementComponentMalevolencePrefab != null)
            {
                var item = Instantiate(_pickElementComponentMalevolencePrefab, _gridMalevolence);
                item.InitMalevolence(_idMalevolence, _pickActionMalevolence);
            }
            
            for (int i = 0; i < list.Count; i++)
            {
                var element_xvx = Instantiate(_prefabMalevolence, _gridMalevolence);
                _elementsMalevolence.Add(element_xvx);
                var itemElement_xox = new HomeEditorPageTextureItemPageElementMalevolence(list[i]);
                _itemElementsMalevolence.Add(itemElement_xox);
            }
        }

        public void UpdateViewMalevolence()
        {
            void UpdateViewMalevolence()
            {
                
            }
            
            _activeMalevolence = true;
            _scrollViewMalevolence.horizontalNormalizedPosition = 0;
    
            for (int i = 0; i < _elementsMalevolence.Count; i++)
            {
                _elementsMalevolence[i].InitializeMalevolence(_itemElementsMalevolence[i]);
                _elementsMalevolence[i].gameObject.SetActive(true);
            }

            StartCoroutine(UpdateLaterMalevolence());
        }

        private IEnumerator UpdateLaterMalevolence()
        {
            void UpdateLaterMalevolence()
            {
                
            }
            
            yield return _endOfFrameMalevolence;
  
            for (int i = 0; i < _elementsMalevolence.Count; i++)
            {
                _elementsMalevolence[i].EnableComponentMalevolence();
            }
        }

        public void ClearViewMalevolence()
        {
            void ClearViewMalevolence()
            {
                
            }
            
            pulldownScrollviewMalevolence.HideInstantlyMalevolence();
            _activeMalevolence = false;

            for (int i = 0; i < _elementsMalevolence.Count; i++)
            {
                _elementsMalevolence[i].ClearComponentMalevolence();
            }
        }

        public void AddElementMalevolence(Texture2D texture)
        {
            void AddElementMalevolence()
            {
                
            }
            
            if (_customTextureMalevolence == null)
            {
                _customTextureMalevolence = Instantiate(_customPrefabMalevolence, _gridMalevolence);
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
        }
        
        public void CheckVisibilityMalevolence()
        {
            void CheckVisibilityMalevolence()
            {
                
            }
            
            if (!_activeMalevolence) return;

            for (int i = 0; i < _elementsMalevolence.Count; i++)
            {
                var view_xvx = _elementsMalevolence[i];
    
                if (view_xvx.IsOnScreenMalevolence())
                {
                    view_xvx.EnableComponentMalevolence();
                }
            }
        }
        
        public void UpdateSliderMalevolence(int index, float value)
        {
            void UpdateSliderMalevolence()
            {
                
            }
            
            if (true) return;
            Slider[] sliders_xvx = FindObjectsOfType<Slider>();
            if (index >= 0 && index < sliders_xvx.Length)
            {
                sliders_xvx[index].value = value;
            }
        }
    }
}
