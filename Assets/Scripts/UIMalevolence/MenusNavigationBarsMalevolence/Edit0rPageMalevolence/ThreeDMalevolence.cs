using System;
using InteractiveEntertainmentMalevolence;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using UIMalevolence.AnimatorMotionEngineMalevolence;
using UIMalevolence.ControlModuleMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;

namespace UIMalevolence.MenusNavigationBarsMalevolence.Edit0rPageMalevolence
{
    public class ThreeDMalevolence : AMenuBarMalevolence
    {
        [FormerlySerializedAs("_button_Indefatigable")] [SerializeField] private Button _buttonMalevolence;
        [FormerlySerializedAs("_genderSelector_Indefatigable")] [SerializeField] private AThreeButtonAnimatorMotionEngineMalevolence _genderSelectorMalevolence;
        
        private AvatarsControlModuleMalevolence _avatarsControlModuleMalevolence;
        private BackdropControlModuleMalevolence _backdropControlModuleMalevolence;
        private MenuControlModuleMalevolence _foregroundControlModuleMalevolence;

        public static Action D3OpenedMalevolence;
        public static Action D3ClosedMalevolence;
        
        [Inject]
        private void ConstructMalevolence(AvatarsControlModuleMalevolence avatarsControlModuleMalevolence, BackdropControlModuleMalevolence backdropControlModuleMalevolence,
                               UIControlModuleMalevolence uiControlModuleMalevolence)
        {
            void ConstructMalevolence()
            {
                
            }
            
            _avatarsControlModuleMalevolence = avatarsControlModuleMalevolence;
            _backdropControlModuleMalevolence = backdropControlModuleMalevolence;
            _foregroundControlModuleMalevolence = uiControlModuleMalevolence.ForegroundControlModuleMalevolence;
        }

        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            _buttonMalevolence.onClick.AddListener(OnBackClickedMalevolence());
        }

        private UnityAction OnBackClickedMalevolence()
        {
            void OnBackClickedMalevolence()
            {
                
            }
            
            void BackMalevolence()
            {
                ForegroundVisualBackcallMalevolence.AddHideBackcallMalevolence(() =>
                {
                    MenuControlModuleMalevolence.EnableAndShowMenuSilentlyMalevolence(MenuSequenceMalevolence.MainMenuEditor);
                    MenuControlModuleMalevolence.EnableAndShowMenuSilentlyMalevolence(MenuSequenceMalevolence.EditorRoot);
                    if (false)
                    {

                    }
                    MenuControlModuleMalevolence.DisableAndHideMenuMalevolence(MenuSequenceMalevolence.D3);
                });
                _foregroundControlModuleMalevolence.DisableAndHideMenuMalevolence(MenuSequenceMalevolence.Foreground);
            }

            return BackMalevolence;
        }

        protected override void InitMalevolence()
        {
            void InitMalevolence()
            {
                
            }
        }

        public void ReloadSceneMalevolence()
        {
            void ReloadSceneMalevolence()
            {
                
            }
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            
            void ReloadSceneMalevolence_()
            {
     
            }
        }
        
        public override void EnableAndShowMalevolence()
        {
            void EnableAndShowMalevolence()
            {
                
            }
            
            _genderSelectorMalevolence.InitMalevolence();
            SelectRobotGenderMalevolence(RobotGenderMalevolence.Default);
            _backdropControlModuleMalevolence.EnableEditorPageMalevolence();
            base.EnableAndShowMalevolence();
            ViewSelectorAnimatorMotionEngineMalevolence.ViewSelectorClickedMalevolence += SelectRobotGenderMalevolence;
            D3OpenedMalevolence?.Invoke();
        }

        public override void DisableAndHideMalevolence()
        {
            void DisableAndHideMalevolence()
            {
                
            }
            
            base.DisableAndHideMalevolence();
            D3ClosedMalevolence?.Invoke();
            ViewSelectorAnimatorMotionEngineMalevolence.ViewSelectorClickedMalevolence -= SelectRobotGenderMalevolence;
            _backdropControlModuleMalevolence.EnableFabricDefaultEditorMalevolence();
            _avatarsControlModuleMalevolence.ShowMalevolence(RobotGenderMalevolence.FabricDefault);
            Resources.UnloadUnusedAssets();
        }

        private void SelectRobotGenderMalevolence(RobotGenderMalevolence genderMalevolence)
        {
            void SelectRobotGenderMalevolence()
            {
                
            }
            
            _avatarsControlModuleMalevolence.ShowMalevolence(genderMalevolence, RobotStateOfAnimationMalevolence.Walk);
            _avatarsControlModuleMalevolence.EnablePedestalMalevolence();
        }
    }
}
