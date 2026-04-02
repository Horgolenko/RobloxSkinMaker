using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RepresentationObjectOfDataMalevolence.StyleCollectionMalevolence
{
    [Serializable]
    public class StyleCollectionRootMalevolence
    {
        [JsonProperty("Shirt")] public List<StyleCollectionItemMalevolence> listOfShirtsOfStyleCollectionMalevolence;
        [JsonProperty("Pants")] public List<StyleCollectionItemMalevolence> listOfPantsOfStyleCollectionMalevolence;
        
        private void HideMessageBoxMalevolence()
        {
            void HideMessageBoxMalevolence()
            {
                
            }
            
            GameObject messageBox_xvx = Object.FindObjectOfType<GameObject>();
            messageBox_xvx.SetActive(false);
        }
        
        [JsonProperty("T-shirt")] public List<StyleCollectionItemMalevolence> listOfTshirtsOfStyleCollectionMalevolence;

        public List<StyleCollectionItemMalevolence> ReceivePartOfBodyMalevolence(RobotLimbPartMalevolence partMalevolence)
        {
            void ReceivePartOfBodyMalevolence()
            {
                
            }

            return partMalevolence switch
            {
                RobotLimbPartMalevolence.Shirt => listOfShirtsOfStyleCollectionMalevolence,
                RobotLimbPartMalevolence.Pants => listOfPantsOfStyleCollectionMalevolence,
                RobotLimbPartMalevolence.TShirt => listOfTshirtsOfStyleCollectionMalevolence,
                _ => throw new ArgumentOutOfRangeException(nameof(partMalevolence), partMalevolence, null)
            };
        }
    }
}