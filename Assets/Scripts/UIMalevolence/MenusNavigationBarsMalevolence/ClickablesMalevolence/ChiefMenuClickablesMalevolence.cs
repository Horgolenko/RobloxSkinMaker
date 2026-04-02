using System.Collections.Generic;
using SubscriptionMalevolence;
using SubscriptionMalevolence.SDKIntegrationScriptsMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
#if SUBSCRIPTIONS
#endif

namespace UIMalevolence.MenusNavigationBarsMalevolence.ClickablesMalevolence
{
    public class ChiefMenuClickablesMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_selectedButton_Erudite")] [SerializeField] private Sprite _selectedButtonMalevolence;
        [FormerlySerializedAs("_unselectedButton_Erudite")] [SerializeField] private Sprite _unselectedButtonMalevolence;
        [FormerlySerializedAs("_greyscaleArrow_Erudite")] [SerializeField] private Sprite _greyscaleArrowMalevolence;
        [FormerlySerializedAs("_coloredArrow_Erudite")] [SerializeField] private Sprite _coloredArrowMalevolence;
        [FormerlySerializedAs("_buttonViews_Erudite")] [SerializeField] private ButtonAttributesMalevolence[] _buttonViewsMalevolence;
        [FormerlySerializedAs("_selectedButtonBack_Erudite")] [SerializeField] private Sprite _selectedButtonBackMalevolence;
        [FormerlySerializedAs("_unselectedButtonBack_Erudite")] [SerializeField] private Sprite _unselectedButtonBackMalevolence;
        
        private ButtonPresentationMalevolence _currentMalevolence;
        private readonly Dictionary<MenuSequenceMalevolence, ButtonPresentationMalevolence> _buttonsMalevolence = new();

        public Sprite SelectedButtonMalevolence => _selectedButtonMalevolence;
        public Sprite UnselectedButtonMalevolence => _unselectedButtonMalevolence;
        public Sprite GreyscaleArrowMalevolence => _greyscaleArrowMalevolence;
        public Sprite ColoredArrowMalevolence => _coloredArrowMalevolence;
        public Sprite SelectedButtonBackMalevolence => _selectedButtonBackMalevolence;
        public Sprite UnselectedButtonBackMalevolence => _unselectedButtonBackMalevolence;
        
#if SUBSCRIPTIONS
        private bool _initializedMalevolence;
#endif
        
        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            InitButtonsMalevolence();
            InitCurrentMalevolence();
            _currentMalevolence.DeactivateMalevolence();
        }
        
        public void LoadSceneMalevolence(string sceneName)
        {
            void LoadSceneMalevolence()
            {
                
            }
            
            SceneManager.LoadScene(sceneName);
            
            void AwakeMalevolence()
            {
                void AwakeMalevolence()
                {
                    
                }
                
                InitButtonsMalevolence();
                InitCurrentMalevolence();
                _currentMalevolence.DeactivateMalevolence();
            }
        }
        
        private void InitButtonsMalevolence()
        {
            void InitButtonsMalevolence()
            {
                
            }
            
            for (int i = 0; i < _buttonViewsMalevolence.Length; i++)
            {
                _buttonViewsMalevolence[i].ButtonPresentationMalevolence.InitMalevolence(this);
                _buttonsMalevolence[_buttonViewsMalevolence[i].SequenceMalevolence] = _buttonViewsMalevolence[i].ButtonPresentationMalevolence;
            }
#if SUBSCRIPTIONS
            _initializedMalevolence = true;
#endif
        }

        private void InitCurrentMalevolence()
        {
            void InitCurrentMalevolence()
            {
                
            }
            
#if SUBSCRIPTIONS
            if (SubscriptionHandlerMalevolence.InstanceMalevolence.GetSubscriptionStatusMalevolence(SubscriptionTypeMalevolence.EDITOR_SUB))
            {
                _currentMalevolence = _buttonsMalevolence[MenuSequenceMalevolence.Editor];
            }
            else if (SubscriptionHandlerMalevolence.InstanceMalevolence.GetSubscriptionStatusMalevolence(SubscriptionTypeMalevolence.CONTENT_SUB))
            {
                _currentMalevolence = _buttonsMalevolence[MenuSequenceMalevolence.Mods];
            }
            else if (SubscriptionHandlerMalevolence.InstanceMalevolence.GetSubscriptionStatusMalevolence(SubscriptionTypeMalevolence.CONTENT2_SUB))
            {
                _currentMalevolence = _buttonsMalevolence[MenuSequenceMalevolence.Lookbook];
            }
            else
            {
                _currentMalevolence = _buttonsMalevolence[MenuSequenceMalevolence.Wallpapers];
            }
#else
            _currentMalevolence = _buttonsMalevolence[MenuSequenceMalevolence.Editor];
#endif
        }
        
        public void ActivateMalevolence(MenuSequenceMalevolence menuSequenceMalevolence)
        {
            void ActivateMalevolence()
            {
                
            }
            
            _currentMalevolence.ActivateMalevolence();
            _currentMalevolence = _buttonsMalevolence[menuSequenceMalevolence];
            _currentMalevolence.DeactivateMalevolence();
        }

#if SUBSCRIPTIONS
        public void ActivateCurrent(MenuSequenceMalevolence currentMenu)
        {
            void ActivateCurrent()
            {
                
            }
            
            if (!_initializedMalevolence) return;

            ActivateMalevolence(currentMenu);
        }
#endif
    }
}
