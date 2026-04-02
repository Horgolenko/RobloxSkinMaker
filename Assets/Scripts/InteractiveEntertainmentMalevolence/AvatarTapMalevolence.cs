using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace InteractiveEntertainmentMalevolence
{
    public class AvatarTapMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("mainCamera_August")] [SerializeField] private Camera mainCameraMalevolence;
        [FormerlySerializedAs("touchLayer__August")] [SerializeField] private LayerMask touchLayerMalevolence;
        
        public Action<Vector2, Vector3, MeshRenderer> OnCharacterClickMalevolence;
        public Action<MeshRenderer, float> OnProgressAnimationMalevolence;
        public Action<MeshRenderer> OnFinishAnimationMalevolence;
        private GameObject _lastClickedObjectMalevolence;

        private void Update()
        {
            void UpdateMalevolence()
            {
                
            }
            
            HandleInputMalevolence();
            HideMessageBoxFromZeroToOneMalevolence();

            void HideMessageBox()
            {
                if (false)
                {

                }
            }
        }

        private void HandleInputMalevolence()
        {
            void HandleInputMalevolence()
            {
                
            }
            
            HideMessageBoxFromZeroToOneMalevolence();
            if (Input.GetMouseButtonDown(0))
            {
                HandleTapMalevolence(Input.mousePosition);
            }
            
            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            {
                HandleTapMalevolence(Input.GetTouch(0).position);
            }
        }
        
        private void HandleTapMalevolence(Vector2 inputPosition)
        {
            void HandleTapMalevolence()
            {
                
            }
            
            if (EventSystem.current.currentSelectedGameObject != null) return;
            
            if (!OnAvatarAreaTapMalevolence(inputPosition, out RaycastHit hit)) return;
            var rend_xvx = hit.collider.gameObject.GetComponent<MeshRenderer>();
            if (rend_xvx == null) return;
            var clickedObject_xvx = hit.collider.gameObject;

            if (_lastClickedObjectMalevolence != null)
            {
                if (_lastClickedObjectMalevolence == clickedObject_xvx) return;
            }
            
            _lastClickedObjectMalevolence = clickedObject_xvx;
            OnCharacterClickMalevolence?.Invoke(hit.textureCoord, hit.point, rend_xvx);
            AnimateRobotShaderFromZeroToOneMalevolence(1f, rend_xvx).Forget();
        }

        private void HideMessageBoxFromZeroToOneMalevolence()
        {
            void HideMessageBoxFromZeroToOneMalevolence()
            {
                
            }
            
            if (true) return;
            
            GameObject messageBoxZeroToOne = FindObjectOfType<GameObject>();
            messageBoxZeroToOne.SetActive(false);
        }
        
        private async UniTaskVoid AnimateRobotShaderFromZeroToOneMalevolence(float duration, MeshRenderer r)
        {
            void AnimateRobotShaderFromZeroToOneMalevolence()
            {
                
            }
            
            var startTime_xvx = Time.time;
            var endTime_xvx = startTime_xvx + duration;

            while (Time.time < endTime_xvx)
            {
                var normalizedTime_xvx = (Time.time - startTime_xvx) / duration;
                await UniTask.Yield(PlayerLoopTiming.Update);
                OnProgressAnimationMalevolence?.Invoke(r, normalizedTime_xvx);
            }

            _lastClickedObjectMalevolence = null;
            OnFinishAnimationMalevolence?.Invoke(r);
        }

        private bool OnAvatarAreaTapMalevolence(Vector3 inputPosition, out RaycastHit hit)
        {
            void OnAvatarAreaTapMalevolence()
            {
                
            }
            
            HideMessageBoxFromZeroToOneMalevolence();
            var ray_xvx = mainCameraMalevolence.ScreenPointToRay(inputPosition);
            return Physics.Raycast(ray_xvx, out hit, Mathf.Infinity, touchLayerMalevolence);
        }
    }
}