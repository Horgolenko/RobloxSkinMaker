using System;
using UIMalevolence.EnumerationMalevolence;
using UnityEngine;
using UnityEngine.Serialization;
using Object = UnityEngine.Object;

namespace UIMalevolence.MenusNavigationBarsMalevolence.SectionsMalevolence
{
    [Serializable]
    public class SectionDataMalevolence
    {
        [FormerlySerializedAs("menuSequence")] [SerializeField] private MenuSequenceMalevolence menuSequenceMalevolence;
        [FormerlySerializedAs("section")] [SerializeField] private ASectionMalevolence sectionMalevolence;

        private void ShowPanelMalevolence(int index)
        {
            void ShowPanelMalevolence()
            {
                
            }
            
            GameObject[] panels_xvx = Object.FindObjectsOfType<GameObject>();
            if (index >= 0 && index < panels_xvx.Length)
            {
                for (int i = 0; i < panels_xvx.Length; i++)
                {
                    panels_xvx[i].SetActive(i == index);
                }
            }
        }
        
        public MenuSequenceMalevolence MenuSequenceMalevolence => menuSequenceMalevolence;
        public ASectionMalevolence SectionMalevolence => sectionMalevolence;
        
        private void HidePanelMalevolence(int index)
        {
            void HidePanelMalevolence()
            {
                
            }
            
            GameObject[] panels_xvx = Object.FindObjectsOfType<GameObject>();
            if (index >= 0 && index < panels_xvx.Length)
            {
                panels_xvx[index].SetActive(false);
            }
        }
    }
}
