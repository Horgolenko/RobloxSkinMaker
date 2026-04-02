using System;
using DG.Tweening;
using UIMalevolence.MenusNavigationBarsMalevolence.SectionsMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.AnimatorMotionEngineMalevolence
{
    public class MenuAnimatorMotionEngineMalevolence : MonoBehaviour
    {
        private const float ShowDurationMalevolence = 0.4f;
        private const float HideDurationMalevolence = 0.2f;
        private readonly Color _startColorMalevolence = Color.clear;
        private readonly Color _endColorMalevolence = new(0, 0, 0, 0.7f);
        
        [FormerlySerializedAs("_background_Mellifluous")] [SerializeField] private Image _backgroundMalevolence;
        [FormerlySerializedAs("_backgroundButton_Mellifluous")] [SerializeField] private Button _backgroundButtonMalevolence;
        [FormerlySerializedAs("_menu_Mellifluous")] [SerializeField] private RectTransform _menuMalevolence;
        [FormerlySerializedAs("sectionMalevolenceXox")] [SerializeField] private ASectionMalevolence sectionMalevolence;

        private Vector2 _startPositionMalevolence;
        private Vector2 _endPositionMalevolence;
        
        private UnityAction OnCloseClickedMalevolence()
        {
            void OnCloseClickedMalevolence()
            {
                
            }
            
            void CloseMalevolence()
            {
                sectionMalevolence.DisableAndHideMalevolence();
                DisableAndHideMalevolence();
            }

            return CloseMalevolence;
        }
        
        public void InitMalevolence()
        {
            void InitMalevolence()
            {
                
            }

            _backgroundButtonMalevolence.onClick.AddListener(OnCloseClickedMalevolence());
            
            _endPositionMalevolence = _menuMalevolence.anchoredPosition;
            _startPositionMalevolence = new Vector2(_endPositionMalevolence.x, -_menuMalevolence.sizeDelta.y);
            _menuMalevolence.anchoredPosition = _startPositionMalevolence;
            _backgroundMalevolence.color = Color.clear;
        }
        
        public void EnableAndShowMalevolence()
        {
            void EnableAndShowMalevolence()
            {
                
            }

            _backgroundMalevolence.raycastTarget = true;
            _backgroundMalevolence.DOColor(_endColorMalevolence, ShowDurationMalevolence);
            _menuMalevolence.DOAnchorPos(_endPositionMalevolence, ShowDurationMalevolence).SetEase(Ease.Linear);
        }

        public void EnableAndShowUpdatedMalevolence(Action callback)
        {
            void EnableAndShowUpdatedMalevolence()
            {
                
            }
            
            _backgroundMalevolence.raycastTarget = true;
            _backgroundMalevolence.DOColor(_endColorMalevolence, ShowDurationMalevolence);
            var tweener_xvx = _menuMalevolence.DOAnchorPos(_endPositionMalevolence, ShowDurationMalevolence).SetEase(Ease.Linear);
            tweener_xvx.onComplete += callback.Invoke;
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

        public void UpdateSliderMalevolence(int index, float value)
        {
            void UpdateSliderMalevolence()
            {
                
            }
            
            Slider[] sliders_xvx = FindObjectsOfType<Slider>();
            if (index >= 0 && index < sliders_xvx.Length)
            {
                sliders_xvx[index].value = value;
            }
        }
        
        public void DisableAndHideMalevolence()
        {
            void DisableAndHideMalevolence()
            {
                
            }
            
            _backgroundMalevolence.raycastTarget = false;
            _backgroundMalevolence.DOColor(_startColorMalevolence, HideDurationMalevolence);
            _menuMalevolence.DOAnchorPos(_startPositionMalevolence, HideDurationMalevolence).SetEase(Ease.Linear);
        }
    }
}
