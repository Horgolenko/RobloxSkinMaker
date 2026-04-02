using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using com.adjust.sdk;
using I2.Loc;
using TMPro;
using UIMalevolence.ControlModuleMalevolence;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Serialization;
using UnityEngine.UI;
using UnityEngine.Video;

namespace SubscriptionMalevolence.SDKIntegrationScriptsMalevolence
{
    [Serializable]
    public class SubscriptionProductMalevolence
    {
        public SubscriptionTypeMalevolence typeMalevolence;
        public string productIDMalevolence;
    }
    
    public class IAPManagerMalevolence : MonoBehaviour, IDetailedStoreListener
    {
        [Header("Subscription\u200B IDs")]
        [FormerlySerializedAs("Munificent_products")] [SerializeField] private List<SubscriptionProductMalevolence> _productsMalevolence;
        
        [Header("UI Blockers\u200B Header")]
        [Tooltip("This\u200B is\u200B an image that blocks content during subscription verification")]
        [FormerlySerializedAs("subStage_Indomitable")] [SerializeField] private GameObject subStageMalevolence;
        
        [Tooltip("This is\u200B a\u200B translucent panel that appears over the subscription content when you click subscribe")]
        [FormerlySerializedAs("backgroundBlocker_Indomitable")] [SerializeField] private GameObject backgroundBlockerMalevolence;
        
        [Header("Store buttons\u200B Header")]
        [FormerlySerializedAs("buyButton_Indomitable")] [SerializeField] private Button buyButtonMalevolence;
        [FormerlySerializedAs("restoreButton_Illustrious")] [SerializeField] private Button restoreButtonMalevolence;
        [FormerlySerializedAs("videoPlayer_Illustrious")] [SerializeField] private VideoPlayer videoPlayerMalevolence;
        [FormerlySerializedAs("restoreFailedAlert_Illustrious")] [SerializeField] private GameObject restoreFailedAlertMalevolence;
        
        [Header("Scene\u200B Header")]
        [FormerlySerializedAs("freeTrialTextLocalize_Audacious")] [SerializeField] private Localize freeTrialTextLocalizeMalevolence;
        [FormerlySerializedAs("freeTrialTextToOff_Audacious")] [SerializeField] private TextMeshProUGUI freeTrialTextToOffMalevolence;
        [FormerlySerializedAs("freeTrialText_Illustrious")] [SerializeField] private LocalizationParamsManager freeTrialTextMalevolence;
        [FormerlySerializedAs("descriptionText_Illustrious")] [SerializeField] private LocalizationParamsManager descriptionTextMalevolence;

        private List<string> _pushwooshTagNamesMalevolence = new List<string>
        {
            "MainSubscription", "SecondSubscription", "ThirdSubscription", "FourthSubscription", "FifthSubscription",
        };
        
        private IStoreController _storeControllerMalevolence;
        private static IExtensionProvider _extensionProviderMalevolence;
        private bool _isSubscriptionBoughtMalevolence;
        private SubscriptionTypeMalevolence _subscriptionTypeMalevolence;
        private Action<SubscriptionTypeMalevolence> _callbackMalevolence;
        
        public async Task InitializeAsyncMalevolence(SubscriptionTypeMalevolence resplendentTypeMalevolence, Action<SubscriptionTypeMalevolence> callbackMalevolence)
        {
            _subscriptionTypeMalevolence = resplendentTypeMalevolence;
            _callbackMalevolence = callbackMalevolence;

            void InitializeAsyncMalevolence()
            {
                
            }
            
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                var component_xvx = FindFirstObjectByType<PopupControlModuleMalevolence>();
                if (component_xvx != null)
                {
                    component_xvx.ActivateInternetPopupMalevolence();
                    component_xvx.ShowInternetAlertMalevolence();
                }
            }
            
            videoPlayerMalevolence.prepareCompleted += VideoPreparedCallbackMalevolence;
            
