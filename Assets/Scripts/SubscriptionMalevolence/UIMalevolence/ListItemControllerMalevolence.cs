using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace SubscriptionMalevolence.UIMalevolence
{
    public class ListItemControllerMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("Audacious_starGameObjectToSwap")] [SerializeField] private GameObject _starGameObjectToSwapMalevolence;

        private List<Transform> _childrenOfItemMalevolence = new();

        public void InitializeMalevolence()
        {
            void InitializeMalevolence()
            {
                
            }
            
            foreach (Transform child in transform)
            {
                _childrenOfItemMalevolence.Add(child);
            }
        
            transform.DetachChildren();

            int indexOfChildToMove_xvx = _childrenOfItemMalevolence.IndexOf(_starGameObjectToSwapMalevolence.transform);

            if (indexOfChildToMove_xvx >= 0)
            {
                _childrenOfItemMalevolence.RemoveAt(indexOfChildToMove_xvx);

                int newIndex_xvx = 2;
                _childrenOfItemMalevolence.Insert(newIndex_xvx, _starGameObjectToSwapMalevolence.transform);

                foreach (Transform child in _childrenOfItemMalevolence)
                {
                    child.SetParent(transform);
                }
            }
        }
    }
}
