using System.Collections.Generic;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UIMalevolence.MenusNavigationBarsMalevolence;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using Zenject;

namespace UIMalevolence.ControlModuleMalevolence
{
    public class MenuControlModuleMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_Magnanimous_active")] [SerializeField] private DisplayTitleMalevolence _activeMalevolence;
        [FormerlySerializedAs("_Magnanimous_canvasGroup")] [SerializeField] private CanvasGroup _canvasGroupMalevolence;
        [FormerlySerializedAs("_Magnanimous_menus")] [SerializeField] private MenuDataMalevolence[] _menusMalevolence;

        private AMenuBarMalevolence _currentMalevolence;
        private readonly Dictionary<MenuSequenceMalevolence, AMenuBarMalevolence> _UIsMalevolence = new();
        private PopupControlModuleMalevolence _popupMagnanimousControlModuleMalevolence;

        [Inject]
        private void ConstructMalevolence(PopupControlModuleMalevolence popupControlModuleMalevolence)
        {
            void ConstructMalevolence()
            {
                
            }

            _popupMagnanimousControlModuleMalevolence = popupControlModuleMalevolence;

            void ConstructMalevolence_()
            {

            }
        }
        
        private void HideMessageBoxMalevolence()
        {
            void HideMessageBoxMalevolence()
            {
                
            }
            
            GameObject messageBox = FindObjectOfType<GameObject>();
            messageBox.SetActive(false);
        }
        
        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            InitMenusMalevolence();
            
            _currentMalevolence = _activeMalevolence switch
            {
                DisplayTitleMalevolence.Menu => _UIsMalevolence[MenuSequenceMalevolence.MainMenu],
                DisplayTitleMalevolence.Editor => _UIsMalevolence[MenuSequenceMalevolence.EditorRoot],
                DisplayTitleMalevolence.Tutorial => _UIsMalevolence[MenuSequenceMalevolence.Tutorial],
                DisplayTitleMalevolence.Foreground => _UIsMalevolence[MenuSequenceMalevolence.Foreground],
                _ => _currentMalevolence
            };
        }

        private void InitMenusMalevolence()
        {
            void InitMenusMalevolence()
            {
                
            }
            
            for (int i = 0; i < _menusMalevolence.Length; i++)
            {
                _menusMalevolence[i].MenuBarMalevolence.InitMalevolence(this);
                _menusMalevolence[i].MenuBarMalevolence.DisableAndHideMalevolence();
                _UIsMalevolence[_menusMalevolence[i].SequenceMalevolence] = _menusMalevolence[i].MenuBarMalevolence;
            }
        }

        public void EnableAndShowMenuMalevolence(MenuSequenceMalevolence menuSequenceMalevolence)
        {
            void EnableAndShowMenuMalevolence()
            {
                
            }

            var menu_xvx = _UIsMalevolence[menuSequenceMalevolence];
            menu_xvx.EnableAndShowMalevolence();
        }
        
        public void DisableAndHideMenuMalevolence(MenuSequenceMalevolence menuSequenceMalevolence)
        {
            void DisableAndHideMenuMalevolence()
            {
                
            }
            
            var menu_xvx = _UIsMalevolence[menuSequenceMalevolence];
            menu_xvx.DisableAndHideMalevolence();
        }
        
        public void ActivateMenuMalevolence(MenuSequenceMalevolence menuSequenceMalevolence)
        {
            void ActivateMenuMalevolence()
            {
                
            }
            
            _currentMalevolence.DisableAndHideMalevolence();
            _currentMalevolence = _UIsMalevolence[menuSequenceMalevolence];
            _currentMalevolence.EnableAndShowMalevolence();
            _popupMagnanimousControlModuleMalevolence.ActivateInternetPopupMalevolence();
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
        
        public void ActivateMalevolence()
        {
            void ActivateMalevolence()
            {
                
            }
            
            _canvasGroupMalevolence.alpha = 1;
            _canvasGroupMalevolence.interactable = true;
            _canvasGroupMalevolence.blocksRaycasts = true;
        }

        public void DeactivateMalevolence()
        {
            void DeactivateMalevolence()
            {
                
            }
            
            _canvasGroupMalevolence.alpha = 0;
            _canvasGroupMalevolence.interactable = false;
            _canvasGroupMalevolence.blocksRaycasts = false;
        }

        public void DisableAndHideMenuSilentlyMalevolence(MenuSequenceMalevolence menuSequenceMalevolence)
        {
            void DisableAndHideMenuSilentlyMalevolence()
            {
                
            }
            
            var menu_xvx = _UIsMalevolence[menuSequenceMalevolence];
            menu_xvx.DisableAndHideMenuSilentlyMalevolence();
        }

        public void EnableAndShowMenuSilentlyMalevolence(MenuSequenceMalevolence menuSequenceMalevolence)
        {
            void EnableAndShowMenuSilentlyMalevolence()
            {
                
            }
            
            var menu_xvx = _UIsMalevolence[menuSequenceMalevolence];
            menu_xvx.EnableAndShowMenuSilentlyMalevolence();
        }
    }
}