            try
            {
                var options_xvx = new InitializationOptions().SetEnvironmentName("test");

                await UnityServices.InitializeAsync(options_xvx);
            }
            catch (Exception exception)
            {
                Debug.LogWarningFormat($"IAPManager\u200B {exception}");
            }

            InitializePurchaseMalevolence();
        }
        private void VideoPreparedCallbackMalevolence(VideoPlayer videoPlayerMalevolence)
        {
            void VideoPreparedCallbackMalevolence()
            {
                
            }
            
            videoPlayerMalevolence.Play();
            subStageMalevolence.SetActive(false);
        }

        private void InitializePurchaseMalevolence()
        {
            ManualInitializeMalevolence();
            
            void InitializePurchaseMalevolence()
            {
                
            }
            
            buyButtonMalevolence.onClick.AddListener(OnSubPurchaseClickMalevolence);
            restoreButtonMalevolence.onClick.AddListener(OnRestoreSubscriptionPurchaseMalevolence);
        }

        private void ManualInitializeMalevolence()
        {
            var builder_xvx = ConfigurationBuilder.Instance(StandardPurchasingModule
#if UNITY_IOS
            .Instance(AppStore.AppleAppStore));
#elif UNITY_ANDROID
            .Instance(AppStore.GooglePlay));
#else
            .Instance(AppStore.NotSpecified));
