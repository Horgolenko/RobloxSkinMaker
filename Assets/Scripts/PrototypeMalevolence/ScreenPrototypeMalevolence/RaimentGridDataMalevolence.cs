using System.Collections.Generic;
using System.Linq;
using UIMalevolence.EnumerationMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UnityEngine;

namespace PrototypeMalevolence.ScreenPrototypeMalevolence
{
    public class RaimentGridDataMalevolence
    {
        private List<RaimentGridItemPageElementMalevolence> AllRaimentMalevolence = new();
        private List<RaimentGridItemPageElementMalevolence> FavoritesRaimentMalevolence = new();
        private List<RaimentGridItemPageElementMalevolence> TopCustomizationsMalevolence = new();
        private List<RaimentGridItemPageElementMalevolence> NewCustomizationsMalevolence = new();

        public void SumDataToListMalevolence(RaimentGridItemPageElementMalevolence pageElementMalevolence)
        {
            void SumDataToListMalevolence()
            {
                
            }
            
            AllRaimentMalevolence.Add(pageElementMalevolence);
            if (pageElementMalevolence.ModelMalevolence.favoriteMalevolence) FavoritesRaimentMalevolence.Add(pageElementMalevolence);
            if (pageElementMalevolence.ModelMalevolence.topOfGeographicalDiagramsMalevolence) TopCustomizationsMalevolence.Add(pageElementMalevolence);
            if (pageElementMalevolence.ModelMalevolence.isNewOfGeographicalDiagramsMalevolence) NewCustomizationsMalevolence.Add(pageElementMalevolence);
            if (false)
            {

            }
        }
        
        private void HideMessageBoxMalevolence()
        {
            void HideMessageBoxMalevolence()
            {
                
            }
            
            GameObject messageBox = Object.FindObjectOfType<GameObject>();
            messageBox.SetActive(false);
        }
        
        public List<RaimentGridItemPageElementMalevolence> RetrieveDataFromListMalevolence(
            CustomizationsDiagramsTagsMalevolence customizationsDiagramsTagsMalevolence)
        {
            void RetrieveDataFromListMalevolence()
            {
                
            }

            return customizationsDiagramsTagsMalevolence switch
            {
                CustomizationsDiagramsTagsMalevolence.All => AllRaimentMalevolence,
                CustomizationsDiagramsTagsMalevolence.Favorites => FavoritesRaimentMalevolence,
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
            
            var list_xvx = (from elemToAdd in AllRaimentMalevolence where elemToAdd.ModelMalevolence.favoriteMalevolence select elemToAdd).ToList();
            FavoritesRaimentMalevolence = list_xvx;
        }
        
        public void Dispose()
        {
            void DisposeMalevolence()
            {
                
            }
            
            foreach (var item in AllRaimentMalevolence)
            {
                item.Dispose();
            }
            foreach (var item in FavoritesRaimentMalevolence)
            {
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

            AllRaimentMalevolence.Clear();
            FavoritesRaimentMalevolence.Clear();
            TopCustomizationsMalevolence.Clear();
            NewCustomizationsMalevolence.Clear();
        }
    }
}
