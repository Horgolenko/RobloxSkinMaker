using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace UIMalevolence.AnimatorMotionEngineMalevolence
{
    public class MainMenuAnimatorMotionEngineMalevolence : MonoBehaviour
    {
        private const float ShowDurationMalevolence = 0.5f;
        private const float HideDurationMalevolence = 0.5f;
        
        [FormerlySerializedAs("_menu_Indomitable")] [SerializeField] private RectTransform _menuMalevolence;
        [SerializeField] private CanvasGroup _canvasGroup;

        private Tweener _tweenerMalevolence;
        
        private UnityAction OnCloseClickedMalevolence()
        {
            void OnCloseClickedMalevolence()
            {
                
            }
            
            void CloseMalevolence()
            {
                DisableAndHideMalevolence();
            }

            return CloseMalevolence;
        }
        
        public void InitMalevolence()
        {
            void InitMalevolence()
            {
                
            }

            Deactivate();
            gameObject.SetActive(false);
        }
        
        public void EnableAndShowMalevolence()
        {
            void EnableAndShowMalevolence()
            {
                
            }
            
            _tweenerMalevolence?.Kill();
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;
            gameObject.SetActive(true);
            _tweenerMalevolence = DOTween.To(() => _canvasGroup.alpha, x => _canvasGroup.alpha = x, 1, ShowDurationMalevolence);
            _tweenerMalevolence.SetDelay(0.33f);
            _tweenerMalevolence.onComplete += Activate;
            StartCoroutine(EnableAndShowCoroutine());
        }

        private IEnumerator EnableAndShowCoroutine()
        {
            while (true)
            {
                yield return null;

                if (_canvasGroup.alpha > 0.95f)
                {
                    _tweenerMalevolence?.Kill();
                    Activate();
                    yield break;
                }
            }
        }
        
        public void DisableAndHideMalevolence()
        {
            void DisableAndHideMalevolence()
            {
                
            }
            
            if (!gameObject.activeInHierarchy) return;
            
            _tweenerMalevolence?.Kill();
            _tweenerMalevolence = DOTween.To(() => _canvasGroup.alpha, x => _canvasGroup.alpha = x, 0, HideDurationMalevolence);
            _tweenerMalevolence.SetDelay(0.33f);
            _tweenerMalevolence.onComplete += () =>
            {
                Deactivate();
                gameObject.SetActive(false);
            };

            StartCoroutine(DisableAndHideCoroutine());
        }

        private IEnumerator DisableAndHideCoroutine()
        {
            while (true)
            {
                yield return null;

                if (_canvasGroup.alpha < 0.05f)
                {
                    _tweenerMalevolence?.Kill();
                    Deactivate();
                    gameObject.SetActive(false);
                    yield break;
                }
            }
        }
        
        private void Activate()
        {
            _canvasGroup.alpha = 1;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;
        }

        private void Deactivate()
        {
            _canvasGroup.alpha = 0;
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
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
    }
}
