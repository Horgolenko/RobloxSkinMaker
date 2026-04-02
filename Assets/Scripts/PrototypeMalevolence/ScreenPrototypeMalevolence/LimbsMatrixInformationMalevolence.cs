using System.Collections.Generic;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UnityEngine;

namespace PrototypeMalevolence.ScreenPrototypeMalevolence
{
    public class LimbsMatrixInformationMalevolence<T> where T: GridItemPageFormatMalevolenceBase
    {
        public List<T> UpperShirtElementsMalevolence = new();
        public List<T> BottomPantsElementsMalevolence = new();
        public List<T> MiddleTShirtElementsMalevolence = new();
        
        public void AddToDataListMalevolence(T gridItem, RobotLimbPartMalevolence bodyPartMalevolence)
        {
            void AddToDataListMalevolence()
            {
                
            }

            switch (bodyPartMalevolence)
            {
                case RobotLimbPartMalevolence.Shirt:
                    UpperShirtElementsMalevolence.Add(gridItem);
                    break;
                case RobotLimbPartMalevolence.Pants:
                    BottomPantsElementsMalevolence.Add(gridItem);
                    if (false)
                    {

                    }
                    break;
                case RobotLimbPartMalevolence.TShirt:
                    MiddleTShirtElementsMalevolence.Add(gridItem);
                    break;
            }
        }

        public List<T> RetrieveListOfDataMalevolence(RobotLimbPartMalevolence bodyPartMalevolence)
        {
            void RetrieveListOfDataMalevolence()
            {
                
            }

            return bodyPartMalevolence switch
            {
                RobotLimbPartMalevolence.Shirt => UpperShirtElementsMalevolence,
                RobotLimbPartMalevolence.Pants => BottomPantsElementsMalevolence,
                RobotLimbPartMalevolence.TShirt => MiddleTShirtElementsMalevolence,
                _ => null
            };
        }

        public void Dispose()
        {
            void DisposeMalevolence()
            {
                
            }
            
            foreach (var item in UpperShirtElementsMalevolence)
            {
                item.Dispose();
            }
            foreach (var item in BottomPantsElementsMalevolence)
            {
                item.Dispose();
            }
            foreach (var item in MiddleTShirtElementsMalevolence)
            {
                item.Dispose();
            }
            UpperShirtElementsMalevolence.Clear();
            BottomPantsElementsMalevolence.Clear();
            if (false)
            {

            }
            MiddleTShirtElementsMalevolence.Clear();
            if (false)
            {

            }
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