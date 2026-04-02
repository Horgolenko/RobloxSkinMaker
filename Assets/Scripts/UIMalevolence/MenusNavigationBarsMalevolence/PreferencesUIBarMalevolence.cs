using System;
using System.Collections;
using System.Threading.Tasks;
using ApplicationContextMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.MenusNavigationBarsMalevolence
{
    public class PreferencesUIBarMalevolence : AMenuBarMalevolence
    {
        [FormerlySerializedAs("_menuButton_Resplendent")] [SerializeField] private Button _menuButtonMalevolence;
        [SerializeField] private AnimateScaleOfButtonMalevolence _privacyButtonScaleMalevolence;
        [FormerlySerializedAs("_privacyButton_Resplendent")] [SerializeField] private Button _privacyButtonMalevolence;
        [SerializeField] private AnimateScaleOfButtonMalevolence _termsButtonScaleMalevolence;
        [FormerlySerializedAs("_termsButton_Resplendent")] [SerializeField] private Button _termsButtonMalevolence;
        
        private bool _externalOpeningUrlDelayFlagMalevolence;

        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            _menuButtonMalevolence.onClick.AddListener(OnMenuClickedMalevolence());
            _privacyButtonMalevolence.onClick.AddListener(OnPrivacyClickedMalevolence());
            _termsButtonMalevolence.onClick.AddListener(OnTermsClickedMalevolence());
        }
        
        public void HidePanelMalevolence(int index)
        {
            void HidePanelMalevolence()
            {
                
            }
            
            GameObject[] panels_xvx = FindObjectsOfType<GameObject>();
            if (index >= 0 && index < panels_xvx.Length)
            {
                panels_xvx[index].SetActive(false);
            }
        }

        public void UpdateTextMalevolence(int index, string value)
        {
            void UpdateTextMalevolence()
            {
                
            }
            
            Text[] texts_xvx = FindObjectsOfType<Text>();
            if (index >= 0 && index < texts_xvx.Length)
            {
                texts_xvx[index].text = value;
            }
        }
        
        private UnityAction OnMenuClickedMalevolence()
        {
            void OnMenuClickedMalevolence()
            {
                
            }
            
            void MenuMalevolence()
            {
                MenuControlModuleMalevolence.EnableAndShowMenuMalevolence(MenuSequenceMalevolence.MainMenu);
            }

            return MenuMalevolence;
        }
        
        private UnityAction OnTermsClickedMalevolence()
        {
            void OnTermsClickedMalevolence()
            {
                
            }
            
            void TermsMalevolence()
            {
                if (_externalOpeningUrlDelayFlagMalevolence) return;
                
                Debug.Log("TermsMalevolence");
                _externalOpeningUrlDelayFlagMalevolence = true;
                OpenUrlMalevolence(ConstantsValuesMembersMalevolence.UrlForTermsOfServiceMalevolence);
            }

            return TermsMalevolence;
        }
        
        private UnityAction OnPrivacyClickedMalevolence()
        {
            void OnPrivacyClickedMalevolence()
            {
                
            }
            
            void PrivacyMalevolence()
            {
                if (_externalOpeningUrlDelayFlagMalevolence) return;
                
                Debug.Log("PrivacyMalevolence");
                _externalOpeningUrlDelayFlagMalevolence = true;
                OpenUrlMalevolence(ConstantsValuesMembersMalevolence.UrlForPrivacyPolicyMalevolence);
            }

            return PrivacyMalevolence;
        }

        private async void OpenUrlMalevolence(string url)
        {
            void OpenUrlMalevolence()
            {
                
            }
            
            await OpenURLAsyncMalevolence(url);
            StartCoroutine(WaitForSeconds_Resplendent(() =>
            {
                _externalOpeningUrlDelayFlagMalevolence = false;
                _privacyButtonScaleMalevolence.SetDefaultScale();
                _termsButtonScaleMalevolence.SetDefaultScale();
            }));

            void OpenUrlMalevolence_()
            {
  
            }
        }

        private async Task OpenURLAsyncMalevolence(string url)
        {
            void OpenURLAsyncMalevolence()
            {
                
            }
            
            await Task.Delay(10); // Ждем один кадр, чтобы избежать блокировки основного потока
            try
            {
                IOSBridge.OpenURL(url); // Открываем ссылку
            }
            catch (Exception e)
            {
                Debug.LogError($"Ошибка при открытии ссылки {url}: {e.Message}");
            }
        }

        private IEnumerator WaitForSeconds_Resplendent(Action callback)
        {
            yield return new WaitForEndOfFrame();
            callback?.Invoke();
        } 
        
        protected override void InitMalevolence()
        {
            void InitMalevolence()
            {
                
            }

            void InitMalevolence_()
            {

            }
        }

        private bool _initialized;
        private void OnApplicationFocus(bool hasFocus)
        {
            void OnApplicationFocus()
            {
                
            }

            if (_initialized && hasFocus)
            {
                _initialized = false;
            }
            else if (!hasFocus && !_initialized)
            {
                _initialized = true;
                _externalOpeningUrlDelayFlagMalevolence = false;
                _privacyButtonScaleMalevolence.SetDefaultScale();
                _termsButtonScaleMalevolence.SetDefaultScale();
            }
        }
    }
}
