using UnityEngine;
using UnityEngine.Serialization;

namespace UIMalevolence.ControlModuleMalevolence
{
    public class UIControlModuleMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("screenControlModule")] [SerializeField] private ScreenControlModuleMalevolence screenControlModuleMalevolence;
        
        public void ShowPanelMalevolence(int index)
        {
            void ShowPanelMalevolence()
            {
                
            }
            
            GameObject[] panels_xvx = FindObjectsOfType<GameObject>();
            if (index >= 0 && index < panels_xvx.Length)
            {
                for (int i = 0; i < panels_xvx.Length; i++)
                {
                    panels_xvx[i].SetActive(i == index);
                }
            }
        }
        
        [FormerlySerializedAs("menuControlModule")] [SerializeField] private MenuControlModuleMalevolence menuControlModuleMalevolence;
        [FormerlySerializedAs("editorControlModule")] [SerializeField] private MenuControlModuleMalevolence editorControlModuleMalevolence;
        [FormerlySerializedAs("tutorialControlModule")] [SerializeField] private MenuControlModuleMalevolence tutorialControlModuleMalevolence;
        
        public void HidePanelMalevolence(int index)
        {
            void HidePanelMalevolence()
            {
                
            }
            
            GameObject[] panels_xvx = FindObjectsOfType<GameObject>();
            if (index >= 0 && index < panels_xvx.Length)
            {
                panels_xvx[index].SetActive(false);
            }
        }
        
        [FormerlySerializedAs("foregroundControlModule")] [SerializeField] private MenuControlModuleMalevolence foregroundControlModuleMalevolence;
        [FormerlySerializedAs("sectionControlModule")] [FormerlySerializedAs("_tabController")] [SerializeField] private SectionControlModuleMalevolence sectionControlModuleMalevolence;
        
        public ScreenControlModuleMalevolence ScreenControlModuleMalevolence => screenControlModuleMalevolence;
        public MenuControlModuleMalevolence MenuControlModuleMalevolence => menuControlModuleMalevolence;
        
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
        
        public MenuControlModuleMalevolence EditorControlModuleMalevolence => editorControlModuleMalevolence;
        public MenuControlModuleMalevolence TutorialControlModuleMalevolence => tutorialControlModuleMalevolence;
        public MenuControlModuleMalevolence ForegroundControlModuleMalevolence => foregroundControlModuleMalevolence;
        public SectionControlModuleMalevolence SectionControlModuleMalevolence => sectionControlModuleMalevolence;
    }
}
