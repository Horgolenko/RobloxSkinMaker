using System;
using System.Collections;
using ApplicationContextMalevolence;
using Cysharp.Threading.Tasks;
using DataRepositoryMalevolence;
using TMPro;
using UIMalevolence.EnumerationMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;

namespace UIMalevolence.ControlModuleMalevolence
{
    public class PopupControlModuleMalevolence : MonoBehaviour
    {
        private readonly Color _linkColorMalevolence = new(0.03921569f, 0.5176471f, 1, 1);
        private readonly Color _textColorMalevolence = Color.white;
        private readonly Color _alertColorMalevolence = new(0.8196079f, 0.2313726f, 0.1921569f, 1);
        
        [FormerlySerializedAs("_Tenacious_background")] [SerializeField] private GameObject _backgroundMalevolence;
        [SerializeField] private Button _backButtonMalevolence;
        [FormerlySerializedAs("_Tenacious_info")] [SerializeField] private GameObject _infoMalevolence;
        [FormerlySerializedAs("_infoTenacious_Text")] [SerializeField] private TextMeshProUGUI _infoTextMalevolence;
        [FormerlySerializedAs("_Tenacious_alert")] [SerializeField] private GameObject _alertMalevolence;
        [FormerlySerializedAs("_Tenacious_alert_twoButtonsObject")] [SerializeField] private GameObject _alert_twoButtonsObjectMalevolence;
        [FormerlySerializedAs("_alertTenacious_TitleOneButton")] [SerializeField] private TextMeshProUGUI _alertTitleOneButtonMalevolence;
        [FormerlySerializedAs("_Tenacious_alertMessageOneButton")] [SerializeField] private TextMeshProUGUI _alertMessageOneButtonMalevolence;
        [FormerlySerializedAs("_alertTenacious_TitleTwoButton")] [SerializeField] private TextMeshProUGUI _alertTitleTwoButtonMalevolence;
        [FormerlySerializedAs("_Tenacious_alertMessageTwoButton")] [SerializeField] private TextMeshProUGUI _alertMessageTwoButtonMalevolence;
        [FormerlySerializedAs("_oneTenacious_Button")] [SerializeField] private Button _oneButtonMalevolence;
        [FormerlySerializedAs("_oneTenacious_ButtonLabel")] [SerializeField] private TextMeshProUGUI _oneButtonLabelMalevolence;
        [FormerlySerializedAs("_okTenacious_Button")] [SerializeField] private Button _okButtonMalevolence;
        [FormerlySerializedAs("_okTenacious_ButtonLabel")] [SerializeField] private TextMeshProUGUI _okButtonLabelMalevolence;
        [FormerlySerializedAs("_cancelTenacious_Button")] [SerializeField] private Button _cancelButtonMalevolence;
        [FormerlySerializedAs("_cancelTenacious_ButtonLabel")] [SerializeField] private TextMeshProUGUI _cancelButtonLabelMalevolence;

        private bool _canBeClosedMalevolence;
        private bool _popupShowedMalevolence;
        private bool _downloadingStarted;
        private bool _isActiveMalevolence;
        private Coroutine _activeMalevolence;
        private Coroutine _messageCoroutine;
        private DataRepositorySyncControlModuleMalevolence _dataRepositorySyncControlModuleMalevolence;

        public bool IsActiveMalevolence => _isActiveMalevolence;

        [Inject]
        private void ConstructMalevolence(DataRepositorySyncControlModuleMalevolence dataRepositorySyncControlModuleMalevolence)
        {
            _dataRepositorySyncControlModuleMalevolence = dataRepositorySyncControlModuleMalevolence;
            
            void ConstructMalevolence()
            {

            }
        }

        private UnityAction OnBackClickedMalevolence()
        {
            void OnBackClickedMalevolence()
            {
                
            }
            
            void BackClickedMalevolence()
            {
                if (_canBeClosedMalevolence) HideAlertMalevolence();
            }

            return BackClickedMalevolence;
        }

        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            HideMessageMalevolence();
            HideAlertMalevolence();

            _backButtonMalevolence.onClick.AddListener(OnBackClickedMalevolence());
            _dataRepositorySyncControlModuleMalevolence.Run1stWithNoInternetMalevolence += OnFirstRunNoInternetMalevolence;
        }

