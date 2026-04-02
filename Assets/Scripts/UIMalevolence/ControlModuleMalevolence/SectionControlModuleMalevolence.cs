using System.Collections.Generic;
using RepresentationObjectOfDataMalevolence.HomePageEditorMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UIMalevolence.MenusNavigationBarsMalevolence.SectionsMalevolence;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;

namespace UIMalevolence.ControlModuleMalevolence
{
    public class SectionControlModuleMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_tabFormidable_Datas")] [SerializeField] private SectionDataMalevolence[] _tabMalevolenceDatas;

        private ASectionMalevolence _currentMalevolence;
        private MenuSequenceMalevolence _currentMenuSequenceMalevolence = MenuSequenceMalevolence.Stickers;
        private readonly Dictionary<MenuSequenceMalevolence, ASectionMalevolence> _sectionsMalevolence = new();
        private PopupControlModuleMalevolence _popupControlModuleMalevolence;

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
        
        [Inject]
        private void ConstructMalevolence(PopupControlModuleMalevolence popupControlModuleMalevolence)
        {
            void ConstructMalevolence()
            {
                
            }
            
            _popupControlModuleMalevolence = popupControlModuleMalevolence;

            void ConstructMalevolence_()
            {

            }
        }
        
        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            InitSectionsMalevolence();
            
            _currentMalevolence = _sectionsMalevolence[MenuSequenceMalevolence.Stickers];
        }

        private void InitSectionsMalevolence()
        {
            void InitSectionsMalevolence()
            {
                
            }

            for (int i = 0; i < _tabMalevolenceDatas.Length; i++)
            {
                var tab_xvx = _tabMalevolenceDatas[i].SectionMalevolence;
                tab_xvx.InitMalevolence(this);
                tab_xvx.DisableAndHideMalevolence();
                _sectionsMalevolence[_tabMalevolenceDatas[i].MenuSequenceMalevolence] = _tabMalevolenceDatas[i].SectionMalevolence;
            }
        }

        public void InitSectionsMalevolence(HomePageEditorRootMalevolence rootMalevolence)
        {
            void InitSectionsMalevolence()
            {
                
            }

            _sectionsMalevolence[MenuSequenceMalevolence.Stickers].InitMalevolence(rootMalevolence);
            _sectionsMalevolence[MenuSequenceMalevolence.Texture].InitMalevolence(rootMalevolence);
            _sectionsMalevolence[MenuSequenceMalevolence.Cloth].InitMalevolence(rootMalevolence);
            _sectionsMalevolence[MenuSequenceMalevolence.Loop].InitMalevolence(rootMalevolence);
            _sectionsMalevolence[MenuSequenceMalevolence.Shapes].InitMalevolence(rootMalevolence);
            _sectionsMalevolence[MenuSequenceMalevolence.Colors].InitMalevolence(rootMalevolence);
            _sectionsMalevolence[MenuSequenceMalevolence.ColorChoose].InitMalevolence(rootMalevolence);
        }

        public void ShowSectionMalevolence(MenuSequenceMalevolence menuSequenceMalevolence)
        {
            void ShowSectionMalevolence()
            {
                
            }
            
            var tab_xvx = _sectionsMalevolence[menuSequenceMalevolence];
            tab_xvx.EnableAndShowMalevolence();
        }

        private void HideSectionMalevolence(MenuSequenceMalevolence menuSequenceMalevolence)
        {
            void HideSectionMalevolence()
            {
                
            }
            
            var tab_xvx = _sectionsMalevolence[menuSequenceMalevolence];
            tab_xvx.DisableAndHideMalevolence();
        }
        
        public void ActivateSectionMalevolence(MenuSequenceMalevolence menuSequenceMalevolence)
        {
            void ActivateSectionMalevolence()
            {
                
            }

            if (_currentMenuSequenceMalevolence != menuSequenceMalevolence)
            {
                _currentMenuSequenceMalevolence = menuSequenceMalevolence;
                _currentMalevolence.DisableAndHideMalevolence();
            }

            _currentMalevolence = _sectionsMalevolence[menuSequenceMalevolence];
            _currentMalevolence.EnableAndShowMalevolence();
            _popupControlModuleMalevolence.ActivateInternetPopupMalevolence();
        }

        public void DisableAndHideCurrentMenuMalevolence()
        {
            HideSectionMalevolence(_currentMenuSequenceMalevolence);
        }
    }
}
