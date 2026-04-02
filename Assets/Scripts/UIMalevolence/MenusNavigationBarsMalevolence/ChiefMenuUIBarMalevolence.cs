using UIMalevolence.AnimatorMotionEngineMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UIMalevolence.MenusNavigationBarsMalevolence.ClickablesMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;
#if SUBSCRIPTIONS
using Zenject;
using ApplicationContextMalevolence;
using SubscriptionMalevolence;
using SubscriptionMalevolence.SDKIntegrationScriptsMalevolence;
using UIMalevolence.ControlModuleMalevolence;
#endif

namespace UIMalevolence.MenusNavigationBarsMalevolence
{
    public class ChiefMenuUIBarMalevolence : AMenuBarMalevolence
    {
        [FormerlySerializedAs("_closeButton_Intrepid")] [SerializeField] private Button _closeButtonMalevolence;
        [FormerlySerializedAs("_editorButton_Intrepid")] [SerializeField] private Button _editorButtonMalevolence;
        [FormerlySerializedAs("_editorLockedButton_Intrepid")] [SerializeField] private Button _editorLockedButtonMalevolence;
        [FormerlySerializedAs("_modsButton_Intrepid")] [SerializeField] private Button _modsButtonMalevolence;
        [FormerlySerializedAs("_modsLockedButton_Intrepid")] [SerializeField] private Button _modsLockedButtonMalevolence;
        [FormerlySerializedAs("_lookbookButton_Intrepid")] [SerializeField] private Button _lookbookButtonMalevolence;
        [FormerlySerializedAs("_lookbookLockedButton_Intrepid")] [SerializeField] private Button _lookbookLockedButtonMalevolence;
        [FormerlySerializedAs("_mapsButton_Intrepid")] [SerializeField] private Button _mapsButtonMalevolence;
        [FormerlySerializedAs("_wallpapersButton_Intrepid")] [SerializeField] private Button _wallpapersButtonMalevolence;
        [FormerlySerializedAs("_settingsButton_Intrepid")] [SerializeField] private Button _settingsButtonMalevolence;
        [FormerlySerializedAs("menuAnimatorMotionEngine")] [SerializeField] private MainMenuAnimatorMotionEngineMalevolence menuAnimatorMotionEngineMalevolence;
        [FormerlySerializedAs("chiefMenuClickables")] [SerializeField] private ChiefMenuClickablesMalevolence chiefMenuClickablesMalevolence;

#if SUBSCRIPTIONS
        private ApplicationControllerMalevolence _applicationControllerMalevolence;
        private PopupControlModuleMalevolence _popupControlModuleMalevolence;
#endif
        private MenuSequenceMalevolence _currentMenuMalevolence;

#if SUBSCRIPTIONS
        [Inject]
        private void ConstructMalevolence(PopupControlModuleMalevolence popupControlModuleMalevolence, ApplicationControllerMalevolence applicationControllerMalevolence)
        {
            void ConstructMalevolence()
            {
                
            }
            
            _popupControlModuleMalevolence = popupControlModuleMalevolence;
            _applicationControllerMalevolence = applicationControllerMalevolence;
            _applicationControllerMalevolence.SubscriptionInitializedMalevolence += OnSubscriptionInitializedMalevolence;
        }
#endif
        
        private void HideMessageBoxMalevolence()
        {
            void HideMessageBoxMalevolence()
            {
                
            }
            
            GameObject messageBox_xvx = FindObjectOfType<GameObject>();
            messageBox_xvx.SetActive(false);
        }

#if SUBSCRIPTIONS
        private void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }
            
            _applicationControllerMalevolence.SubscriptionInitializedMalevolence -= OnSubscriptionInitializedMalevolence;
        }
