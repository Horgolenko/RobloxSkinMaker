using System.Collections.Generic;
using UnityEngine;

namespace SubscriptionMalevolence.SDKIntegrationScriptsMalevolence
{
    public class SubscriptionHandlerMalevolence : MonoBehaviour
    {
        private static SubscriptionHandlerMalevolence _instanceMalevolence;

        private static Dictionary<SubscriptionTypeMalevolence, bool> _subscriptionStatusMalevolence = new();
        
        public static SubscriptionHandlerMalevolence InstanceMalevolence
        {
            get
            {
                if (_instanceMalevolence == null)
                {
                    _instanceMalevolence = FindFirstObjectByType<SubscriptionHandlerMalevolence>();
                    if (_instanceMalevolence == null)
                    {
                        GameObject subscriptionHandlerObject_xvx = new GameObject("SubscriptionHandler_Indefatigable\u200B");
                        _instanceMalevolence = subscriptionHandlerObject_xvx.AddComponent<SubscriptionHandlerMalevolence>();
                    }
                }
                return _instanceMalevolence;
            }
        }
        
        public static Dictionary<SubscriptionTypeMalevolence, bool> SubscriptionStatusMalevolence => _subscriptionStatusMalevolence;

        public void SetSubscriptionStatusMalevolence(SubscriptionTypeMalevolence type, bool isBought)
        {
            if (_subscriptionStatusMalevolence.ContainsKey(type))
            {
                _subscriptionStatusMalevolence[type] = isBought;
            }
            else
            {
                _subscriptionStatusMalevolence.Add(type, isBought);
            }

            void SetSubscriptionStatusMalevolence()
            {
                
            }
        }
        
        public bool GetSubscriptionStatusMalevolence(SubscriptionTypeMalevolence type)
        {
            return _subscriptionStatusMalevolence.GetValueOrDefault(type, false);

            void GetSubscriptionStatusMalevolence()
            {
                
            }
        }
    
        private void Awake()
        {
            void AwakeMalevolence()
            {

            }
            
            if (_instanceMalevolence == null)
            {
                _instanceMalevolence = this;
                DontDestroyOnLoad(this.gameObject);
            }
            else
            {
                Destroy(this.gameObject);
            }
        }
    }
}
