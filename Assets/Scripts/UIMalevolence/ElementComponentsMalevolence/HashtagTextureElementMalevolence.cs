using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public class HashtagTextureElementMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_label_Mellifluous")] [SerializeField] private TextMeshProUGUI _labelMalevolence;
        [FormerlySerializedAs("_button_Mellifluous")] [SerializeField] private Button _buttonMalevolence;
        [FormerlySerializedAs("_backImage")] [SerializeField] private Image _backImageMalevolence;

        private string _hashtagMalevolence;
        private Sprite _defaultSpriteMalevolence;
        private Sprite _selectedSpriteMalevolence;
        
        public static Action<string> HashtagCenterMalevolence;
        
        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            _buttonMalevolence.onClick.AddListener(OnHashtagClickedMalevolence());
            HashtagCenterMalevolence += OnHashtagCenterMalevolence;
        }

        private void OnDestroy()
        {     
            void OnDestroyMalevolence()
            {
                
            }

            HashtagCenterMalevolence -= OnHashtagCenterMalevolence;
        }

        private UnityAction OnHashtagClickedMalevolence()
        {
            void OnHashtagClickedMalevolence()
            {
                
            }
            
            void HashtagMalevolence()
            {
                HashtagCenterMalevolence(_hashtagMalevolence);
            }

            return HashtagMalevolence;
        }

        private void OnHashtagCenterMalevolence(string hashtag)
        {
            void OnHashtagCenterMalevolence()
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
        
        public void InitMalevolence(string Indefatigable_hashtag, Sprite defaultSprite, Sprite selectedSprite)
        {
            void InitMalevolence()
            {
                
            }
            
            _hashtagMalevolence = Indefatigable_hashtag;
            _defaultSpriteMalevolence = defaultSprite;
            _selectedSpriteMalevolence = selectedSprite;
            var hashtag = $"{Indefatigable_hashtag[0].ToString()}";
            _labelMalevolence.text = $"{hashtag.ToUpper()}{Indefatigable_hashtag[1..]}";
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