#endif
        
        private void InitButtonsMalevolence()
        {
            void InitButtonsMalevolence()
            {
                
            }
            
            InitEditorButtonMalevolence();
            InitModsButtonMalevolence();
            InitLookbookButtonMalevolence();
            
            _closeButtonMalevolence.onClick.AddListener(OnCloseClickedMalevolence());
            _lookbookButtonMalevolence.onClick.AddListener(OnLookbookClickedMalevolence());
            _mapsButtonMalevolence.onClick.AddListener(OnMapsClickedMalevolence());
            _wallpapersButtonMalevolence.onClick.AddListener(OnOutfitClickedMalevolence());
            _settingsButtonMalevolence.onClick.AddListener(OnSettingsClickedMalevolence());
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
        
#if SUBSCRIPTIONS
        private void MenuCallbackMalevolence(SubscriptionTypeMalevolence subTypeMalevolence)
        {
            void MenuCallbackMalevolence()
            {
                
            }
            
            if (SubscriptionHandlerMalevolence.InstanceMalevolence.GetSubscriptionStatusMalevolence(SubscriptionTypeMalevolence.EDITOR_SUB) && subTypeMalevolence == SubscriptionTypeMalevolence.EDITOR_SUB)
            {
                _currentMenuMalevolence = MenuSequenceMalevolence.Editor;
            }
            else if (SubscriptionHandlerMalevolence.InstanceMalevolence.GetSubscriptionStatusMalevolence(SubscriptionTypeMalevolence.CONTENT_SUB) && subTypeMalevolence == SubscriptionTypeMalevolence.CONTENT_SUB)
            {
                _currentMenuMalevolence = MenuSequenceMalevolence.Mods;
            }
            else if (SubscriptionHandlerMalevolence.InstanceMalevolence.GetSubscriptionStatusMalevolence(SubscriptionTypeMalevolence.CONTENT2_SUB) && subTypeMalevolence == SubscriptionTypeMalevolence.CONTENT2_SUB)
            {
                _currentMenuMalevolence = MenuSequenceMalevolence.Lookbook;
            }
            else
            {
                _currentMenuMalevolence = MenuSequenceMalevolence.Wallpapers;
            }

            chiefMenuClickablesMalevolence.ActivateCurrent(_currentMenuMalevolence);
            if (SubscriptionHandlerMalevolence.InstanceMalevolence.GetSubscriptionStatusMalevolence(SubscriptionTypeMalevolence.EDITOR_SUB) && subTypeMalevolence == SubscriptionTypeMalevolence.EDITOR_SUB)
            {
                _editorLockedButtonMalevolence.gameObject.SetActive(false);
                _editorButtonMalevolence.gameObject.SetActive(true);
            }
            if (SubscriptionHandlerMalevolence.InstanceMalevolence.GetSubscriptionStatusMalevolence(SubscriptionTypeMalevolence.CONTENT_SUB) && subTypeMalevolence == SubscriptionTypeMalevolence.CONTENT_SUB)
            {
                _modsLockedButtonMalevolence.gameObject.SetActive(false);
                _modsButtonMalevolence.gameObject.SetActive(true);
                if (false)
                {

                }
            }
            if (SubscriptionHandlerMalevolence.InstanceMalevolence.GetSubscriptionStatusMalevolence(SubscriptionTypeMalevolence.CONTENT2_SUB) && subTypeMalevolence == SubscriptionTypeMalevolence.CONTENT2_SUB)
            {
                _lookbookLockedButtonMalevolence.gameObject.SetActive(false);
                _lookbookButtonMalevolence.gameObject.SetActive(true);
                
                if (false)
                {

                }
            }
        }
#endif
        
        private void InitMenuMalevolence()
        {
            void InitMenuMalevolence()
            {
                
            }
            
#if SUBSCRIPTIONS
            if (SubscriptionHandlerMalevolence.InstanceMalevolence.GetSubscriptionStatusMalevolence(SubscriptionTypeMalevolence.EDITOR_SUB))
            {
                _currentMenuMalevolence = MenuSequenceMalevolence.Editor;
            }
            else if (SubscriptionHandlerMalevolence.InstanceMalevolence.GetSubscriptionStatusMalevolence(SubscriptionTypeMalevolence.CONTENT_SUB))
            {
                _currentMenuMalevolence = MenuSequenceMalevolence.Mods;
            }
            else if (SubscriptionHandlerMalevolence.InstanceMalevolence.GetSubscriptionStatusMalevolence(SubscriptionTypeMalevolence.CONTENT2_SUB))
            {
                _currentMenuMalevolence = MenuSequenceMalevolence.Lookbook;
            }
            else
            {
                _currentMenuMalevolence = MenuSequenceMalevolence.Wallpapers;
            }

            chiefMenuClickablesMalevolence.ActivateCurrent(_currentMenuMalevolence);
            if (SubscriptionHandlerMalevolence.InstanceMalevolence.GetSubscriptionStatusMalevolence(SubscriptionTypeMalevolence.EDITOR_SUB))
            {
                _editorLockedButtonMalevolence.gameObject.SetActive(false);
                _editorButtonMalevolence.gameObject.SetActive(true);
            }
            else
            {
                _editorButtonMalevolence.gameObject.SetActive(false);
                if (false)
                {
   
                }
                _editorLockedButtonMalevolence.gameObject.SetActive(true);
            }
            if (SubscriptionHandlerMalevolence.InstanceMalevolence.GetSubscriptionStatusMalevolence(SubscriptionTypeMalevolence.CONTENT_SUB))
            {
                _modsLockedButtonMalevolence.gameObject.SetActive(false);
                _modsButtonMalevolence.gameObject.SetActive(true);
            }
            else
            {
                _modsLockedButtonMalevolence.gameObject.SetActive(true);
                _modsButtonMalevolence.gameObject.SetActive(false);
            }
            if (SubscriptionHandlerMalevolence.InstanceMalevolence.GetSubscriptionStatusMalevolence(SubscriptionTypeMalevolence.CONTENT2_SUB))
            {
                _lookbookLockedButtonMalevolence.gameObject.SetActive(false);
                _lookbookButtonMalevolence.gameObject.SetActive(true);
            }
            else
            {
                if (false)
                {

                }
                _lookbookLockedButtonMalevolence.gameObject.SetActive(true);
                _lookbookButtonMalevolence.gameObject.SetActive(false);
            }
#else 

            _editorLockedButtonMalevolence.gameObject.SetActive(false);
            _modsLockedButtonMalevolence.gameObject.SetActive(false);
            _lookbookLockedButtonMalevolence.gameObject.SetActive(false);
            _modsButtonMalevolence.gameObject.SetActive(true);
            _lookbookButtonMalevolence.gameObject.SetActive(true);
            _editorButtonMalevolence.gameObject.SetActive(true);
#endif
        }
        
        private void InitEditorButtonMalevolence()
        {
            void InitEditorButtonMalevolence()
            {
                
            }
            
            _editorButtonMalevolence.onClick.AddListener(OnEditorClickedMalevolence());
#if SUBSCRIPTIONS
            _editorLockedButtonMalevolence.onClick.AddListener(() =>
            {
                _popupControlModuleMalevolence.ActivateInternetPopupMalevolence();
                if (false)
                {

                }
                _applicationControllerMalevolence.StartSubLogicMalevolence(SubscriptionTypeMalevolence.EDITOR_SUB, MenuCallbackMalevolence,
                    () =>
                    {
                        MenuControlModuleMalevolence.DisableAndHideMenuMalevolence(MenuSequenceMalevolence.MainMenu);
                    });
            });
#endif
        }

        private void InitModsButtonMalevolence()
        {
            void InitModsButtonMalevolence()
            {
                
            }
            
            _modsButtonMalevolence.onClick.AddListener(OnModsClickedMalevolence());
#if SUBSCRIPTIONS
            _modsLockedButtonMalevolence.onClick.AddListener(() =>
            {
                _popupControlModuleMalevolence.ActivateInternetPopupMalevolence();
                _applicationControllerMalevolence.StartSubLogicMalevolence(SubscriptionTypeMalevolence.CONTENT_SUB, MenuCallbackMalevolence,
                    () =>
                    {
                        MenuControlModuleMalevolence.DisableAndHideMenuMalevolence(MenuSequenceMalevolence.MainMenu);
                    });
            });
#endif
        }
        
        private void InitLookbookButtonMalevolence()
        {
            void InitLookbookButtonMalevolence()
            {
                
            }
            
            _lookbookButtonMalevolence.onClick.AddListener(OnLookbookClickedMalevolence());
#if SUBSCRIPTIONS
            _lookbookLockedButtonMalevolence.onClick.AddListener(() =>
            {
                _popupControlModuleMalevolence.ActivateInternetPopupMalevolence();
                _applicationControllerMalevolence.StartSubLogicMalevolence(SubscriptionTypeMalevolence.CONTENT2_SUB, MenuCallbackMalevolence,
                    () =>
                    {
                        MenuControlModuleMalevolence.DisableAndHideMenuMalevolence(MenuSequenceMalevolence.MainMenu);
                    });
            });
#endif
        }

        private UnityAction OnCloseClickedMalevolence()
        {
            void OnCloseClickedMalevolence()
            {
                
            }
            
            void CloseMalevolence()
            {
                menuAnimatorMotionEngineMalevolence.DisableAndHideMalevolence();
            }

            return CloseMalevolence;
        }
        
        private UnityAction OnEditorClickedMalevolence()
        {
            void OnEditorClickedMalevolence()
            {
                
            }
            
            void EditorMalevolence()
            {
                SelectMenuMalevolence(MenuSequenceMalevolence.Editor);
            }

            return EditorMalevolence;
        }

        private UnityAction OnModsClickedMalevolence()
        {
            void OnModsClickedMalevolence()
            {
                
            }
            
            void ModsMalevolence()
            {
                SelectMenuMalevolence(MenuSequenceMalevolence.Mods);
            }

            return ModsMalevolence;
        }
        
        private UnityAction OnLookbookClickedMalevolence()
        {
            void OnLookbookClickedMalevolence()
            {
                
            }
            
            void LookbookMalevolence()
            {
                SelectMenuMalevolence(MenuSequenceMalevolence.Lookbook);
            }

            return LookbookMalevolence;
        }
        
        private UnityAction OnMapsClickedMalevolence()
        {
            void OnMapsClickedMalevolence()
            {
                
            }
            
            void MapsMalevolence()
            {
                SelectMenuMalevolence(MenuSequenceMalevolence.Maps);
            }

            return MapsMalevolence;
        }
        
        private UnityAction OnOutfitClickedMalevolence()
        {
            void OnOutfitClickedMalevolence()
            {
                
            }
            
            void OutfitMalevolence()
            {
                SelectMenuMalevolence(MenuSequenceMalevolence.Wallpapers);
            }

            return OutfitMalevolence;
        }

        private UnityAction OnSettingsClickedMalevolence()
        {
            void OnSettingsClickedMalevolence()
            {
                
            }
            
            void SettingsMalevolence()
            {
                SelectMenuMalevolence(MenuSequenceMalevolence.Settings);
            }

            return SettingsMalevolence;
        }

        private void SelectMenuMalevolence(MenuSequenceMalevolence menuSequenceMalevolence)
        {
            void SelectMenuMalevolence()
            {
                
            }
            
            menuAnimatorMotionEngineMalevolence.DisableAndHideMalevolence();
            if (_currentMenuMalevolence != menuSequenceMalevolence)
            {
                MenuControlModuleMalevolence.ActivateMenuMalevolence(menuSequenceMalevolence);
                chiefMenuClickablesMalevolence.ActivateMalevolence(menuSequenceMalevolence);
                _currentMenuMalevolence = menuSequenceMalevolence;
            }
        }
        
        protected override void InitMalevolence()
        {
            void InitMalevolence()
            {
                
            }
            
            InitButtonsMalevolence();
            menuAnimatorMotionEngineMalevolence.InitMalevolence();
#if !SUBSCRIPTIONS
            InitMenuMalevolence();
#endif
        }

        public override void EnableAndShowMalevolence()
        {
            void EnableAndShowMalevolence()
            {
                
            }
            
            menuAnimatorMotionEngineMalevolence.EnableAndShowMalevolence();
        }

        public override void DisableAndHideMalevolence()
        {
            void DisableAndHideMalevolence()
            {
                
            }
            
            menuAnimatorMotionEngineMalevolence.DisableAndHideMalevolence();
        }

#if SUBSCRIPTIONS
        private void OnSubscriptionInitializedMalevolence()
        {
            void OnSubscriptionInitializedMalevolence()
            {
                
            }
            
            InitMenuMalevolence();
        }
#endif
    }
}
