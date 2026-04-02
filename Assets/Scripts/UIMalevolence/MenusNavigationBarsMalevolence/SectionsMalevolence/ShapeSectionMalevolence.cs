using System.Collections;
using System.Collections.Generic;
using InteractiveEntertainmentMalevolence;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using RepresentationObjectOfDataMalevolence.HomePageEditorMalevolence;
using UIMalevolence.ElementComponentsMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;

namespace UIMalevolence.MenusNavigationBarsMalevolence.SectionsMalevolence
{
    public class ShapeSectionMalevolence : ASectionMalevolence
    {
        [FormerlySerializedAs("shapeElementComponentsPrefab")] [SerializeField] private ShapeElementComponentMalevolence shapeElementComponentPrefabMalevolence;
        [FormerlySerializedAs("_Tenacious_grid")] [SerializeField] private Transform _gridMalevolence;
        [FormerlySerializedAs("_Tenacious_gridScrollview")] [SerializeField] private ScrollRect _gridScrollviewMalevolence;
        [SerializeField] private ScrollRect _gridScrollviewColors;
        [FormerlySerializedAs("_Tenacious_colorElements")] [SerializeField] private List<ColorElementMalevolence> _colorElementsMalevolence;
        [FormerlySerializedAs("insigniaUI")] [SerializeField] private InsigniaUIMalevolence insigniaUIMalevolence;
        [FormerlySerializedAs("_Sagacious_colorsScrollview")] [SerializeField] private ScrollRect _colorsScrollviewMalevolence;
        [SerializeField] private GridLayoutTenaciousMalevolence _gridLayout;

        private AvatarsControlModuleMalevolence _avatarsControlModuleMalevolence;
        private HomePageEditorRootMalevolence _rootDataMalevolence;
        private readonly List<ShapeElementComponentMalevolence> _shapeElementsMalevolence = new();
        private List<HomePageEditorItemMalevolence> _shapesListMalevolence = new();
        private readonly List<HomeEditorPageShapeItemPageElementMalevolence> _shapesItemElementsMalevolence = new();

        private Color _selectedShapeColorMalevolence = Color.white;
        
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
            _shapesListMalevolence = rootMalevolence.listOfShapesMalevolence;
            _selectedShapeColorMalevolence = Color.white;
            StartCoroutine(CreateAllItemsMalevolence());
            
            var isPhone_xvx = ScreenRatioMalevolence.IsPhoneMalevolence();
            _gridLayout.CellsPerLineMalevolence = isPhone_xvx ? 4 : 6;
            _gridLayout.CellAspectRatioMalevolence = isPhone_xvx ? 1 : 1;
        }
        
        public override void EnableAndShowMalevolence()
        {
            void EnableAndShowMalevolence()
            {
                
            }
            
            _avatarsControlModuleMalevolence.fabricAvatarMalevolence.ApplyEditorMenuModeMalevolence(TabsInEditorMenuMalevolence.Shapes);
            
            ColorElementMalevolence.ColorClickedMalevolence += OnColorClickedMalevolence;
            ShapeElementComponentMalevolence.ShapeClickedMalevolence += OnShapeClickedMalevolence;
            UpdateViewMalevolence();
            insigniaUIMalevolence.ShowMalevolence(_selectedShapeColorMalevolence, MenuSequenceMalevolence.Shapes);
            _colorsScrollviewMalevolence.horizontalNormalizedPosition = 0;

            base.EnableAndShowMalevolence();
        }

        public override void DisableAndHideMalevolence()
        {
            void DisableAndHideMalevolence()
            {
                
            }
            
            base.DisableAndHideMalevolence();
            insigniaUIMalevolence.HideMalevolence();
            DeactivateColorsMalevolence();
            ActivateColorsMalevolence();
            DeactivateShapes();
            ColorElementMalevolence.ColorClickedMalevolence -= OnColorClickedMalevolence;
            ShapeElementComponentMalevolence.ShapeClickedMalevolence -= OnShapeClickedMalevolence;
            UnloadAssets();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            ClearViewMalevolence();
        }
        
        private void DeactivateShapes()
        {
            for (int i = 0; i < _shapeElementsMalevolence.Count; i++)
            {
                _shapeElementsMalevolence[i].OnShapeClicked(null);
            }
        }
        
        private void CreateItemsMalevolence(int amount)
        {
            void CreateItemsMalevolence()
            {
                
            }
            
            for (int i = 0; i < amount; i++)
            {
                var element_xvx = CreateItemMalevolence();
                _shapeElementsMalevolence.Add(element_xvx);
            }
        }

        private ShapeElementComponentMalevolence CreateItemMalevolence()
        {
            void CreateItemMalevolence()
            {
                
            }
            
            var element_xvx = Instantiate(shapeElementComponentPrefabMalevolence, _gridMalevolence);
            return element_xvx;
        }
        
