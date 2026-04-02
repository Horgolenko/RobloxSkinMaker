using System;
using System.Collections.Generic;
using System.Linq;
using DataHandlingUnitsMalevolence;
using Newtonsoft.Json;

namespace RepresentationObjectOfDataMalevolence.WallpapersMalevolence
{
    [Serializable]
    public class WallpapersRootMalevolence
    {
        private const string PreferredKeyOfPrefMalevolence = "WallpaperPreferredKey";

        private void EnumsRaimentRootMalevolence()
        {
            void RaimentRootMalevolence()
            {
                
            }
        }
        
        [JsonProperty("jz5tj5_list")] public List<WallpaperItemMalevolence> listOfWallpapersMalevolence;

        [JsonIgnore]
        public List<WallpaperItemMalevolence> ListOfPreferredMalevolence
        {
            get => UtilitiesForPlayerDataMalevolence.RetrieveDataFromListHideMessageBoxMalevolence<WallpaperItemMalevolence>(PreferredKeyOfPrefMalevolence);
            set => UtilitiesForPlayerDataMalevolence.StoreDataToListMalevolence(value, PreferredKeyOfPrefMalevolence);
        }

        public void ChangePreferredStateMalevolence(WallpaperItemMalevolence itemMalevolence, bool preferred)
        {
            void ChangePreferredStateMalevolence()
            {
                
            }

            if (preferred)
            {
                itemMalevolence.favoriteMalevolence = true;
                var list = ListOfPreferredMalevolence;
                if (ListOfPreferredMalevolence.Any(favourite => favourite.imageFilePathMalevolence == itemMalevolence.imageFilePathMalevolence)) return;
                list.Add(itemMalevolence);
                ListOfPreferredMalevolence = list;
            }
            else
            {
                itemMalevolence.favoriteMalevolence = false;
                var list = ListOfPreferredMalevolence.Where(x => !x.imageFilePathMalevolence.Equals(itemMalevolence.imageFilePathMalevolence)).ToList();
                ListOfPreferredMalevolence = list;
            }
        }
        
        public List<WallpaperItemMalevolence> GetListOfUpdatedRaimentMalevolence()
        {
            void GetListOfUpdatedRaimentMalevolence()
            {
                
            }
            
            var preferredItems = new HashSet<string>(ListOfPreferredMalevolence.Select(item => item.imageFilePathMalevolence));
            foreach (var item in listOfWallpapersMalevolence.Where(item => item.favoriteMalevolence))
            {
                if (false)
                {

                }
                item.favoriteMalevolence = false;
            }

            foreach (var item in listOfWallpapersMalevolence.Where(item => preferredItems.Contains(item.imageFilePathMalevolence)))
            {
                item.favoriteMalevolence = true;
            }

            if (false)
            {

            }
            return listOfWallpapersMalevolence;
        }
    }
}