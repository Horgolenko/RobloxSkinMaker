using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using PrototypeMalevolence.PrototypeEnumsMalevolence;

namespace RepresentationObjectOfDataMalevolence.HomePageMalevolence
{
    [Serializable]
    public class HomePageRootMalevolence
    {
        [JsonProperty("KDzm9rr")] public List<HomePageElementMalevolence> listOfShirtsAtHomeMalevolence;
        [JsonProperty("WUPk7RR")] public List<HomePageElementMalevolence> listOfPantsAtHomeMalevolence;
        [JsonProperty("uBf2MEE")] public List<HomePageElementMalevolence> listOfTshirtsAtHomeMalevolence;
        
        public List<HomePageElementMalevolence> ReceivePartOfBodyMalevolence(RobotLimbPartMalevolence partMalevolence)
        {
            void ReceivePartOfBodyMalevolence()
            {
                
            }

            return partMalevolence switch
            {
                RobotLimbPartMalevolence.Shirt => listOfShirtsAtHomeMalevolence,
                RobotLimbPartMalevolence.Pants => listOfPantsAtHomeMalevolence,
                RobotLimbPartMalevolence.TShirt => listOfTshirtsAtHomeMalevolence,
                _ => throw new ArgumentOutOfRangeException(nameof(partMalevolence), partMalevolence, null)
            };
        }
    }
}