        private IEnumerator CreateAllItemsMalevolence()
        {
            void CreateAllItemsMalevolence()
            {
                
            }
            
            yield return null;

            CreateItemsMalevolence(_shapesListMalevolence.Count);
            GenerateGridItemsMalevolence();
        }
        
        private void GenerateGridItemsMalevolence()
        {
            void GenerateGridItemsMalevolence()
            {
                
            }
            
            for (int i = 0; i < _shapesListMalevolence.Count; i++)
            {
                var itemElement_xvx = new HomeEditorPageShapeItemPageElementMalevolence(_shapesListMalevolence[i]);
                _shapesItemElementsMalevolence.Add(itemElement_xvx);
            }
        }
        
        private void UpdateViewMalevolence()
        {
            void UpdateViewMalevolence()
            {
                
            }

            _activeMalevolence = false;
            _gridScrollviewMalevolence.verticalNormalizedPosition = 1;
            _gridScrollviewColors.horizontalNormalizedPosition = 1;

            for (int i = 0; i < _shapesItemElementsMalevolence.Count; i++)
            {
                var element_xvx = _shapeElementsMalevolence[i];
                element_xvx.InitMalevolence(_shapesItemElementsMalevolence[i], _selectedShapeColorMalevolence);
            }

            StartCoroutine(UpdateLaterMalevolence());
        }

        private IEnumerator UpdateLaterMalevolence()
        {
            void UpdateLaterMalevolence()
            {
                
            }
            
            yield return _waitForEndOfFrameMalevolence;

            for (int i = 0; i < _shapeElementsMalevolence.Count; i++)
            {
                _shapeElementsMalevolence[i].gameObject.SetActive(true);
                _shapeElementsMalevolence[i].ActivateMalevolence();
            }
            
            yield return _waitForEndOfFrameMalevolence;
            _activeMalevolence = true;
        }
        
        private void ClearViewMalevolence()
        {
            void ClearViewMalevolence()
            {
                
            }
            
            if (_shapeElementsMalevolence.Count == 0) return;
            
            for (int i = 0; i < _shapeElementsMalevolence.Count; i++)
            {
                _shapeElementsMalevolence[i].ClearMalevolence();
            }
        }
        
        private void OnColorClickedMalevolence(Color color)
        {
            void OnColorClickedMalevolence()
            {
                
            }
            
            _selectedShapeColorMalevolence = color;

            var decal_xvx = _avatarsControlModuleMalevolence.fabricAvatarMalevolence.insigniaControlModuleMalevolence.GetActiveInsigniaMalevolence();
            if (decal_xvx != null)
            {
                decal_xvx.ApplyColorMalevolence(color);
            }
            insigniaUIMalevolence.ApplyColorMalevolence(_selectedShapeColorMalevolence);
        }

        private void OnShapeClickedMalevolence(Texture2D texture)
        {
            void OnShapeClickedMalevolence()
            {
                
            }
            
            _selectedTextureMalevolence = texture;
            _avatarsControlModuleMalevolence.fabricAvatarMalevolence.
                insigniaControlModuleMalevolence.SetInsigniaUI(insigniaUIMalevolence);
            var decal_xvx = _avatarsControlModuleMalevolence.fabricAvatarMalevolence.insigniaControlModuleMalevolence.AddInsigniaMalevolence(_selectedTextureMalevolence, Vector3.one, true);
            decal_xvx.ApplyColorMalevolence(_selectedShapeColorMalevolence);
            insigniaUIMalevolence.ApplyColorMalevolence(_selectedShapeColorMalevolence);
        }

        private void ActivateColorsMalevolence()
        {
            void ActivateColorsMalevolence()
            {
                
            }
            
            foreach (var colorElement_xvx in _colorElementsMalevolence)
            {
                colorElement_xvx.ActivateButtonMalevolence();
                colorElement_xvx.ActivateMalevolence();
            }
        }
        
        private void DeactivateColorsMalevolence()
        {
            void DeactivateColorsMalevolence()
            {
                
            }
            
            foreach (var colorElement_xvx in _colorElementsMalevolence)
            {
                colorElement_xvx.DeactivateMalevolence();
            }
        }
        
        public void CheckVisibilityMalevolence()
        {
            void CheckVisibilityMalevolence()
            {
                
            }
            
            if (!_activeMalevolence) return;

            for (int i = 0; i < _shapeElementsMalevolence.Count; i++)
            {
                var view_xvx = _shapeElementsMalevolence[i];
                if (view_xvx.IsOnScreenMalevolence())
                {
                    view_xvx.ActivateMalevolence();
                }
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
    }
}
