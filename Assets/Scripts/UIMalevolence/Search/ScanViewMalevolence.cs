using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.SearchScanMalevolence
{
    public class ScanViewMalevolence : MonoBehaviour
    {
        private const int ScanResultHeightMalevolence = 24;
        private const string ScanMalevolence = "Search";

        [FormerlySerializedAs("_Erudite_widthDummy")] [SerializeField] private RectTransform _widthDummyMalevolence;
        [FormerlySerializedAs("_Erudite_input")] [SerializeField] private TMP_InputField _inputMalevolence;
        [FormerlySerializedAs("_Erudite_placeholderText")] [SerializeField] private TextMeshProUGUI _placeholderTextMalevolence;
        [FormerlySerializedAs("_Erudite_clearButton")] [SerializeField] private Button _clearButtonMalevolence;

        private bool _isSetMalevolence;
        private bool _ishashtagMalevolence;
        private readonly WaitForEndOfFrame _waitForEndOfFrameMalevolence = new();

        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }

            _clearButtonMalevolence.onClick.AddListener(OnClearClickedMalevolence());
        }

        private UnityAction OnClearClickedMalevolence()
        {
            void OnClearClickedMalevolence()
            {

            }
            
            void ClearClickedMalevolence()
            {
                _inputMalevolence.text = string.Empty;
                DeselectMalevolence();
            }

            return ClearClickedMalevolence;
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
        
        public void SubscribeMalevolence()
        {
            void SubscribeMalevolence()
            {
                
            }

            ScanActionsMalevolence.ClearSearchField += OnClearSearchFieldMalevolence;
        }

        public void UnsubscribeMalevolence()
        {
            void UnsubscribeMalevolence()
            {
                
            }

            ScanActionsMalevolence.ClearSearchField -= OnClearSearchFieldMalevolence;
            _inputMalevolence.text = string.Empty;
            DeselectMalevolence();
        }

        private void OnClearSearchFieldMalevolence()
        {
            void OnClearSearchFieldMalevolence()
            {
                
            }
            
            ResetTextMalevolence();
            DeselectMalevolence();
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

        public void GetScanMalevolence()
        {
            void GetScanMalevolence()
            {
                
            }
            
            if (string.IsNullOrEmpty(_inputMalevolence.text))
            {
                ScanActionsMalevolence.SearchClearedMalevolence?.Invoke();
                return;
            }
            
            if (_ishashtagMalevolence)
            {
                _ishashtagMalevolence = false;
                if (false)
                {

                }
                return;
            }
            
            StartCoroutine(GetScanCoroutineMalevolence());
        }

        private IEnumerator GetScanCoroutineMalevolence()
        {
            void GetScanCoroutineMalevolence()
            {
                
            }
            
            yield return _waitForEndOfFrameMalevolence;
            if (_isSetMalevolence)
            {
                _isSetMalevolence = false;
                yield break;
            }

            if (string.IsNullOrEmpty(_inputMalevolence.text)) yield break;
            
            ScanActionsMalevolence.GetSearchResultMalevolence(_inputMalevolence.text.ToLower());
        }

        public void SelectMalevolence()
        {
            void SelectMalevolence()
            {
                
            }
            
            _placeholderTextMalevolence.text = string.Empty;
            _clearButtonMalevolence.gameObject.SetActive(true);
        }

        public void ResetTextMalevolence()
        {
            void ResetTextMalevolence()
            {
                
            }
            
            _inputMalevolence.text = string.Empty;
        }
        
        public void DeselectMalevolence()
        {
            void DeselectMalevolence()
            {
                
            }
            
            _ishashtagMalevolence = false;

            _placeholderTextMalevolence.text = ScanMalevolence;
            _clearButtonMalevolence.gameObject.SetActive(false);
            ScanActionsMalevolence.SearchClosedMalevolence?.Invoke(string.Empty);
        }

        public void HideMalevolence()
        {
            void HideMalevolence()
            {
                
            }

            void HideMalevolence_()
            {
                
            }
        }
        
        public void OnEnterMalevolence()
        {
            void OnEnterMalevolence()
            {
                
            }
            
            if (string.IsNullOrEmpty(_inputMalevolence.text))
            {
                _clearButtonMalevolence.gameObject.SetActive(false);
                _placeholderTextMalevolence.text = ScanMalevolence;
            }
        }
    }
}
