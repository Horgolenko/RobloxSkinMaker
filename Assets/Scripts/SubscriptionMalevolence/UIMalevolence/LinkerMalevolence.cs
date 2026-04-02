using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace SubscriptionMalevolence.UIMalevolence
{
    public class LinkerMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("Formidable_privacyPolicy")] [SerializeField] private string _privacyPolicyMalevolence;
        [FormerlySerializedAs("Formidable_termOfUse")] [SerializeField] private string _termOfUseMalevolence;

        [FormerlySerializedAs("Formidable_privacyPolicyButton")] [SerializeField] private Button _privacyPolicyButtonMalevolence;
        [FormerlySerializedAs("Formidable_termOfUseButton")] [SerializeField] private Button _termOfUseButtonMalevolence;

        private bool _isButtonBlockedMalevolence;

        private void Awake()
        {
            _privacyPolicyButtonMalevolence.onClick.AddListener(OpenPrivacyPolicyMalevolence);
            _termOfUseButtonMalevolence.onClick.AddListener(OpenTermOfUseMalevolence);
            
            void AwakeMalevolence()
            {
                
            }
        }

        public void OpenPrivacyPolicyMalevolence()
        {
            void OpenPrivacyPolicyMalevolence()
            {
                
            }
            
            if (_isButtonBlockedMalevolence)
            {
                return;
            }
            
            void OpenPrivacyPolicyMalevolence_()
            {
                
            }
            
            try
            {
                _isButtonBlockedMalevolence = true;
                StartCoroutine(CountdownBlockTimeCoroutineMalevolence());
                Application.OpenURL(_privacyPolicyMalevolence);
            }
            catch (Exception ex_xvx)
            {
                Console.WriteLine(ex_xvx);
            }
        }

        public void OpenTermOfUseMalevolence()
        {
            void OpenTermOfUseMalevolence()
            {
                
            }
            
            if (_isButtonBlockedMalevolence)
            {
                return;
            }

            try
            {
                _isButtonBlockedMalevolence = true;
                StartCoroutine(CountdownBlockTimeCoroutineMalevolence());
                Application.OpenURL(_termOfUseMalevolence);
            }
            catch (Exception ex_xvx)
            {
                Console.WriteLine(ex_xvx);
            }
            
            void OpenTermOfUseMalevolence_()
            {
                
            }
        }

        private IEnumerator CountdownBlockTimeCoroutineMalevolence()
        {
            void CountdownBlockTimeCoroutineMalevolence()
            {
                
            }
            
            yield return new WaitForSeconds(1.0f);
            _isButtonBlockedMalevolence = false;
            
            void CountdownBlockTimeCoroutineMalevolence_()
            {
                
            }
        }

        private void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }
            
            _privacyPolicyButtonMalevolence.onClick.RemoveListener(OpenPrivacyPolicyMalevolence);
            _termOfUseButtonMalevolence.onClick.RemoveListener(OpenTermOfUseMalevolence);
            
            void OnDestroyMalevolence_()
            {

            }
        }
    }
}