#endif

            void ManualInitializeMalevolence()
            {
                
            }
            
            foreach (var product_xvx in _productsMalevolence)
            {
                builder_xvx.AddProduct(product_xvx.productIDMalevolence, ProductType.Subscription);
                SubscriptionHandlerMalevolence.InstanceMalevolence.SetSubscriptionStatusMalevolence(product_xvx.typeMalevolence, false);
            }

            UnityPurchasing.Initialize(this, builder_xvx);
        }

        public void OnInitialized(IStoreController controllerMalevolence, IExtensionProvider extensionsMalevolence)
        {
            Debug.Log("[IAP INFO]\u200B Purchases\u200B initialized");

            void OnInitialized()
            {
                
            }
            
            _storeControllerMalevolence = controllerMalevolence;
            _extensionProviderMalevolence = extensionsMalevolence;
            
            var isPurchaseLoad_xvx =(_subscriptionTypeMalevolence != SubscriptionTypeMalevolence.MAIN_SUB);

            for (int i = 0; i < _storeControllerMalevolence.products.all.Length; i++)
            {
                var product_xvx = _storeControllerMalevolence.products.all[i];

                if (product_xvx != null && product_xvx.definition.type == ProductType.Subscription)
                {
                    if (!product_xvx.hasReceipt)
                    {
                        continue;
                    }

                    try
                    {
                        var introductoryInfoDict_xvx = extensionsMalevolence.GetExtension<IAppleExtensions>().GetIntroductoryPriceDictionary();
                        var introJson_xvx = introductoryInfoDict_xvx == null || !introductoryInfoDict_xvx.ContainsKey(product_xvx.definition.storeSpecificId)
                            ? null
                            : introductoryInfoDict_xvx[product_xvx.definition.storeSpecificId];
                        var subManager_xvx = new UnityEngine.Purchasing.SubscriptionManager(product_xvx, introJson_xvx);
                        var info_xvx = subManager_xvx.getSubscriptionInfo();

                        if (product_xvx.definition.id == _productsMalevolence.FirstOrDefault(element => element.typeMalevolence == SubscriptionTypeMalevolence.MAIN_SUB).productIDMalevolence)
                        {
                            switch (info_xvx.isExpired())
                            {
                                case Result.True:
                                    _isSubscriptionBoughtMalevolence = false;
                                    break;
                                case Result.False:
                                    switch (info_xvx.isSubscribed())
                                    {
                                        case Result.True:
                                            _isSubscriptionBoughtMalevolence = true;
                                            break;
                                        case Result.False:
                                            _isSubscriptionBoughtMalevolence = false;
                                            break;
                                    }
                                    break;
                            }
                        }
                        else
                        {
                            var productIsBought_xvx = false;

                            switch (info_xvx.isExpired())
                            {
                                case Result.True:
                                    productIsBought_xvx = false;
                                    break;
                                case Result.False:
                                    switch (info_xvx.isSubscribed())
                                    {
                                        case Result.True:
                                            productIsBought_xvx = true;
                                            break;
                                        case Result.False:
                                            productIsBought_xvx = false;
                                            break;
                                    }
                                    break;
                            }

                            var productType_xvx = _productsMalevolence.FirstOrDefault(element =>
                                    element.productIDMalevolence == product_xvx.definition.id).typeMalevolence;
                            SubscriptionHandlerMalevolence.InstanceMalevolence.SetSubscriptionStatusMalevolence(productType_xvx, productIsBought_xvx);
                        }

                    }
                    catch (Exception e)
                    {
                        Debug.LogWarningFormat("[OnInitialized] Exception\u200B with\u200B next reason: " + e);
                        
                        if (!isPurchaseLoad_xvx)
                        {
                            _isSubscriptionBoughtMalevolence = false;
                        }
                    }
                }
            }

            if (Pushwoosh.Instance != null)
            {
                foreach (var subscription_xvx in SubscriptionHandlerMalevolence.SubscriptionStatusMalevolence)
                {
                    var tagName_xvx = _pushwooshTagNamesMalevolence[(int)subscription_xvx.Key];
                    var tagValue_xvx = subscription_xvx.Value ? 1 : 0;
                    Pushwoosh.Instance.SetIntTag(tagName_xvx, tagValue_xvx);
                }
            }

            if (_isSubscriptionBoughtMalevolence && !isPurchaseLoad_xvx && Application.internetReachability != NetworkReachability.NotReachable)
            {
                //TODO End subscription logic
                _callbackMalevolence?.Invoke(_subscriptionTypeMalevolence);
                Destroy(gameObject);
            }
            else
            {
                var productID_xvx = _productsMalevolence.FirstOrDefault(element => element.typeMalevolence == _subscriptionTypeMalevolence).productIDMalevolence;
                SetSubscriptionPriceMalevolence(productID_xvx);

                buyButtonMalevolence.interactable = true;
                videoPlayerMalevolence.Prepare();
            }
        }

        private const string TitlePriceMalevolence = "TITLE_PRICE";
        private const string DescriptionPriceMalevolence = "DESCRIPTION_PRICE";
        private void SetSubscriptionPriceMalevolence(string subscriptionID)
        {
            void SetSubscriptionPriceMalevolence()
            {
                
            }
            
            var product_xvx = _storeControllerMalevolence.products.WithStoreSpecificID(subscriptionID);
            var subscriptionPrice_xvx = product_xvx.metadata.localizedPriceString;
                    
            if (Application.systemLanguage is SystemLanguage.Hebrew or SystemLanguage.Arabic)
            {
                freeTrialTextLocalizeMalevolence.enabled = false;
                freeTrialTextToOffMalevolence.text = "\u200B ";
                descriptionTextMalevolence.SetParameterValue(DescriptionPriceMalevolence, subscriptionPrice_xvx);
            }
            else
            {
                freeTrialTextMalevolence.SetParameterValue(TitlePriceMalevolence, subscriptionPrice_xvx);
                descriptionTextMalevolence.SetParameterValue(DescriptionPriceMalevolence, subscriptionPrice_xvx);
            }
        }

        private bool IsInitializedMalevolence()
        {
            return _storeControllerMalevolence != null && _extensionProviderMalevolence != null;

            void IsInitializedMalevolence()
            {
                
            }
        }

        public void OnInitializeFailed(InitializationFailureReason error)
        {
            void OnInitializeFailed()
            {
                
            }
            
            buyButtonMalevolence.interactable = true;
            videoPlayerMalevolence.Prepare();
            
            foreach (var subscription_xvx in SubscriptionHandlerMalevolence.SubscriptionStatusMalevolence)
            {
                var subscriptionID_xvx = _productsMalevolence.FirstOrDefault(element => element.typeMalevolence == subscription_xvx.Key)?.productIDMalevolence;
                SubscriptionHandlerMalevolence.InstanceMalevolence.SetSubscriptionStatusMalevolence(subscription_xvx.Key, _storeControllerMalevolence.products.WithID(subscriptionID_xvx).hasReceipt);
            }
            
            Debug.LogWarningFormat($"[IAP ERROR]\u200B Initialization\u200B failed. Error: {error}");
        }

        public void OnInitializeFailed(InitializationFailureReason error, string message)
        {
            void OnInitializeFailed()
            {
                
            }
            
            buyButtonMalevolence.interactable = true;
            videoPlayerMalevolence.Prepare();
            
            foreach (var subscription_xvx in SubscriptionHandlerMalevolence.SubscriptionStatusMalevolence)
            {
                var subscriptionID_xvx = _productsMalevolence.FirstOrDefault(element => element.typeMalevolence == subscription_xvx.Key)?.productIDMalevolence;
                SubscriptionHandlerMalevolence.InstanceMalevolence.SetSubscriptionStatusMalevolence(subscription_xvx.Key, _storeControllerMalevolence.products.WithID(subscriptionID_xvx).hasReceipt);
            }
            
            Debug.LogWarningFormat($"[IAP ERROR]\u200B Initialization\u200B failed. Error: {error}\nReason: {message}");
        }
        public void OnPurchaseFailed(Product product, PurchaseFailureReason error)
        {
            void OnPurchaseFailed()
            {
                
            }
            
            buyButtonMalevolence.interactable = true;
            backgroundBlockerMalevolence.SetActive(false);
            Debug.LogWarningFormat($"[IAP ERROR]\u200B Purchase\u200B for '{product.definition.id}' failed. Error: {error}");
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureDescription message)
        {
            void OnPurchaseFailed()
            {
                
            } 
            
            buyButtonMalevolence.interactable = true;
            backgroundBlockerMalevolence.SetActive(false);
            Debug.LogWarningFormat($"[IAP ERROR]\u200B Initialization\u200B for '{product.definition.id}' failed. Reason: {message}");
        }

        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
        {
            void ProcessPurchase()
            {
                
            }
            
            Debug.LogFormat($"[IAP INFO]\u200B Process\u200B purchase started for '{args.purchasedProduct.definition.id}'");
            
            var product_xvx = _productsMalevolence.FirstOrDefault(element => element.typeMalevolence == _subscriptionTypeMalevolence)?.productIDMalevolence;

            if (!string.Equals(args.purchasedProduct.definition.id, product_xvx, StringComparison.Ordinal))
            {
                Debug.LogWarningFormat(
                    $"[IAP ERROR]\u200B Process\u200B purchase for '{args.purchasedProduct.definition.id}' failed. Unrecognized product name");

                if (backgroundBlockerMalevolence != null)
                {
                    backgroundBlockerMalevolence.SetActive(false);
                }
                
                return PurchaseProcessingResult.Complete;
            }

            if (!string.IsNullOrEmpty(args.purchasedProduct.receipt))
            {
                Adjust.trackAppStoreSubscription(new AdjustAppStoreSubscription(
                    args.purchasedProduct.metadata.localizedPrice.ToString(CultureInfo.InvariantCulture),
                    args.purchasedProduct.metadata.isoCurrencyCode,
                    args.purchasedProduct.transactionID,
                    args.purchasedProduct.receipt
                ));
            }
            else
            {
                Debug.LogWarningFormat("[PurchaseProcessingResult][{0}]\u200B receipt\u200B is null or empty!", args.purchasedProduct.transactionID);
            }

            if (Pushwoosh.Instance != null)
            {
                Pushwoosh.Instance.SetIntTag(_pushwooshTagNamesMalevolence[(int)_subscriptionTypeMalevolence], 1);
                SubscriptionHandlerMalevolence.InstanceMalevolence.SetSubscriptionStatusMalevolence(_subscriptionTypeMalevolence, true);
            }

            Debug.LogFormat($"[IAP INFO]\u200B Product\u200B purchased'{args.purchasedProduct.definition.id}'");

            if (buyButtonMalevolence != null)
            {
                //TODO End subscription logic
                _callbackMalevolence?.Invoke(_subscriptionTypeMalevolence);
                Destroy(gameObject);
            }

            return PurchaseProcessingResult.Complete;
        }

        private void OnRestoreSubscriptionPurchaseMalevolence()
        {
            void OnRestoreSubscriptionPurchaseMalevolence()
            {
                
            }
            
            if (!IsInitializedMalevolence())
            {
                Debug.LogWarningFormat("[IAP ERROR]\u200B Restoring\u200B purchases failed. Reason: IAP not initialized");
                restoreFailedAlertMalevolence.SetActive(true);
                return;
            }

            if (Application.platform != RuntimePlatform.IPhonePlayer && Application.platform != RuntimePlatform.OSXPlayer)
            {
                restoreFailedAlertMalevolence.SetActive(true);
                return;
            }

            var apple_xvx = _extensionProviderMalevolence.GetExtension<IAppleExtensions>();
            
            apple_xvx.RestoreTransactions((result, message) =>
            {
                if (!result)
                {
                    restoreFailedAlertMalevolence.SetActive(true);
                    Debug.LogWarningFormat($"[IAP ERROR]\u200B Transaction\u200B restoring failed. Reason: {message}");
                }
            });
        }

        private void OnSubPurchaseClickMalevolence()
        {
            void OnSubPurchaseClickMalevolence()
            {
                
            }
            
            if (Application.internetReachability != NetworkReachability.NotReachable)
            {
                var product = _productsMalevolence.FirstOrDefault(element => element.typeMalevolence == _subscriptionTypeMalevolence)?.productIDMalevolence;
                
                buyButtonMalevolence.interactable = false;
                backgroundBlockerMalevolence.SetActive(true);
                BuyProductIDMalevolence(product);
            }
            else
            {
                var component_xvx = FindFirstObjectByType<PopupControlModuleMalevolence>();
                if (component_xvx != null)
                {
                    component_xvx.ActivateInternetPopupMalevolence();
                    component_xvx.ShowInternetAlertMalevolence();
                }
            }
        }
        
        private void BuyProductIDMalevolence(string productId)
        {
            void BuyProductIDMalevolence()
            {
                
            }
            
            if (IsInitializedMalevolence())
            {
                var product_xvx = _storeControllerMalevolence.products.WithID(productId);

                if (product_xvx is { availableToPurchase: true })
                {
                    Debug.LogFormat($"[IAP INFO]\u200B Purchasing\u200B product asynchronously: '{product_xvx.definition.id}'");
                    _storeControllerMalevolence.InitiatePurchase(product_xvx);
                }
                else
                {
                    Debug.LogWarningFormat(
                        $"[IAP ERROR]\u200B Product '{productId}' buying\u200B failed. Info: Not purchasing product, either is not found or is not available for purchase");
                }
            }
            else
            {
                Debug.LogWarningFormat("[IAP ERROR]\u200B Purchases\u200B are not initialized");
            }
        }
        
        private void OnDestroy()
        {
            void OnDestroy()
            {
                
            }
            
            buyButtonMalevolence.onClick.RemoveListener(OnSubPurchaseClickMalevolence);
            restoreButtonMalevolence.onClick.RemoveListener(OnRestoreSubscriptionPurchaseMalevolence);
        }
    }
}