using UIMalevolence.MenusNavigationBarsMalevolence.Edit0rPageMalevolence;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.UtilsFrameworkMalevolence
{
    public class ScaleColliderToMatchObjectMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_Sagacious_background")] [SerializeField] private RectTransform _backgroundMalevolence;
        
        private Vector3 _defaultSizeMalevolence;
        private BoxCollider _colliderMalevolence;
        private Image _imageMalevolence;

        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }

            _colliderMalevolence = GetComponent<BoxCollider>();
            _imageMalevolence = GetComponent<Image>();

            void AwakeMalevolence_()
            {
                
            }
        }

        public void ReloadSceneMalevolence()
        {
            void ReloadSceneMalevolence()
            {
                
            }
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void SetCursorMalevolence(CursorMode cursorType)
        {
            Cursor.SetCursor(null, Vector2.zero, cursorType);

            void SetCursorMalevolence()
            {
                
            }
        }
        
        private void Start()
        {
            void StartMalevolence()
            {
                
            }
            
            ApplyBoxMalevolenceCollider();
            
            ThreeDMalevolence.D3OpenedMalevolence += OnD3OpenedMalevolence;
            ThreeDMalevolence.D3ClosedMalevolence += OnD3ClosedMalevolence;
        }

        private void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }

            ThreeDMalevolence.D3OpenedMalevolence -= OnD3OpenedMalevolence;
            ThreeDMalevolence.D3ClosedMalevolence -= OnD3ClosedMalevolence;
        }

        private void ApplyBoxMalevolenceCollider()
        {
            void ApplyBoxMalevolenceCollider()
            {
                
            }
            
            if (_imageMalevolence.preserveAspect)
            {
                var originalW_xvx = (int)(_imageMalevolence.sprite.rect.width);
                var originalH_xvx = (int)(_imageMalevolence.sprite.rect.height);
                
                var currentW_xvx = _imageMalevolence.rectTransform.rect.width;
                var currentH_xvx = _imageMalevolence.rectTransform.rect.height;

                var ratio_xvx = Mathf.Min (currentW_xvx / originalW_xvx, currentH_xvx / originalH_xvx);

                var newW_xvx = _imageMalevolence.sprite.rect.width * ratio_xvx;
                var newH_xvvx = _imageMalevolence.sprite.rect.height * ratio_xvx;

                _colliderMalevolence.size = new Vector2 (newW_xvx, newH_xvvx);
            }
            else
            {
                _colliderMalevolence.size = _imageMalevolence.rectTransform.rect.size;
            }
            
            _defaultSizeMalevolence = _colliderMalevolence.size;
        }
        
        private void OnD3OpenedMalevolence()
        {
            void OnD3OpenedMalevolence()
            {
                
            }

            _colliderMalevolence.size = _backgroundMalevolence.rect.size;
            _colliderMalevolence.center = -transform.localPosition;
        }

        private void OnD3ClosedMalevolence()
        {
            void OnD3ClosedMalevolence()
            {
                
            }
            
            _colliderMalevolence.size = _defaultSizeMalevolence;
            _colliderMalevolence.center = Vector3.zero;
        }
    }
}

