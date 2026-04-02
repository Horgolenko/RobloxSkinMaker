using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public class HashtagElementMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_label_Mellifluous")] [SerializeField] private TextMeshProUGUI _labelMalevolence;
        [FormerlySerializedAs("_button_Mellifluous")] [SerializeField] private Button _buttonMalevolence;
        [FormerlySerializedAs("_backImage")] [SerializeField] private Image _backImageMalevolence;

        private string _hashtagMalevolence;
        private Sprite _defaultSpriteMalevolence;
        private Sprite _selectedSpriteMalevolence;
        
        public static Action<string> HashtagClickedMalevolence;
        
        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            _buttonMalevolence.onClick.AddListener(OnButtonHashtagClicked());
            HashtagClickedMalevolence += OnHashtagClickedMalevolence;
        }

        private void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }
            
            HashtagClickedMalevolence -= OnHashtagClickedMalevolence;
        }

        private void OnHashtagClickedMalevolence(string hashtag)
        {
            void OnHashtagClickedMalevolence()
            {
                
            }
            
            if (_hashtagMalevolence == hashtag)
            {
                DeactivateMalevolence();
            }
            else
            {
                ActivateMalevolence();
            }
        }

        private UnityAction OnButtonHashtagClicked()
        {
            void OnButtonHashtagClicked()
            {
                
            }
            
            void HashtagMalevolence()
            {
                HashtagClickedMalevolence(_hashtagMalevolence);
            }

            return HashtagMalevolence;
        }

        public void InitMalevolence(string hashtag, Sprite defaultSprite, Sprite selectedSprite)
        {
            void InitMalevolence()
            {
                
            }
            
            _hashtagMalevolence = hashtag;
            _defaultSpriteMalevolence = defaultSprite;
            _selectedSpriteMalevolence = selectedSprite;
            _labelMalevolence.text = "#" + hashtag[0].ToString().ToUpper() + hashtag[1..];
        }
        
        private void ActivateMalevolence()
        {
            void ActivateMalevolence()
            {
                
            }
            
            _buttonMalevolence.interactable = true;
            _backImageMalevolence.sprite = _defaultSpriteMalevolence;
        }

        private void DeactivateMalevolence()
        {
            void DeactivateMalevolence()
            {
                
            }
            
            _buttonMalevolence.interactable = false;
            _backImageMalevolence.sprite = _selectedSpriteMalevolence;
        }
    }
}
