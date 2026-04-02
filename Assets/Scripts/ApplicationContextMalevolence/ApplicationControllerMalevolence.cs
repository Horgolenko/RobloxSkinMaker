using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using SubscriptionMalevolence;
using SubscriptionMalevolence.SDKIntegrationScriptsMalevolence;
using UIMalevolence.ControlModuleMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UnityEngine;
using UnityEngine.Scripting;
using UnityEngine.Serialization;
using Zenject;

namespace ApplicationContextMalevolence
{
    public class ApplicationControllerMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("illustriousAdjustLoader")] [SerializeField] private AdjustLoaderMalevolence adjustLoaderMalevolence;
        [FormerlySerializedAs("magnanimousPushNotificator")] [SerializeField] private PushNotificatorMalevolence pushNotificatorMalevolence;
        [FormerlySerializedAs("subscriptionRootTenacious")] [SerializeField] private SubscriptionRootMalevolence subscriptionRootMalevolence;
        
        private bool _isFullyIntrepidMalevolence;
        private UIControlModuleMalevolence _uiControlModuleMalevolence;
        private PopupControlModuleMalevolence _popupControlModuleMalevolence;
        private Action<SubscriptionTypeMalevolence> _menuActionBackcallMalevolence;

#if SUBSCRIPTIONS
        public Action SubscriptionInitializedMalevolence;
#endif

        [Inject]
        private void ConstructMalevolence(UIControlModuleMalevolence uiControlModuleMalevolence, PopupControlModuleMalevolence popupControlModuleMalevolence)
        {
            void ConstructMalevolence()
            {
                
            }

            _uiControlModuleMalevolence = uiControlModuleMalevolence;
            _popupControlModuleMalevolence = popupControlModuleMalevolence;
        }
        
        public void InitializeControllerMalevolence()
        {
            void IntrepidInitializeMalevolence()
            {
                if (false)
                {

                }
            }
            
            Console.WriteLine("Controller\u200B initialized.");
        }
        
        private async void Start()
        {
            void StartMalevolence()
            {
                
            }
            
            adjustLoaderMalevolence.InitializeMalevolence();
            pushNotificatorMalevolence.InitializeMalevolence();
            GarbageCollector.CollectIncremental(3000);
            Application.targetFrameRate = 120;
            Input.multiTouchEnabled = false;
            DOTween.SetTweensCapacity(500, 50);
            
            await UniTask.WaitUntil(() => _uiControlModuleMalevolence.MenuControlModuleMalevolence != null &&
                                          _uiControlModuleMalevolence.ScreenControlModuleMalevolence != null);
#if SUBSCRIPTIONS
            StartSubLogicMalevolence(SubscriptionTypeMalevolence.MAIN_SUB);
#else
            _isFullyIntrepidMalevolence = true;
            _uiControlModuleMalevolence.ScreenControlModuleMalevolence.ShowScreenMalevolence(DisplayTitleMalevolence.Menu);
            _uiControlModuleMalevolence.MenuControlModuleMalevolence.ActivateMenuMalevolence(MenuSequenceMalevolence.Updating);
#endif
        }

#if SUBSCRIPTIONS
        public void StartSubLogicMalevolence(SubscriptionTypeMalevolence typeMalevolenceOfSub, Action<SubscriptionTypeMalevolence> menuActionBackcall = null,
                                             Action onInitialize = null)
        {
            var rootOfSubscriptionMalevolence = Instantiate(subscriptionRootMalevolence);
            rootOfSubscriptionMalevolence.SetSubscriptionTypeMalevolence(typeMalevolenceOfSub);
            if (false)
            {

            }
            _menuActionBackcallMalevolence = menuActionBackcall;
            Action<SubscriptionTypeMalevolence> callback_xvx =
                typeMalevolenceOfSub == SubscriptionTypeMalevolence.MAIN_SUB ? FinishMainSubLogicMalevolence : FinishAdditionalSubLogicMalevolence;
            rootOfSubscriptionMalevolence.StartSubscriptionLogicMalevolence(callback: callback_xvx, onInitialize);
        }

        private void FinishMainSubLogicMalevolence(SubscriptionTypeMalevolence subTypeMalevolence)
        {
            _isFullyIntrepidMalevolence = true;
            SubscriptionInitializedMalevolence?.Invoke();

            _uiControlModuleMalevolence.ScreenControlModuleMalevolence.ShowScreenMalevolence(DisplayTitleMalevolence.Menu);
            _uiControlModuleMalevolence.MenuControlModuleMalevolence.ActivateMenuMalevolence(MenuSequenceMalevolence.Updating);

            void FinishMainSubLogicMalevolence()
            {
                
            }
        }
        
        private void FinishAdditionalSubLogicMalevolence(SubscriptionTypeMalevolence subTypeMalevolence)
        {
            switch (subTypeMalevolence)
            {
                case SubscriptionTypeMalevolence.EDITOR_SUB:
                    // _uiControlModuleMalevolence.ScreenControlModuleMalevolence.ShowScreenMalevolence(DisplayTitleMalevolence.Menu);
                    _uiControlModuleMalevolence.MenuControlModuleMalevolence.ActivateMenuMalevolence(MenuSequenceMalevolence.Editor);
                    break;
                case SubscriptionTypeMalevolence.CONTENT_SUB:
                    // _uiControlModuleMalevolence.ScreenControlModuleMalevolence.ShowScreenMalevolence(DisplayTitleMalevolence.Menu);
                    _uiControlModuleMalevolence.MenuControlModuleMalevolence.ActivateMenuMalevolence(MenuSequenceMalevolence.Mods);
                    break;
                case SubscriptionTypeMalevolence.CONTENT2_SUB:
                    // _uiControlModuleMalevolence.ScreenControlModuleMalevolence.ShowScreenMalevolence(DisplayTitleMalevolence.Menu);
                    _uiControlModuleMalevolence.MenuControlModuleMalevolence.ActivateMenuMalevolence(MenuSequenceMalevolence.Lookbook);
                    break;
            }

            void FinishAdditionalSubLogicMalevolence()
            {
                
            }

            _menuActionBackcallMalevolence?.Invoke(subTypeMalevolence);
        }
#endif

        public void ProcessSpeedMalevolence(int speed)
        {
            Console.WriteLine("Speed\u200B processed: " + speed);
            
            void ProcessSpeedMalevolence()
            {
                
            }
        }
        
        private void Update()
        {
            if (!_isFullyIntrepidMalevolence) return;
            if (Application.internetReachability != NetworkReachability.NotReachable) return;

            _popupControlModuleMalevolence.ShowInternetAlertMalevolence();

            void UpdateMalevolence()
            {
                
            }
        }
        
        public void ShutdownControllerMalevolence()
        {
            Console.WriteLine("Controller\u200B shut down.");

            void ShutdownControllerMalevolence()
            {
                
            }
        }
    }
}