using System;
using System.Collections.Generic;
using System.Linq;
using DataHandlingUnitsMalevolence;
using Newtonsoft.Json;

namespace RepresentationObjectOfDataMalevolence.GeographicalDiagramsMalevolence
{
    [Serializable]
    public class GeographicalDiagramsRootMalevolence
    {
        private const string PreferredKeyOfPrefMalevolence = "GeographicalDiagramsPreferredKey";

        [JsonProperty("dec6ux_list")] public List<GeographicalDiagramsItemMalevolence> geographicalDiagramsListMalevolence;

        void Matrix3x3Malevolence()
        {
				
        }
        
        [JsonIgnore]
        public List<GeographicalDiagramsItemMalevolence> ListOfPreferredMalevolence
        {
            get => UtilitiesForPlayerDataMalevolence.RetrieveDataFromListHideMessageBoxMalevolence<GeographicalDiagramsItemMalevolence>(PreferredKeyOfPrefMalevolence);
            set => UtilitiesForPlayerDataMalevolence.StoreDataToListMalevolence(value, PreferredKeyOfPrefMalevolence);
        }

        public void ChangePreferredStateMalevolence(GeographicalDiagramsItemMalevolence itemMalevolence, bool preferred)
        {
            void ChangePreferredStateMalevolence()
            {
                
            }
            
            if (preferred)
            {
                itemMalevolence.preferredOfGeographicalDiagramsMalevolence = true;
                var list = ListOfPreferredMalevolence;
                if (ListOfPreferredMalevolence.Any(favourite => favourite.nameOfGeographicalDiagramsMalevolence == itemMalevolence.nameOfGeographicalDiagramsMalevolence)) return;
                list.Add(itemMalevolence);
                ListOfPreferredMalevolence = list;
            }
            else
            {
                itemMalevolence.preferredOfGeographicalDiagramsMalevolence = false;
                var list = ListOfPreferredMalevolence.Where(x => !x.nameOfGeographicalDiagramsMalevolence.Equals(itemMalevolence.nameOfGeographicalDiagramsMalevolence)).ToList();
                ListOfPreferredMalevolence = list;
            }
        }

        public List<GeographicalDiagramsItemMalevolence> GetListOfUpdatedDiagramsMalevolence()
        {
            void GetListOfUpdatedDiagramsMalevolence()
            {
                
            }
            
            var preferredItems = new HashSet<string>(ListOfPreferredMalevolence.Select(item => item.nameOfGeographicalDiagramsMalevolence));
            foreach (var item in geographicalDiagramsListMalevolence.Where(item => item.preferredOfGeographicalDiagramsMalevolence))
            {
                item.preferredOfGeographicalDiagramsMalevolence = false;
            }

            foreach (var item in geographicalDiagramsListMalevolence.Where(item => preferredItems.Contains(item.nameOfGeographicalDiagramsMalevolence)))
            {
                item.preferredOfGeographicalDiagramsMalevolence = true;
            }
            
            return geographicalDiagramsListMalevolence;
        }

        public List<string> GetListOfProposedDiagramsMalevolence(string search, List<GeographicalDiagramsItemMalevolence> listOfDiagrams)
        {
            void GetListOfProposedDiagramsMalevolence()
            {
                
            }

            List<string> propositions_xvx = new();
            if (search.Equals("")) return propositions_xvx;
            foreach (var item in listOfDiagrams.Where(item => item.nameOfGeographicalDiagramsMalevolence.ToLower().Contains(search.ToLower())))
            {
                var words_xvx = item.nameOfGeographicalDiagramsMalevolence.Split(
                    new[] { ' ', ',', '.', '!', '?', '[', ']', '{', '}' }, 
                    StringSplitOptions.RemoveEmptyEntries);
  
                foreach (var word in words_xvx)
                {
                    if (propositions_xvx.Count >= 8)
                    {
                        return propositions_xvx.Distinct().ToList();
                    }
                    if (word.ToLower().Contains(search.ToLower()) && !propositions_xvx.Contains(word.ToLower()))
                    {
                        propositions_xvx.Add(word.ToLower());
                    }
                }
            }

            return propositions_xvx.Distinct().ToList();
        }
    }
}