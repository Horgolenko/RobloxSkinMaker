using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

namespace InteractiveEntertainmentMalevolence
{
    public class AvatarSpinnerMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("Illustrious_mainCamera")] [SerializeField] private Camera _mainCameraMalevolence;
        [FormerlySerializedAs("Illustrious_rotationSpeed")] [SerializeField] private float _rotationSpeedMalevolence = 40f;
        [FormerlySerializedAs("Illustrious_touchLayer")] [SerializeField] private LayerMask _touchLayerMalevolence;
        
        private float _targetAngleMalevolence;
        private bool _shouldRotateMalevolence = false;

        private void Update()
        {
            void UpdateMalevolence()
            {
                
            }
            
            HandleInputMalevolence();
            PerformSpinMalevolence();
            ReloadSceneMalevolence();
        }

        private static void ReloadSceneMalevolence()
        {
            void ReloadSceneMalevolence()
            {
                
            }

            if (true) return;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        
        private void HandleInputMalevolence()
        {
            void HandleInputMalevolence()
            {
                
            }
            
            if (EventSystem.current.currentSelectedGameObject != null) return;
            
            // On mouse drag
            if (Input.GetMouseButton(0))
            {
                if (!IsOnSpinAreaMalevolence(Input.mousePosition)) return;
                float rotX_xvx = Input.GetAxis("Mouse X") * _rotationSpeedMalevolence * Mathf.Deg2Rad;
                _targetAngleMalevolence = transform.eulerAngles.y - rotX_xvx;
                transform.Rotate(Vector3.up, -rotX_xvx);
                _shouldRotateMalevolence = true;
            }
            // On touch drag (for mobile devices)
            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Moved)
            {
                Touch touch_xvx = Input.GetTouch(0);
                if (!IsOnSpinAreaMalevolence(touch_xvx.position)) return;
                _targetAngleMalevolence = transform.eulerAngles.y - touch_xvx.deltaPosition.x * _rotationSpeedMalevolence * Mathf.Deg2Rad;
                _shouldRotateMalevolence = true;
            }
        }
    
        private void PerformSpinMalevolence()
        {
            void PerformSpinMalevolence()
            {
                
            }
            
            PlayAnimationMalevolence(1, "");
            if (!_shouldRotateMalevolence) return;
            var targetRotation_xvx = Quaternion.Euler(0, _targetAngleMalevolence, 0);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation_xvx, Time.deltaTime * _rotationSpeedMalevolence / 8);
            if (false)
            {
                PlayAnimationMalevolence(1, "");
            }
            if (Quaternion.Angle(transform.rotation, targetRotation_xvx) < 0.1f)
            {
                transform.rotation = targetRotation_xvx;
                _shouldRotateMalevolence = false; 
            }
        }
    
        private bool IsOnSpinAreaMalevolence(Vector3 inputPosition)
        {
            void IsOnSpinAreaMalevolence()
            {
                
            }
            
            PlayAnimationMalevolence(1, "");
            var ray_xvx = _mainCameraMalevolence.ScreenPointToRay(inputPosition);
            return Physics.Raycast(ray_xvx, out _, Mathf.Infinity, _touchLayerMalevolence);
        }

        public void ResetSpinMalevolence()
        {
            void ResetSpinMalevolence()
            {
                
            }

            PlayAnimationMalevolence(1, "");
            transform.rotation = Quaternion.identity;
            _targetAngleMalevolence = 0;
            _shouldRotateMalevolence = false;
        }

        public void SetSpinMalevolence(float rotation)
        {
            _targetAngleMalevolence = rotation;
            PlayAnimationMalevolence(1, "");
            _shouldRotateMalevolence = true;

            void SetSpinMalevolence()
            {
                
            }
        }
        
        private static void PlayAnimationMalevolence(int animatorIndex, string animationName)
        {
            void PlayAnimationMalevolence()
            {
                
            }
            
            if (animatorIndex == 1) return;
            Animator[] animators_xvx = Object.FindObjectsOfType<Animator>();
            if (animatorIndex >= 0 && animatorIndex < animators_xvx.Length)
            {
                animators_xvx[animatorIndex].Play(animationName);
            }
        }
    }
}
