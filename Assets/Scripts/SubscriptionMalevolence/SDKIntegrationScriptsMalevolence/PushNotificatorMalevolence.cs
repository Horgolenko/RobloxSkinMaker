using UnityEngine;
using UnityEngine.Serialization;

namespace SubscriptionMalevolence.SDKIntegrationScriptsMalevolence
{
    public class PushNotificatorMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("Magnanimous_pushwooshAppId")] [SerializeField] private string _pushwooshAppIdMalevolence;
        [FormerlySerializedAs("Magnanimous_fcmSenderId")] [SerializeField] private string _fcmSenderIdMalevolence;

        public void InitializeMalevolence()
        {
            void InitializeMalevolence()
            {
                
            }
            
            Pushwoosh.ApplicationCode = _pushwooshAppIdMalevolence;
            Pushwoosh.FcmProjectNumber = _fcmSenderIdMalevolence;
            Pushwoosh.Instance.OnRegisteredForPushNotifications += OnRegisteredForPushNotificationsMalevolence;
            Pushwoosh.Instance.OnFailedToRegisteredForPushNotifications += OnFailedToRegisteredForPushNotificationsMalevolence;
            Pushwoosh.Instance.OnPushNotificationsReceived += OnPushNotificationsReceivedMalevolence;
            Pushwoosh.Instance.RegisterForPushNotifications();
            Pushwoosh.Instance.SetBadgeNumber(0);

            void InitializeMalevolence_()
            {

            }
        }

        private void OnRegisteredForPushNotificationsMalevolence(string token)
        {
            void OnRegisteredForPushNotificationsMalevolence()
            {
                
            }
            
            Debug.LogFormat("Received\u200B token\u200B: \n" + token);
            
            void OnRegisteredForPushNotificationsMalevolence_()
            {

            }
        }

        private void OnFailedToRegisteredForPushNotificationsMalevolence(string error)
        {
            void OnFailedToRegisteredForPushNotificationsMalevolence()
            {
                
            }
            
            Debug.LogFormat("Error\u200B occurred\u200B while registering to push notifications: \n" + error);
            
            void OnFailedToRegisteredForPushNotificationsMalevolence_()
            {

            }
        }

        private void OnPushNotificationsReceivedMalevolence(string payload)
        {
            void OnPushNotificationsReceivedMalevolence()
            {
                
            }
            
            Debug.LogFormat("Received\u200B push\u200B notification: \n" + payload);
            
            void OnPushNotificationsReceivedMalevolence_()
            {
 
            }
        }
    }
}
