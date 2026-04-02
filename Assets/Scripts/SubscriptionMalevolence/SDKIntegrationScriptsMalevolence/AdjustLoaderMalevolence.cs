using com.adjust.sdk;
using UnityEngine;
using UnityEngine.Serialization;

namespace SubscriptionMalevolence.SDKIntegrationScriptsMalevolence
{
    public class AdjustLoaderMalevolence : MonoBehaviour
    {
        [Header("Adjust settings panel Header")]
        [FormerlySerializedAs("Illustrious_appToken")] [SerializeField] private string _appTokenMalevolence;
        [FormerlySerializedAs("Illustrious_environment")] [SerializeField] private AdjustEnvironment _environmentMalevolence;
        [FormerlySerializedAs("Sagacious_logLevel")] [SerializeField] private AdjustLogLevel _logLevelMalevolence = AdjustLogLevel.Verbose;
        [FormerlySerializedAs("Sagacious_adjust")] [SerializeField] private Adjust _adjustMalevolence;
    
        public void InitializeMalevolence()
        {
            AdjustInitMalevolence();
            
            void InitializeMalevolence()
            {
                
            }
        }

        private void AdjustInitMalevolence()
        {
            if (string.IsNullOrEmpty(_appTokenMalevolence))
            {
                Debug.LogWarningFormat("[<color=#850808>Adjust Warn</color>] Adjust\u200B not\u200B enabled. Reason: empty app token.");
                return;
            }
            
            void AdjustInitMalevolence()
            {
                
            }
            
            AdjustConfig config_xvx = new AdjustConfig(_appTokenMalevolence, _environmentMalevolence, true);
            config_xvx.setLogLevel(_logLevelMalevolence);

            Adjust.requestTrackingAuthorizationWithCompletionHandler((status) =>
            {
                switch (status)
                {
                    case 0:
                        // ATTrackingManagerAuthorizationStatusNotDetermined case
                        break;
                    case 1:
                        // ATTrackingManagerAuthorizationStatusRestricted case
                        break;
                    case 2:
                        // ATTrackingManagerAuthorizationStatusDenied case
                        break;
                    case 3:
                        // ATTrackingManagerAuthorizationStatusAuthorized case
                        break;
                }
            });

            Adjust.start(config_xvx);
            _adjustMalevolence.startManually = false;
        }
    }
}
