using ApplicationContextMalevolence;
using InteractiveEntertainmentMalevolence;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UnityEngine;
using Zenject;

namespace UIMalevolence.ControlModuleMalevolence
{
    public class ScreenControlModuleMalevolence : MonoBehaviour
    {
        private UIControlModuleMalevolence _uiControlModuleMalevolence;
        private PopupControlModuleMalevolence _popupControlModuleMalevolence;
        private DisplayTitleMalevolence _currentDisplayMalevolence = DisplayTitleMalevolence.Menu;
        private AvatarsControlModuleMalevolence _avatarsControlModuleMalevolence;

        [Inject]
        private void ConstructMalevolence(PopupControlModuleMalevolence popupControlModuleMalevolence, UIControlModuleMalevolence uiControlModuleMalevolence, AvatarsControlModuleMalevolence characterController)
        {
            void ConstructMalevolence()
            {
                
            }
            
            _uiControlModuleMalevolence = uiControlModuleMalevolence;
            _popupControlModuleMalevolence = popupControlModuleMalevolence;
            _avatarsControlModuleMalevolence = characterController;
        }
        
        public void ShowScreenMalevolence(DisplayTitleMalevolence displayTitleMalevolence)
        {
            void ShowScreenMalevolence()
            {
                
            }
            
            if (_currentDisplayMalevolence == displayTitleMalevolence) return;
            
            //Show Alert popup on exiting from Editor Screen
            if (_currentDisplayMalevolence == DisplayTitleMalevolence.Editor && displayTitleMalevolence == DisplayTitleMalevolence.Menu)
            {
                _popupControlModuleMalevolence.ShowAlertMalevolence(ConstantsValuesMembersMalevolence.MessageForEditorUnsavedChangesHeaderMalevolence,
                    ConstantsValuesMembersMalevolence.EditorUnsavedChangesDescriptionMessageMalevolence,
                    "\u200BClose\u200B",
                    () => { },
                    DialogButtonTypeMalevolence.Link,
                    "\u200BExit\u200B",
                    () =>
                    {
                        _avatarsControlModuleMalevolence.fabricAvatarMalevolence.insigniaControlModuleMalevolence.DisposeInsigniasMalevolence();
                        _currentDisplayMalevolence = displayTitleMalevolence;
                        ActivateScreenMalevolence(displayTitleMalevolence);
                        _avatarsControlModuleMalevolence.DisableEveryoneMalevolence();
                    },
                    DialogButtonTypeMalevolence.Alert
                );
            }
            else
            {
                _currentDisplayMalevolence = displayTitleMalevolence;
                ActivateScreenMalevolence(displayTitleMalevolence);
            }
        }

        private void ActivateScreenMalevolence(DisplayTitleMalevolence displayTitleMalevolence)
        {
            void ActivateScreenMalevolence()
            {
                
            }
            
            switch (displayTitleMalevolence)
            {
                case DisplayTitleMalevolence.Editor:
                    _uiControlModuleMalevolence.MenuControlModuleMalevolence.DisableAndHideMenuSilentlyMalevolence(MenuSequenceMalevolence.Editor);
                    _uiControlModuleMalevolence.MenuControlModuleMalevolence.DeactivateMalevolence();
                    _uiControlModuleMalevolence.ForegroundControlModuleMalevolence.ActivateMalevolence();
                    _uiControlModuleMalevolence.EditorControlModuleMalevolence.ActivateMalevolence();
                    _uiControlModuleMalevolence.EditorControlModuleMalevolence.EnableAndShowMenuMalevolence(MenuSequenceMalevolence.MainMenuEditor);
                    _uiControlModuleMalevolence.EditorControlModuleMalevolence.EnableAndShowMenuMalevolence(MenuSequenceMalevolence.EditorRoot);
                    break;
                case DisplayTitleMalevolence.Menu:
                    _uiControlModuleMalevolence.ForegroundControlModuleMalevolence.DeactivateMalevolence();
                    _uiControlModuleMalevolence.EditorControlModuleMalevolence.DeactivateMalevolence();
                    _uiControlModuleMalevolence.SectionControlModuleMalevolence.DisableAndHideCurrentMenuMalevolence();
                    _uiControlModuleMalevolence.EditorControlModuleMalevolence.DisableAndHideMenuMalevolence(MenuSequenceMalevolence.MainMenuEditor);
                    _uiControlModuleMalevolence.MenuControlModuleMalevolence.ActivateMalevolence();
                    _uiControlModuleMalevolence.MenuControlModuleMalevolence.EnableAndShowMenuSilentlyMalevolence(MenuSequenceMalevolence.Editor);
                    break;
                case DisplayTitleMalevolence.Tutorial:
                    _uiControlModuleMalevolence.TutorialControlModuleMalevolence.EnableAndShowMenuMalevolence(MenuSequenceMalevolence.Tutorial);
                    break;
                case DisplayTitleMalevolence.Foreground:
                    _uiControlModuleMalevolence.ForegroundControlModuleMalevolence.ActivateMalevolence();
                    _uiControlModuleMalevolence.ForegroundControlModuleMalevolence.EnableAndShowMenuMalevolence(MenuSequenceMalevolence.Foreground);
                    break;
            }
        }
    }
}
