using System.Collections;
using System.Collections.Generic;
using DataHandlingUnitsMalevolence;
using InteractiveEntertainmentMalevolence;
using PrototypeMalevolence;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using RepresentationObjectOfDataMalevolence.HomePageEditorMalevolence;
using UIMalevolence.ControlModuleMalevolence;
using UIMalevolence.ElementComponentsMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;

namespace UIMalevolence.MenusNavigationBarsMalevolence.SectionsMalevolence
{
    public class ColorsSectionMalevolence : ASectionMalevolence
    {
        private static readonly Color[] _colorsMalevolence = 
        {
            new(0.3372549f, 0.2666667f, 0.9411765f, 1),
            Color.black, 
            new(0.9137256f, 0.6313726f, 0.6352941f, 1),
            new(0.427451f, 0.5137255f, 0.937255f, 1),
            new(1f, 0.7372549f, 0.06666667f, 1),
            new(0.9960785f, 0.2588235f, 0.254902f, 1),
            new(0.427451f, 0.5137255f, 0.937255f, 1),
            new(0.1960784f, 0.764706f, 0.9490197f, 1),
            new(0.4196079f, 0.1803922f, 0.9294118f, 1),
            new(0.1058824f, 0.9607844f, 0.7058824f, 1),
            new(0.8627452f, 0.1764706f, 0.9647059f, 1),
            new(0.1764706f, 0.1372549f, 0.7215686f, 1),
            new(0.6f, 0.3019608f, 0.3098039f, 1)
        };

        [FormerlySerializedAs("_chooseColorPrefab")] [SerializeField] private ChooseColorElementMalevolence _chooseColorPrefabMalevolence;
        [FormerlySerializedAs("colorElementResplendent")] [SerializeField] private ColorElementMalevolence colorElementMalevolence;
        [FormerlySerializedAs("_Munificent_grid")] [SerializeField] private Transform _gridMalevolence;
        [FormerlySerializedAs("_Munificent_gridScrollview")] [SerializeField] private ScrollRect _gridScrollviewMalevolence;
        [SerializeField] private Button _chooseColor;

        private ChooseColorElementMalevolence _chosenColor;
        private AvatarsControlModuleMalevolence _avatarsControlModuleMalevolence;
        private SectionControlModuleMalevolence _sectionControlModuleMalevolence;
        private readonly LinkedList<ColorElementMalevolence> _colorsElementsMalevolence = new();

        [Inject]
        private void ConstructMalevolence(AvatarsControlModuleMalevolence avatarsControlModuleMalevolence, UIControlModuleMalevolence uiControlModuleMalevolence)
        {
            void ConstructMalevolence()
            {
 
            }
            
            _avatarsControlModuleMalevolence = avatarsControlModuleMalevolence;
            _sectionControlModuleMalevolence = uiControlModuleMalevolence.SectionControlModuleMalevolence;
            
            void ConstructMalevolence_()
            {
 
            }
        }

        private void Awake()
        {
            void AwakeMalevolence()
            {
 
            }
            
            _chooseColor.onClick.AddListener(OnColorChooseClick);
        }

        private void OnColorChooseClick()
        {
            ColorChooseElementMalevolence.ChooseColorMalevolence.Invoke();
            _sectionControlModuleMalevolence.ShowSectionMalevolence(MenuSequenceMalevolence.ColorChoose);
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
        
        public override void InitMalevolence(HomePageEditorRootMalevolence rootMalevolence)
        {
            void InitMalevolence()
            {
                
            }
            
            StartCoroutine(CreateAllItemsMalevolence());
        }

        public override void EnableAndShowMalevolence()
        {
            void EnableAndShowMalevolence()
            {
                
            }
            
            _avatarsControlModuleMalevolence.fabricAvatarMalevolence.ApplyEditorMenuModeMalevolence(TabsInEditorMenuMalevolence.Colors);
            ColorElementMalevolence.ColorClickedMalevolence += OnColorClickedMalevolence;
            ColorChooseSectionMalevolence.ColorSelected += OnColorChosenMalevolence;
            UpdateViewMalevolence();
            base.EnableAndShowMalevolence();
        }

        public override void DisableAndHideMalevolence()
        {
            void DisableAndHideMalevolence()
            {
                
            }
            
            base.DisableAndHideMalevolence();
            ClearGridMalevolence();
            ColorElementMalevolence.ColorClickedMalevolence -= OnColorClickedMalevolence;
            ColorChooseSectionMalevolence.ColorSelected -= OnColorChosenMalevolence;
            UnloadAssets();
        }

        private ColorElementMalevolence CreateItemMalevolence()
        {
            void CreateItemMalevolence()
            {
                
            }
            
            var element_xvx = Instantiate(colorElementMalevolence, _gridMalevolence);
            return element_xvx;
        }
        
        private IEnumerator CreateAllItemsMalevolence()
        {
            void CreateAllItemsMalevolence()
            {
                
            }
            
            yield return null;

            _chosenColor = Instantiate(_chooseColorPrefabMalevolence, _gridMalevolence);
            _chosenColor.DeactivateMalevolence();
            
            for (int i = 0; i < _colorsMalevolence.Length; i++)
            {
                var element_xvx = CreateItemMalevolence();
                element_xvx.InitMalevolence(_colorsMalevolence[i]);
                _colorsElementsMalevolence.AddLast(element_xvx);
            }
        }
        
        private void UpdateViewMalevolence()
        {
            void UpdateViewMalevolence()
            {
                
            }
            
            _gridScrollviewMalevolence.verticalNormalizedPosition = 1;
            for (var node_xvx = _colorsElementsMalevolence.First; node_xvx != null; node_xvx = node_xvx.Next)
            {
                node_xvx.Value.gameObject.SetActive(true);
            }
            
            _colorsElementsMalevolence.First.Value.DeactivateButtonMalevolence();
        }
        
        private void OnColorChosenMalevolence(Color color)
        {
            void OnColorChosenMalevolence()
            {
                
            }
            
            _chosenColor.InitMalevolence(color);
            _chosenColor.ActivateMalevolence();
            _chosenColor.DeactivateButtonMalevolence();
            
            OnColorClickedMalevolence(color);
        }
        
        private void OnColorClickedMalevolence(Color color)
        {
            void OnColorClickedMalevolence()
            {

            }
            
            _selectedTextureMalevolence = new Texture2D(
                RobotTexturePartsMalevolence.DrawPartImageSizeMalevolence.x, 
                RobotTexturePartsMalevolence.DrawPartImageSizeMalevolence.y);
            _selectedTextureMalevolence.FillImageWithOneColorMalevolence(color);
            _avatarsControlModuleMalevolence.fabricAvatarMalevolence.ApplyTextureOpacityMalevolence(color.a);
            _avatarsControlModuleMalevolence.fabricAvatarMalevolence.ApplyTextureToDrawMalevolence(_selectedTextureMalevolence);
        }

        private void ClearGridMalevolence()
        {
            void ClearGridMalevolence()
            {
                
            }
            
            for (var node_xvx = _colorsElementsMalevolence.First; node_xvx != null; node_xvx = node_xvx.Next)
            {
                node_xvx.Value.ActivateButtonMalevolence();
                node_xvx.Value.gameObject.SetActive(false);
            }
        }
    }
}