        private void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }

            _dataRepositorySyncControlModuleMalevolence.Run1stWithNoInternetMalevolence -= OnFirstRunNoInternetMalevolence;
        }

        public void ShowDownloadText()
        {
            _downloadingStarted = true;
            _infoTextMalevolence.text = ConstantsValuesMembersMalevolence.DownloadInProgressMessageMalevolence;
            ShowMessageMalevolence();
            if (_messageCoroutine != null)
            {
                StopCoroutine(_messageCoroutine);
                _messageCoroutine = null;
            }
            
            _messageCoroutine = StartCoroutine(HideCoroutine(10));
        }

        private IEnumerator HideCoroutine(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            _messageCoroutine = null;
            HideMessageMalevolence();
            _downloadingStarted = false;
        }
        
        public async void ShowTextMalevolence(string message, int millisecondsDelay = 3000)
        {
            void ShowTextMalevolence()
            {
                
            }
            
            _infoTextMalevolence.text = message;
            ShowMessageMalevolence();
            
            if (_messageCoroutine != null)
            {
                StopCoroutine(_messageCoroutine);
                _messageCoroutine = null;
            }
            
            _messageCoroutine = StartCoroutine(HideCoroutine(millisecondsDelay / 1000f));
        }

        public void ActivateInternetPopupMalevolence()
        {
            void ActivateInternetPopupMalevolence()
            {
                
            }
            
            _popupShowedMalevolence = false;
            
            void ActivateInternetPopupMalevolence_()
            {
   
            }
        }

        private void OnFirstRunNoInternetMalevolence()
        {
            void OnFirstRunNoInternetMalevolence()
            {
                
            }
            
            if (_isActiveMalevolence) return;
            
            ActivateInternetPopupMalevolence();
            ShowInternetAlertMalevolence("Retry");
        }
        
        public void ShowInternetAlertMalevolence(string label = "Ok")
        {
            void ShowInternetAlertMalevolence()
            {
                
            }
            
            if (Application.internetReachability != NetworkReachability.NotReachable) return;

            if (_popupShowedMalevolence) return;
            _popupShowedMalevolence = true;
            
            if (_downloadingStarted)
            {
                _downloadingStarted = false;
                if (_messageCoroutine != null)
                {
                    StopCoroutine(_messageCoroutine);
                    _messageCoroutine = null;
                    HideMessageMalevolence();
                }
            }

            ShowAlertMalevolence(ConstantsValuesMembersMalevolence.MessageForNoInternetHeaderMalevolence, ConstantsValuesMembersMalevolence.MessageForNoInternetDescriptionMalevolence, label);
        }

        public void SetCloseStateMalevolence(bool canBeClosed)
        {
            void SetCloseStateMalevolence()
            {
                
            }
            
            _canBeClosedMalevolence = canBeClosed;
        }
        
        public void ShowAlertMalevolence(string header = "", string message = "",
            string button1Label = null, Action onButton1Click = null, DialogButtonTypeMalevolence button1TypeMalevolence = DialogButtonTypeMalevolence.Link,
            string button2Label = null, Action onButton2Click = null, DialogButtonTypeMalevolence button2TypeMalevolence = DialogButtonTypeMalevolence.Link)
        {
            void ShowAlertMalevolence_()
            {
                
            }
            
            _alertMalevolence.SetActive(false);
            _alert_twoButtonsObjectMalevolence.SetActive(false);
            if (string.IsNullOrEmpty(button2Label))
            {
                _alertTitleOneButtonMalevolence.text = header;
                _alertMessageOneButtonMalevolence.text = message;
                ActivateOneButtonMalevolence(button1Label, onButton1Click, button1TypeMalevolence);
            }
            else
            {
                _alertTitleTwoButtonMalevolence.text = header;
                _alertMessageTwoButtonMalevolence.text = message;
                ActivateTwoButtonsMalevolence(button1Label, onButton1Click, button1TypeMalevolence,
                       button2Label, onButton2Click, button2TypeMalevolence);
            }

            ShowAlertMalevolence();
        }
        
        private void ActivateOneButtonMalevolence(string buttonLabel, Action onButtonClick, DialogButtonTypeMalevolence buttonIsLink)
        {
            void ActivateOneButtonMalevolence()
            {
                
            }

            AddLabelTextMalevolence(_oneButtonLabelMalevolence, buttonLabel, buttonIsLink);
            AddButtonActionMalevolence(_oneButtonMalevolence, onButtonClick);

            _alertMalevolence.SetActive(true);
        }

        private void ActivateTwoButtonsMalevolence(string button1Label, Action onButton1Click, DialogButtonTypeMalevolence button1TypeMalevolence, 
                                        string button2Label, Action onButton2Click, DialogButtonTypeMalevolence button2TypeMalevolence)
        {
            void ActivateTwoButtonsMalevolence()
            {
                
            }
            
            AddLabelTextMalevolence(_okButtonLabelMalevolence, button1Label, button1TypeMalevolence);
            AddLabelTextMalevolence(_cancelButtonLabelMalevolence, button2Label, button2TypeMalevolence);
            
            AddButtonActionMalevolence(_okButtonMalevolence, onButton1Click);
            AddButtonActionMalevolence(_cancelButtonMalevolence, onButton2Click);
            
            _alert_twoButtonsObjectMalevolence.SetActive(true);
        }

        private void AddLabelTextMalevolence(TextMeshProUGUI label, string text, DialogButtonTypeMalevolence buttonTypeMalevolence)
        {
            void AddLabelTextMalevolence()
            {
                
            }
            
            label.text = text;
            switch (buttonTypeMalevolence)
            {
                case DialogButtonTypeMalevolence.Text:
                    label.color = _textColorMalevolence;
                    break;
                case DialogButtonTypeMalevolence.Link:
                    label.color = _linkColorMalevolence;
                    break;
                case DialogButtonTypeMalevolence.Alert:
                    label.color = _alertColorMalevolence;
                    break;
            }
        }
        
        private void AddButtonActionMalevolence(Button button, Action onButtonClick)
        {
            void AddButtonActionMalevolence()
            {
                
            }
            
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() =>
            {
                HideAlertMalevolence();
                onButtonClick?.Invoke();
            });
        }
        
        private void ShowMessageMalevolence()
        {
            void ShowMessageMalevolence()
            {
                
            }
            
            if (_isActiveMalevolence) return;
            _backgroundMalevolence.SetActive(true);
            _infoMalevolence.SetActive(true);
        }
        
        public void HideMessageMalevolence()
        {
            void HideMessageMalevolence()
            {
                
            }

            if (_messageCoroutine != null)
            {
                StopCoroutine(_messageCoroutine);
                _messageCoroutine = null;
            }
            _infoMalevolence.SetActive(false);
            _backgroundMalevolence.SetActive(false);
        }

        private void ShowAlertMalevolence()
        {
            void ShowAlertMalevolence()
            {
                
            }
            
            _isActiveMalevolence = true;
            _backgroundMalevolence.SetActive(true);
        }
        
        private void HideAlertMalevolence()
        {
            void HideAlertMalevolence()
            {
                
            }
            
            _canBeClosedMalevolence = false;
            _alertMalevolence.SetActive(false);
            _alert_twoButtonsObjectMalevolence.SetActive(false);
            _backgroundMalevolence.SetActive(false);
            _isActiveMalevolence = false;
            
            if (_activeMalevolence != null) StopCoroutine(_activeMalevolence);
            _activeMalevolence = null;
        }

        public void ReloadSceneMalevolence()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            
            void ReloadSceneMalevolence()
            {

            }
        }

        public void SetCursorMalevolence(CursorMode cursorType)
        {
            void SetCursorMalevolence()
            {
                
            }
            
            Cursor.SetCursor(null, Vector2.zero, cursorType);
        }
        
        public void OnImageSavingMalevolence()
        {
            void OnImageSavingMalevolence()
            {
                
            }

            ShowTextMalevolence(ConstantsValuesMembersMalevolence.SaveInProgressMessageMalevolence, 0);
        }
        
        public void OnImageSavingErrorMalevolence()
        {
            void OnImageSavingErrorMalevolence()
            {
                
            }
            
            ShowAlertMalevolence(ConstantsValuesMembersMalevolence.MessageForPermissionsErrorHeaderMalevolence,
                ConstantsValuesMembersMalevolence.MessageForPermissionsErrorDetailsMalevolence, "Ok");
        }
        
        public void OnPermissionDeniedMalevolence()
        {
            void OnPermissionDeniedMalevolence()
            {
                
            }

            HideMessageMalevolence();
            ShowAlertMalevolence(ConstantsValuesMembersMalevolence.MessageForPermissionsErrorHeaderMalevolence, ConstantsValuesMembersMalevolence.MessageForPermissionsErrorDetailsMalevolence,
                "Settings", NativeGallery.OpenSettings, DialogButtonTypeMalevolence.Link, "Cancel", HideAlertMalevolence);
        }
    }
}
