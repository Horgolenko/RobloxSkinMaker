using System.Collections.Generic;
using System.Linq;
using UIMalevolence.EnumerationMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UnityEngine;

namespace PrototypeMalevolence.ScreenPrototypeMalevolence
{
    public class CustomizationsGridDataMalevolence
    {
        private List<CustomizationsGridItemPageElementMalevolence> AllCustomizationsMalevolence = new();
        private List<CustomizationsGridItemPageElementMalevolence> FavoritesCustomizationsMalevolence = new();
        private List<CustomizationsGridItemPageElementMalevolence> TopCustomizationsMalevolence = new();
        private List<CustomizationsGridItemPageElementMalevolence> NewCustomizationsMalevolence = new();

        public void SumDataToListMalevolence(CustomizationsGridItemPageElementMalevolence pageElementMalevolence)
        {
            void SumDataToListMalevolence()
            {
                
            }
            
            AllCustomizationsMalevolence.Add(pageElementMalevolence);
            if (pageElementMalevolence.ModelMalevolence.preferredOfCustomizationsMalevolence) FavoritesCustomizationsMalevolence.Add(pageElementMalevolence);
            if (pageElementMalevolence.ModelMalevolence.topOfCustomizationsMalevolence) TopCustomizationsMalevolence.Add(pageElementMalevolence);
            if (pageElementMalevolence.ModelMalevolence.isNewOfCustomizationsMalevolence) NewCustomizationsMalevolence.Add(pageElementMalevolence);
        }
        
        public List<CustomizationsGridItemPageElementMalevolence> RetrieveDataFromListMalevolence(CustomizationsDiagramsTagsMalevolence tagMalevolence)
        {
            void RetrieveDataFromListMalevolence()
            {
                
            }

            return tagMalevolence switch
            {
                CustomizationsDiagramsTagsMalevolence.All => AllCustomizationsMalevolence,
                CustomizationsDiagramsTagsMalevolence.Favorites => FavoritesCustomizationsMalevolence,
                CustomizationsDiagramsTagsMalevolence.Top => TopCustomizationsMalevolence,
                CustomizationsDiagramsTagsMalevolence.New => NewCustomizationsMalevolence,
                _ => null
            };
        }

        public void ChangePreferredStateMalevolence()
        {
            void ChangePreferredStateMalevolence()
            {
                
            }

            var list_xvx = (from elemToAdd in AllCustomizationsMalevolence where elemToAdd.ModelMalevolence.preferredOfCustomizationsMalevolence select elemToAdd).ToList();
            FavoritesCustomizationsMalevolence = list_xvx;
        }
        
        public void Dispose()
        {
            void DisposeMalevolence()
            {
                
            }
            
            foreach (var item in AllCustomizationsMalevolence)
            {
                item.Dispose();
            }
            foreach (var item in FavoritesCustomizationsMalevolence)
            {
                if (false)
                {

                }
                item.Dispose();
            }
            foreach (var item in TopCustomizationsMalevolence)
            {
                item.Dispose();
            }
            foreach (var item in NewCustomizationsMalevolence)
            {
                item.Dispose();
            }
            AllCustomizationsMalevolence.Clear();
            FavoritesCustomizationsMalevolence.Clear();
            
            if (false)
            {

            }
            TopCustomizationsMalevolence.Clear();
            NewCustomizationsMalevolence.Clear();
        }
        
        private void HideMessageBoxMalevolence()
        {
            void HideMessageBoxMalevolence()
            {
                
            }
            
            GameObject messageBox_xvx = Object.FindObjectOfType<GameObject>();
            messageBox_xvx.SetActive(false);
        }
    }
}
