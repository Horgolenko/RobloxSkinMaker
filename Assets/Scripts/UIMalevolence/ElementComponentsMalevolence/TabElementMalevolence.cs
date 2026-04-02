using TMPro;
using UIMalevolence.DropdownExpansionMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public class TabElementMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_label_Mellifluous")] [SerializeField] private TextMeshProUGUI _labelMalevolence;
        [FormerlySerializedAs("_button_Mellifluous")] [SerializeField] private Button _buttonMalevolence;
        [FormerlySerializedAs("_backImage")] [SerializeField] private Image _backImageMalevolence;

        private MenuSequenceMalevolence _menuSequenceMalevolence;
        private Sprite _defaultSpriteMalevolence;
        private Sprite _selectedSpriteMalevolence;
        
        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }

            _buttonMalevolence.onClick.AddListener(OnHashtagClickedMalevolence());
            PulldownElementMalevolence.ElementSelectedMalevolence += ElementEruditeSelectedMalevolence;
        }

        private void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }
            
            PulldownElementMalevolence.ElementSelectedMalevolence -= ElementEruditeSelectedMalevolence;
        }

        private void ElementEruditeSelectedMalevolence(MenuSequenceMalevolence menuSequenceMalevolence)
        {
            void ElementEruditeSelectedMalevolence()
            {
                
            }
            
            if (menuSequenceMalevolence == _menuSequenceMalevolence)
            {
                DeactivateMalevolence();
            }
            else
            {
                ActivateMalevolence();
            }
        }
        
        private UnityAction OnHashtagClickedMalevolence()
        {
            void OnHashtagClickedMalevolence()
            {
                
            }
            
            void HashtagMalevolence()
            {
                PulldownElementMalevolence.ElementSelectedMalevolence(_menuSequenceMalevolence);
            }

            return HashtagMalevolence;
        }

        public void InitMalevolence(MenuSequenceMalevolence menuSequenceMalevolence, Sprite defaultSprite, Sprite selectedSprite)
        {
            void InitMalevolence()
            {
                
            }
            
            _menuSequenceMalevolence = menuSequenceMalevolence;
            _defaultSpriteMalevolence = defaultSprite;
            _selectedSpriteMalevolence = selectedSprite;
            _labelMalevolence.text = menuSequenceMalevolence.ToString();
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
