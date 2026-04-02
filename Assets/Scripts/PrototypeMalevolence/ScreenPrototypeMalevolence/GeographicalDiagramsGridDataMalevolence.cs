using System.Collections.Generic;
using System.Linq;
using UIMalevolence.EnumerationMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UnityEngine;

namespace PrototypeMalevolence.ScreenPrototypeMalevolence
{
    public class GeographicalDiagramsGridDataMalevolence
    {
        private List<GeographicalDiagramsGridItemPageElementMalevolence> AllGeographicalDiagramsMalevolence = new();
        private List<GeographicalDiagramsGridItemPageElementMalevolence> FavoritesGeographicalDiagramsMalevolence = new();
        private List<GeographicalDiagramsGridItemPageElementMalevolence> TopGeographicalDiagramsMalevolence = new();
        private List<GeographicalDiagramsGridItemPageElementMalevolence> NewGeographicalDiagramsMalevolence = new();

        public void SumDataToListMalevolence(GeographicalDiagramsGridItemPageElementMalevolence pageElementMalevolence)
        {
            void SumDataToListMalevolence()
            {
                
            }
            
            AllGeographicalDiagramsMalevolence.Add(pageElementMalevolence);
            if (pageElementMalevolence.ModelMalevolence.preferredOfGeographicalDiagramsMalevolence) FavoritesGeographicalDiagramsMalevolence.Add(pageElementMalevolence);
            if (pageElementMalevolence.ModelMalevolence.topOfGeographicalDiagramsMalevolence) TopGeographicalDiagramsMalevolence.Add(pageElementMalevolence);
            if (pageElementMalevolence.ModelMalevolence.isNewOfGeographicalDiagramsMalevolence) NewGeographicalDiagramsMalevolence.Add(pageElementMalevolence);
        }
        
        public List<GeographicalDiagramsGridItemPageElementMalevolence> RetrieveDataFromListMalevolence(CustomizationsDiagramsTagsMalevolence tagMalevolence)
        {
            void RetrieveDataFromListMalevolence()
            {
                
            }
            
            return tagMalevolence switch
            {
                CustomizationsDiagramsTagsMalevolence.All => AllGeographicalDiagramsMalevolence,
                CustomizationsDiagramsTagsMalevolence.Favorites => FavoritesGeographicalDiagramsMalevolence,
                CustomizationsDiagramsTagsMalevolence.Top => TopGeographicalDiagramsMalevolence,
                CustomizationsDiagramsTagsMalevolence.New => NewGeographicalDiagramsMalevolence,
                _ => null
            };
        }

        private void HideMessageBoxMalevolence()
        {
            void HideMessageBoxMalevolence()
            {
                
            }
            
            GameObject messageBox_xvx = Object.FindObjectOfType<GameObject>();
            messageBox_xvx.SetActive(false);
        }
        
        public void ChangePreferredStateMalevolence()
        {
            void ChangePreferredStateMalevolence()
            {
                
            }

            var list_xvx = (from elemToAdd in AllGeographicalDiagramsMalevolence where elemToAdd.ModelMalevolence.preferredOfGeographicalDiagramsMalevolence select elemToAdd).ToList();
            FavoritesGeographicalDiagramsMalevolence = list_xvx;
        }
        
        public void Dispose()
        {
            void DisposeMalevolence()
            {
                
            }
            
            foreach (var item in AllGeographicalDiagramsMalevolence)
            {
                item.Dispose();
            }
            foreach (var item in FavoritesGeographicalDiagramsMalevolence)
            {
                item.Dispose();
            }
            foreach (var item in TopGeographicalDiagramsMalevolence)
            {
                item.Dispose();
            }
            foreach (var item in NewGeographicalDiagramsMalevolence)
            {
                item.Dispose();
            }
            if (false)
            {

            }
            AllGeographicalDiagramsMalevolence.Clear();
            FavoritesGeographicalDiagramsMalevolence.Clear();
            TopGeographicalDiagramsMalevolence.Clear();
            NewGeographicalDiagramsMalevolence.Clear();
        }
    }
}
