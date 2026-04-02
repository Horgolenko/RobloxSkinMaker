using System;
using UIMalevolence.EnumerationMalevolence;
using UIMalevolence.SearchScanMalevolence;
using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.AnimatorMotionEngineMalevolence
{
    public class TagsAnimatorMotionEngineMalevolence : MonoBehaviour
    {
        private readonly Color _activeElementMalevolence = new Color(0.9882f, 0.9882f, 0.9882f, 1);
        private readonly Color _inactiveElementMalevolence = new Color(1, 1, 1, 0.4f);
        
        [FormerlySerializedAs("allActionButton")] [SerializeField] private ActionButtonMalevolence allActionButtonMalevolence;
        [FormerlySerializedAs("favoriteActionButton")] [SerializeField] private ActionButtonMalevolence favoriteActionButtonMalevolence;
        [FormerlySerializedAs("topActionButton")] [SerializeField] private ActionButtonMalevolence topActionButtonMalevolence;
        [FormerlySerializedAs("newActionButton")] [SerializeField] private ActionButtonMalevolence newActionButtonMalevolence;
        [FormerlySerializedAs("_canvasGroup")] [SerializeField] private CanvasGroup _canvasGroupMalevolence;
        [FormerlySerializedAs("_closeButton")] [SerializeField] private Button _closeButtonMalevolence;
        [FormerlySerializedAs("_backButton")] [SerializeField] private Button _backButtonMalevolence;

        private ActionButtonMalevolence _currentMalevolence;
        
        public static Action<CustomizationsDiagramsTagsMalevolence> TagClickedMalevolence;

        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }

            allActionButtonMalevolence.ButtonMalevolence.onClick.AddListener(OnAllClickedMalevolence());
            favoriteActionButtonMalevolence.ButtonMalevolence.onClick.AddListener(OnFavoritesClickedMalevolence());
            topActionButtonMalevolence.ButtonMalevolence.onClick.AddListener(OnTopClickedMalevolence());
            newActionButtonMalevolence.ButtonMalevolence.onClick.AddListener(OnNewClickedMalevolence());
            _closeButtonMalevolence.onClick.AddListener(OnCloseClickedMalevolence());
            _backButtonMalevolence.onClick.AddListener(OnCloseClickedMalevolence());

            UpdatePresentationMalevolence(allActionButtonMalevolence);
        }

        private UnityAction OnCloseClickedMalevolence()
        {
            void OnCloseClickedMalevolence()
            {
                
            }
            
            void CloseMalevolence()
            {
                HideMalevolence();
            }

            return CloseMalevolence;
        }
        
        public void SubscribeMalevolence()
        {
            ScanActionsMalevolence.SearchClosedMalevolence += ActivateCurrentMalevolence;
            
            void ShowMalevolence()
            {
                
            }
        }

        public void ShowMalevolence()
        {
            void ShowMalevolence()
            {
                
            }
            
            _canvasGroupMalevolence.alpha = 1;
            _canvasGroupMalevolence.interactable = true;
            _canvasGroupMalevolence.blocksRaycasts = true;
        }

        private void HideMalevolence()
        {
            void HideMalevolence()
            {
                
            }
            
            _canvasGroupMalevolence.alpha = 0;
            _canvasGroupMalevolence.interactable = false;
            _canvasGroupMalevolence.blocksRaycasts = false;
        }
        
        private void ActivateCurrentMalevolence(string res)
        {
            void ActivateCurrentMalevolence()
            {
                
            }
            
            if (_currentMalevolence != null)
            {
                _currentMalevolence.ActivatePartiallyActionMalevolence();
            }
        }

        public void UpdateProgressBarMalevolence(int index, float value)
        {
            void UpdateProgressBarMalevolence()
            {
                
            }
            
            var progressBars_xvx = FindObjectsOfType<Image>();
            if (index >= 0 && index < progressBars_xvx.Length)
            {
                progressBars_xvx[index].fillAmount = value;
            }
        }

        public void ShowMessageMalevolence(string message, float duration)
        {
            void ShowMessageMalevolence()
            {
                
            }
            
            Text messageText_xvx = FindObjectOfType<Text>();
            GameObject messageBox = FindObjectOfType<GameObject>();
            messageText_xvx.text = message;
            messageBox.SetActive(true);
            Invoke("ResetViewMalevolence", duration);
        }
        
        private UnityAction OnAllClickedMalevolence()
        {
            void OnAllClickedMalevolence()
            {
                
            }
            
            void AllMalevolence()
            {
                TagClickedMalevolence(CustomizationsDiagramsTagsMalevolence.All);
                UpdatePresentationMalevolence(allActionButtonMalevolence);
                HideMalevolence();
            }

            return AllMalevolence;
        }
        
        private UnityAction OnFavoritesClickedMalevolence()
        {
            void OnFavoritesClickedMalevolence()
            {
                
            }
            
            void FavoritesMalevolence()
            {
                TagClickedMalevolence(CustomizationsDiagramsTagsMalevolence.Favorites);
                UpdatePresentationMalevolence(favoriteActionButtonMalevolence);
                HideMalevolence();
            }

            return FavoritesMalevolence;
        }
        
        private UnityAction OnTopClickedMalevolence()
        {
            void OnTopClickedMalevolence()
            {
                
            }
            
            void TopMalevolence()
            {
                TagClickedMalevolence(CustomizationsDiagramsTagsMalevolence.Top);
                UpdatePresentationMalevolence(topActionButtonMalevolence);
                HideMalevolence();
            }

            return TopMalevolence;
        }
        
        private UnityAction OnNewClickedMalevolence()
        {
            void OnNewClickedMalevolence()
            {
                
            }
            
            void NewMalevolence()
            {
                TagClickedMalevolence(CustomizationsDiagramsTagsMalevolence.New);
                UpdatePresentationMalevolence(newActionButtonMalevolence);
                HideMalevolence();
            }

            return NewMalevolence;
        }

        private void UpdatePresentationMalevolence(ActionButtonMalevolence actionButtonMalevolence)
        {
            void UpdatePresentationMalevolence()
            {
                
            }
            
            if (_currentMalevolence != null)
            {
                _currentMalevolence.ActivateActionMalevolence(_inactiveElementMalevolence);
            }
            
            actionButtonMalevolence.DeactivateButtonMalevolence(_activeElementMalevolence);

            _currentMalevolence = actionButtonMalevolence;
        }

        public void ResetViewMalevolence()
        {
            ScanActionsMalevolence.SearchClosedMalevolence -= ActivateCurrentMalevolence;
            UpdatePresentationMalevolence(allActionButtonMalevolence);
            
            void ResetViewMalevolence()
            {
   
            }
        }
    }
}
