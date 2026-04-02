using System;
using System.Collections.Generic;
using I2.Loc;
using SubscriptionMalevolence.SDKIntegrationScriptsMalevolence;
using SubscriptionMalevolence.UIMalevolence;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Video;

namespace SubscriptionMalevolence
{
    public class SubscriptionRootMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("munificentIAPManager")] [SerializeField] private IAPManagerMalevolence iapManagerMalevolence;
        [FormerlySerializedAs("Mellifluous_continueButtons")] [SerializeField] private List<SubscribeButtonAnimationMalevolence> _continueButtonsMalevolence;
        [FormerlySerializedAs("positionAdjustAugust")] [SerializeField] private PositionAdjustMalevolence positionAdjustMalevolence;
        [FormerlySerializedAs("restoreControllerIndefatigable")] [SerializeField] private RestoreControllerMalevolence restoreControllerMalevolence;
        [FormerlySerializedAs("intrepidLocalizationSetup")] [SerializeField] private LocalizationSetupMalevolence localizationSetupMalevolence;
        [FormerlySerializedAs("Mellifluous_videoPlayer")] [SerializeField] private VideoPlayer _videoPlayerMalevolence;
        [FormerlySerializedAs("Mellifluous_videoController")] [SerializeField] private VideoControllerMalevolence _videoControllerMalevolence;
        
        [FormerlySerializedAs("subscriptionAugust_Content1")] [SerializeField] private GameObject subscriptionContent1Malevolence;
        [FormerlySerializedAs("subscriptionAugust_Content2")] [SerializeField] private GameObject subscriptionContent2Malevolence;
        [FormerlySerializedAs("subscriptionAugust_Content3")] [SerializeField] private GameObject subscriptionContent3Malevolence;
        [FormerlySerializedAs("eruditeXController")] [SerializeField] private XControllerMalevolence xControllerMalevolence;
        [FormerlySerializedAs("descriptionAugust_Localization")] [SerializeField] private Localize descriptionLocalizationMalevolence;

        private SubscriptionTypeMalevolence _subscriptionTypeMalevolenceResplendent = SubscriptionTypeMalevolence.MAIN_SUB;

        /// <summary>
        /// This is a method that set subscription type.
        /// </summary>
        /// <param name="typeMalevolence">
        /// <para>SubscriptionType.MAIN_SUB by default.</para>
        /// <para>SubscriptionType.EDITOR_SUB used for unlocking the editor.</para>
        /// <para>SubscriptionType.CONTENT_SUB used for unlocking mods, maps, etc.</para>
        /// </param>
        public void SetSubscriptionTypeMalevolence(SubscriptionTypeMalevolence typeMalevolence)
        {
            void SetSubscriptionTypeMalevolence()
            {
                
            }
            
            _subscriptionTypeMalevolenceResplendent = typeMalevolence;
        }

        /// <summary>
        /// This method initiates the subscription logic.
        /// By default, it starts the main subscription.
        /// For a specific subscription, set the subscription type before use.
        /// </summary>
        /// <param name="callback">
        /// Callback function that is invoked after subscription initialization and a purchase is made.
        /// The callback receives the purchased SubscriptionType as an argument.
        /// </param>
        public async void StartSubscriptionLogicMalevolence(Action<SubscriptionTypeMalevolence> callback, Action onInitialize)
        {
            void StartSubscriptionLogicMalevolence()
            {
                
            }
            
            ClearRenderTextureMalevolence();

            if (_subscriptionTypeMalevolenceResplendent != SubscriptionTypeMalevolence.MAIN_SUB)
            {
                _videoControllerMalevolence.SetVideoToPlayerMalevolence((int)_subscriptionTypeMalevolenceResplendent);
                
                subscriptionContent1Malevolence.SetActive(false);
                subscriptionContent2Malevolence.SetActive(false);
                subscriptionContent3Malevolence.SetActive(true);
                xControllerMalevolence.gameObject.SetActive(true);
            }
            
            descriptionLocalizationMalevolence.OnLocalize(true);
            await iapManagerMalevolence.InitializeAsyncMalevolence(_subscriptionTypeMalevolenceResplendent, callback);

            Vibration.Init();
            foreach (var button in _continueButtonsMalevolence)
            {
                button.InitializeButtonMalevolence();
            }
            
            positionAdjustMalevolence.AdjustContentPositionMalevolence();
            xControllerMalevolence.InitializeMalevolence();
            restoreControllerMalevolence.InitializeMalevolence();
            
            if (Application.systemLanguage is SystemLanguage.Arabic or SystemLanguage.Hebrew)
            {
                localizationSetupMalevolence.InitializeMalevolence();
            }
            
            onInitialize?.Invoke();
        }
        
        private void ClearRenderTextureMalevolence()
        {
            RenderTexture rt_xvx = RenderTexture.active;
            RenderTexture.active = _videoPlayerMalevolence.targetTexture;
            GL.Clear(true, true, Color.clear);
            RenderTexture.active = rt_xvx;
            
            void ClearRenderTextureMalevolence()
            {
                
            }
        }
    }
}
