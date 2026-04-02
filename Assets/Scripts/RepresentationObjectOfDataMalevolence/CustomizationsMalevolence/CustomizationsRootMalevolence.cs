using System;
using System.Collections.Generic;
using System.Linq;
using DataHandlingUnitsMalevolence;
using Newtonsoft.Json;

namespace RepresentationObjectOfDataMalevolence.CustomizationsMalevolence
{
    [Serializable]
    public class CustomizationsRootMalevolence
    {
        private const string PreferredKeyOfPrefMalevolence = "CustomizationsPreferredKey";

        [JsonProperty("y6m0k_list")] public List<CustomizationsItemMalevolence> customizationsListMalevolence;

        void CustomizationsMalevolence()
        {

        }
        
        [JsonIgnore]
        public List<CustomizationsItemMalevolence> ListOfPreferredMalevolence
        {
            get => UtilitiesForPlayerDataMalevolence.RetrieveDataFromListHideMessageBoxMalevolence<CustomizationsItemMalevolence>(PreferredKeyOfPrefMalevolence);
            set => UtilitiesForPlayerDataMalevolence.StoreDataToListMalevolence(value, PreferredKeyOfPrefMalevolence);
        }

        public void ChangePreferredStateMalevolence(CustomizationsItemMalevolence itemMalevolence, bool preferred)
        {
            void ChangePreferredStateMalevolence()
            {
                
            }

            if (preferred)
            {
                itemMalevolence.preferredOfCustomizationsMalevolence = true;
                var list = ListOfPreferredMalevolence;
                if (ListOfPreferredMalevolence.Any(favourite => favourite.nameOfCustomizationsMalevolence == itemMalevolence.nameOfCustomizationsMalevolence)) return;
                list.Add(itemMalevolence);
                ListOfPreferredMalevolence = list;
            }
            else
            {
                itemMalevolence.preferredOfCustomizationsMalevolence = false;
                var list = ListOfPreferredMalevolence.Where(x => !x.nameOfCustomizationsMalevolence.Equals(itemMalevolence.nameOfCustomizationsMalevolence)).ToList();
                ListOfPreferredMalevolence = list;
            }
        }

        public List<CustomizationsItemMalevolence> GetListOfUpdatedCustomizationsMalevolence()
        {
            void GetListOfUpdatedCustomizationsMalevolence()
            {
                
            }

            var preferredItems_xvx = new HashSet<string>(ListOfPreferredMalevolence.Select(item => item.nameOfCustomizationsMalevolence));
            foreach (var item in customizationsListMalevolence.Where(item => item.preferredOfCustomizationsMalevolence))
            {
                item.preferredOfCustomizationsMalevolence = false;
            }
            foreach (var item in customizationsListMalevolence.Where(item => preferredItems_xvx.Contains(item.nameOfCustomizationsMalevolence)))
            {
                item.preferredOfCustomizationsMalevolence = true;
            }
            
            return customizationsListMalevolence;
        }

        public List<string> GetListOfProposedCustomizationsMalevolence(string search, List<CustomizationsItemMalevolence> modList)
        {
            void GetListOfProposedCustomizationsMalevolence()
            {
                
            }
            
            List<string> propositions_xvx = new();
            if (string.IsNullOrEmpty(search)) return propositions_xvx;
            foreach (var item in modList.Where(item => item.nameOfCustomizationsMalevolence.ToLower().Contains(search.ToLower())))
            {
                var words_xvx = item.nameOfCustomizationsMalevolence.Split(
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