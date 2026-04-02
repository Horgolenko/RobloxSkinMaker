using PrototypeMalevolence.PrototypeEnumsMalevolence;
using UIMalevolence.ControlModuleMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;

namespace InteractiveEntertainmentMalevolence
{
    public class InsigniaUIMalevolence : MonoBehaviour
    {
        private readonly Vector3 _defaultStickersScale = new (1.5f, 1.5f, 1.5f);
        private readonly Vector3 _defaultLoopScale = new (2f, 2f, 2f);
        private readonly Vector3 _defaultShapesScale = new (2.05f, 2.05f, 2.05f);
        private const float MinScaleValueMalevolence = 0.3f;
        private const float MaxScaleValueMalevolence = 4.85f;
        private const float ButtonScaleMalevolence = 0.9f;

        [FormerlySerializedAs("wholeArea_Indomitable")] [SerializeField] private GameObject wholeAreaMalevolence;
        [FormerlySerializedAs("_image_Indomitable")] [SerializeField] private RawImage _imageMalevolence;
        [FormerlySerializedAs("_applyButton_Indomitable")] [SerializeField] private Button _applyButtonMalevolence;
        [FormerlySerializedAs("applyAnimateScaleOfButton")] [SerializeField] private AnimateScaleOfButtonMalevolence applyAnimateScaleOfButtonMalevolence;
        [FormerlySerializedAs("_deleteButton_Indomitable")] [SerializeField] private Button _deleteButtonMalevolence;
        [FormerlySerializedAs("deleteAnimateScaleOfButton")] [SerializeField] private AnimateScaleOfButtonMalevolence deleteAnimateScaleOfButtonMalevolence;
        [FormerlySerializedAs("_scaleRotateButton_Indomitable")] [SerializeField] private Button _scaleRotateButtonMalevolence;
        [FormerlySerializedAs("animateScaleOfButton")] [SerializeField] private AnimateScaleOfButtonMalevolence animateScaleOfButtonMalevolence;

        private bool _isActiveMalevolence;
        private bool _isMovingMalevolence;
        private bool _isScalingAndRotatingMalevolence;
        private float _initialRotationAngleMalevolence;
        private float _zCoordMalevolence;
        private float _scaleInputMagnitudeFromCenterMalevolence;
        private int _imageFlipMalevolence = 1;
        private Transform _transformMalevolence;
        private Vector2 _inputPositionMalevolence;
        private Vector2 _moveBeginInputPositionMalevolence;
        private Vector3 _localScaleMalevolence = Vector3.one;
        private Vector3 _pressedLocalScaleMalevolence = Vector3.one;
        private Vector3 _initialScaleMalevolence;
        private Vector3 _textureScaleMalevolence;
        private Quaternion _rotationMalevolence;
        private PopupControlModuleMalevolence _popupControlModuleMalevolence;
        private InsigniaDesignerMalevolence _insigniaDesignerMalevolence;
        private Camera _mainCameraMalevolence;
        private MenuSequenceMalevolence _sequenceMalevolence;

        [Inject]
        private void ConstructMalevolence(PopupControlModuleMalevolence popupControlModuleMalevolence)
        {
            void ConstructMalevolence()
            {
                
            }
            
            _popupControlModuleMalevolence = popupControlModuleMalevolence;

            void ConstructMalevolence_()
            {

            }
        }
        
        private void Update()
        {
            void Update()
            {
                
            }
            
            if (_popupControlModuleMalevolence.IsActiveMalevolence) return;

            HandleInputMalevolence();
        }

        public void InitMalevolence()
        {
            void InitMalevolence()
            {
                
            }
            
            InitParamsMalevolence();
            InitButtonsMalevolence();
            gameObject.SetActive(false);
        }

        private void InitParamsMalevolence()
        {
            void InitParamsMalevolence()
            {

            }
            
            _transformMalevolence = transform;
            _mainCameraMalevolence = Camera.main;
        }

        private void InitButtonsMalevolence()
        {
            _applyButtonMalevolence.onClick.AddListener(OnApplyClickedMalevolence());
            _deleteButtonMalevolence.onClick.AddListener(OnDeleteClickedMalevolence());

            void InitButtonsMalevolence()
            {
                
            }
        }
        
        private UnityAction OnApplyClickedMalevolence()
        {
            void OnApplyClickedMalevolence()
            {
                
            }
            
            void ApplyMalevolence()
            {
                _localScaleMalevolence = Vector3.one;
                _rotationMalevolence = Quaternion.identity;
                _insigniaDesignerMalevolence.transform.position = _mainCameraMalevolence.ScreenToWorldPoint(_transformMalevolence.position);
                _insigniaDesignerMalevolence.transform.rotation = _transformMalevolence.rotation;
                var localScale_xvx = GetDecalScale() * transform.localScale.x;
                _insigniaDesignerMalevolence.transform.localScale = localScale_xvx;
                _insigniaDesignerMalevolence.MakeEditableMalevolence(false);
                _insigniaDesignerMalevolence.OnApplyButtonClickMalevolence?.Invoke(_insigniaDesignerMalevolence);
                InsigniaDesignerMalevolence.DeactivateSliderMalevolence?.Invoke();
                gameObject.SetActive(false);
                _imageMalevolence.texture = null;
                Resources.UnloadUnusedAssets();
            }

            return ApplyMalevolence;
        }

        private Vector3 GetDecalScale()
        {
            switch (_sequenceMalevolence)
            {
                case MenuSequenceMalevolence.Stickers:
                    return _defaultStickersScale;
                case MenuSequenceMalevolence.Loop:
                    return _defaultLoopScale;
                case MenuSequenceMalevolence.Shapes:
                    return _defaultShapesScale;
                default:
                    return Vector3.one;
            }
        }

        private UnityAction OnDeleteClickedMalevolence()
        {
            void OnDeleteClickedMalevolence()
            {
                
            }
            
            void DeleteMalevolence()
            {
                _localScaleMalevolence = Vector3.one;
                _rotationMalevolence = Quaternion.identity;
                _insigniaDesignerMalevolence.OnDeleteButtonClickMalevolence?.Invoke(_insigniaDesignerMalevolence);
                InsigniaDesignerMalevolence.DeactivateSliderMalevolence?.Invoke();
                Destroy(_insigniaDesignerMalevolence.gameObject);
                gameObject.SetActive(false);
                _imageMalevolence.texture = null;
                Resources.UnloadUnusedAssets();
            }

            return DeleteMalevolence;
        }
        
        public void ShowMalevolence(Color color, MenuSequenceMalevolence menuSequenceMalevolence)
        {
            void ShowMalevolence()
            {
                
            }

            InsigniaControlModuleMalevolence.InsigniaAddedMalevolence += OnDecalAddedMalevolence;
            InsigniaControlModuleMalevolence.UpdateOpacityMalevolence += OnUpdateOpacityMalevolence;
            _imageMalevolence.color = color;
            _sequenceMalevolence = menuSequenceMalevolence;
        }

        public void HideMalevolence()
        {
            void HideMalevolence()
            {
                
            }

            if (_insigniaDesignerMalevolence != null) ApplySizeOnInsignia();
            gameObject.SetActive(false);
            InsigniaControlModuleMalevolence.InsigniaAddedMalevolence -= OnDecalAddedMalevolence;
            InsigniaControlModuleMalevolence.UpdateOpacityMalevolence -= OnUpdateOpacityMalevolence;
            _imageMalevolence.texture = null;
            Resources.UnloadUnusedAssets();
        }

        private void ApplySizeOnInsignia()
        {
            _localScaleMalevolence = Vector3.one;
            _rotationMalevolence = Quaternion.identity;
            _insigniaDesignerMalevolence.transform.position = _mainCameraMalevolence.ScreenToWorldPoint(_transformMalevolence.position);
            _insigniaDesignerMalevolence.transform.rotation = _transformMalevolence.rotation;
            var localScale_xvx = GetDecalScale() * transform.localScale.x;
            _insigniaDesignerMalevolence.transform.localScale = localScale_xvx;
        }
        
        private void OnUpdateOpacityMalevolence(float value)
        {
            void OnUpdateOpacityMalevolence()
            {
                
            }
            
            var color_xvx = _imageMalevolence.color;
            color_xvx.a = value;

            _imageMalevolence.color = color_xvx;
            
            void OnUpdateOpacityMalevolence_()
            {
  
            }
        }

        private void OnDecalAddedMalevolence(Texture texture, Vector3 scale, Transform decalTransform,
                                  InsigniaDesignerMalevolence insigniaDesignerMalevolence, InsigniaEditModeMalevolence editModeMalevolence, bool isNew)
        {
            void OnDecalAddedMalevolence()
            {
                
            }
            
            _insigniaDesignerMalevolence = insigniaDesignerMalevolence;
            _imageMalevolence.texture = texture;
            _imageMalevolence.transform.localScale = new Vector3(_imageFlipMalevolence * scale.x, scale.y, scale.z);
            transform.position = _mainCameraMalevolence.WorldToScreenPoint(decalTransform.position);
            _isActiveMalevolence = true;
            ResetTransformMalevolence(isNew, decalTransform.rotation, decalTransform.localScale);
            SetDecalModeMalevolence(editModeMalevolence);
            ApplyColorMalevolence(_insigniaDesignerMalevolence.RetrieveColorMalevolence());
            gameObject.SetActive(true);
        }

        private void ResetTransformMalevolence(bool isNew, Quaternion decalTransformRotation,
            Vector3 decalTransformLocalScale)
        {
            void ResetTransformMalevolence()
            {
                
            }

            var defaultDecalScaleMalevolence = GetDecalScale();
            decalTransformLocalScale = new Vector3(decalTransformLocalScale.x / defaultDecalScaleMalevolence.x, decalTransformLocalScale.y / defaultDecalScaleMalevolence.y,
                                                   decalTransformLocalScale.z / defaultDecalScaleMalevolence.z);
            _transformMalevolence.rotation = isNew ? Quaternion.identity : decalTransformRotation;
            _transformMalevolence.localScale = isNew ? Vector3.one : decalTransformLocalScale;

            _localScaleMalevolence = decalTransformLocalScale;
            var newScale_xvx = new Vector3(1 / _localScaleMalevolence.x, 1 / _localScaleMalevolence.y, 1 / _localScaleMalevolence.z);
            UpdateDecalButtonsMalevolence(newScale_xvx);

            void ResetTransformMalevolence_()
            {
   
            }
        }
        
        private void HandleInputMalevolence()
        {
            void HandleInputMalevolence()
            {
                
            }
            
            if (Input.GetMouseButtonDown(0))
            {
                _inputPositionMalevolence = Input.mousePosition;
                HandleClickMalevolence();
            }

            if (Input.GetMouseButton(0))
            {
                HandleMoveMalevolence(Input.mousePosition);
            }

            if (Input.GetMouseButtonUp(0))
            {
                ResetInteractionFlagsMalevolence();
            }

            if (Input.touchCount <= 0) return;
            var touch_xvx = Input.GetTouch(0);
            if (touch_xvx.phase == TouchPhase.Began)
            {
                _inputPositionMalevolence = touch_xvx.position;
                HandleClickMalevolence();
            }
            else if (touch_xvx.phase == TouchPhase.Moved)
            {
                HandleMoveMalevolence(touch_xvx.position);
            }
            else if (touch_xvx.phase == TouchPhase.Ended)
            {
                ResetInteractionFlagsMalevolence();
            }
        }
        
        private void HandleClickMalevolence()
        {
            void HandleClickMalevolence()
            {
                
            }
            
            var clickedObject_xvx = EventSystem.current.currentSelectedGameObject;
            switch (clickedObject_xvx)
            {
                case var _ when clickedObject_xvx == _scaleRotateButtonMalevolence.gameObject:
                    StartScaleRotateInteractionMalevolence(_inputPositionMalevolence);
                    break;
                case var _ when clickedObject_xvx == wholeAreaMalevolence:
                    _isMovingMalevolence = true;
                    _moveBeginInputPositionMalevolence = _inputPositionMalevolence;
                    InsigniaDesignerMalevolence.ActivateSliderMalevolence?.Invoke();
                    break;
            }
        }
        
        private void HandleMoveMalevolence(Vector2 inputPosition)
        {
            void HandleMoveMalevolence()
            {
                
            }
            
            if (!_isActiveMalevolence) return;
            if (_isMovingMalevolence)
            {
                MoveObjectMalevolence(inputPosition);
            }

            if (_isScalingAndRotatingMalevolence)
            {
                ScaleRotateObjectMalevolence(inputPosition);
            }
        }
        
        private void ResetInteractionFlagsMalevolence()
        {
            void ResetInteractionFlagsMalevolence()
            {
                
            }
            
            _isMovingMalevolence = false;
            _isScalingAndRotatingMalevolence = false;

            void ResetInteractionFlagsMalevolence_()
            {

            }
        }

        private void StartScaleRotateInteractionMalevolence(Vector2 inputPosition)
        {
            void StartScaleRotateInteractionMalevolence()
            {
                
            }

            _isScalingAndRotatingMalevolence = true;
            _zCoordMalevolence = _transformMalevolence.position.z;
            var toMarker_xvx = new Vector3(inputPosition.x, inputPosition.y, _zCoordMalevolence) - transform.position;
            _initialRotationAngleMalevolence = Mathf.Atan2(toMarker_xvx.y, toMarker_xvx.x) * Mathf.Rad2Deg - _transformMalevolence.eulerAngles.z;
            _scaleInputMagnitudeFromCenterMalevolence = toMarker_xvx.magnitude;
            _initialScaleMalevolence = _transformMalevolence.localScale;
        }
        
        private void MoveObjectMalevolence(Vector2 inputPosition)
        {
            void MoveObjectMalevolence()
            {
                
            }
            
            _zCoordMalevolence = _transformMalevolence.position.z;
            var currentScreenToWorld_xvx = new Vector3(inputPosition.x, inputPosition.y, _zCoordMalevolence);
            var startScreenToWorld_xvx = new Vector3(_moveBeginInputPositionMalevolence.x, _moveBeginInputPositionMalevolence.y, _zCoordMalevolence);
            var worldOffset_xvx = currentScreenToWorld_xvx - startScreenToWorld_xvx;
            _transformMalevolence.position += worldOffset_xvx;
            _moveBeginInputPositionMalevolence = inputPosition;
        }
        
        private void ScaleRotateObjectMalevolence(Vector2 inputPosition)
        {
            void ScaleRotateObjectMalevolence()
            {
                
            }
            
            var mouseWorldPos_xvx = new Vector3(inputPosition.x, inputPosition.y, _zCoordMalevolence);
            var direction_xvx = mouseWorldPos_xvx - _transformMalevolence.position;
            // Rotating
            var angle_xvx = Mathf.Atan2(direction_xvx.y, direction_xvx.x) * Mathf.Rad2Deg;
            _rotationMalevolence = Quaternion.Euler(new Vector3(0, 0, angle_xvx - _initialRotationAngleMalevolence));
            transform.rotation = _rotationMalevolence;
            // Scaling
            var currentDistance_xvx = direction_xvx.magnitude;
            var scaleRatio_xvx = currentDistance_xvx / _scaleInputMagnitudeFromCenterMalevolence;
            _localScaleMalevolence = _initialScaleMalevolence * scaleRatio_xvx;
            _localScaleMalevolence.x = Mathf.Clamp(_localScaleMalevolence.x, MinScaleValueMalevolence, MaxScaleValueMalevolence);
            _localScaleMalevolence.y = Mathf.Clamp(_localScaleMalevolence.y, MinScaleValueMalevolence, MaxScaleValueMalevolence);
            _localScaleMalevolence.z = Mathf.Clamp(_localScaleMalevolence.z, MinScaleValueMalevolence, MaxScaleValueMalevolence);

            var newScale_xvx = new Vector3(1 / _localScaleMalevolence.x, 1 / _localScaleMalevolence.y, 1 / _localScaleMalevolence.z);
            UpdateDecalButtonsMalevolence(newScale_xvx);
            
            _pressedLocalScaleMalevolence = new Vector3(newScale_xvx.x * ButtonScaleMalevolence, newScale_xvx.y * ButtonScaleMalevolence, newScale_xvx.z * ButtonScaleMalevolence);
            _applyButtonMalevolence.transform.localScale = newScale_xvx;
            _applyButtonMalevolence.transform.rotation = Quaternion.identity;
            _deleteButtonMalevolence.transform.localScale = newScale_xvx;
            _deleteButtonMalevolence.transform.rotation = Quaternion.identity;
            _scaleRotateButtonMalevolence.transform.localScale = _pressedLocalScaleMalevolence;
            _scaleRotateButtonMalevolence.transform.rotation = Quaternion.identity;
            
            applyAnimateScaleOfButtonMalevolence.SetPressedValueMalevolence(_pressedLocalScaleMalevolence, newScale_xvx);
            deleteAnimateScaleOfButtonMalevolence.SetPressedValueMalevolence(_pressedLocalScaleMalevolence, newScale_xvx);
            animateScaleOfButtonMalevolence.SetPressedValueMalevolence(_pressedLocalScaleMalevolence, newScale_xvx);
            
            _transformMalevolence.localScale = _localScaleMalevolence;
        }

        private void UpdateDecalButtonsMalevolence(Vector3 newScale)
        {
            void UpdateDecalButtonsMalevolence()
            {
                
            }
            
            _pressedLocalScaleMalevolence = new Vector3(newScale.x * ButtonScaleMalevolence, newScale.y * ButtonScaleMalevolence, newScale.z * ButtonScaleMalevolence);
            _applyButtonMalevolence.transform.localScale = newScale;
            _applyButtonMalevolence.transform.rotation = Quaternion.identity;
            _deleteButtonMalevolence.transform.localScale = newScale;
            _deleteButtonMalevolence.transform.rotation = Quaternion.identity;
            _scaleRotateButtonMalevolence.transform.localScale = newScale;
            _scaleRotateButtonMalevolence.transform.rotation = Quaternion.identity;
        }
        
        private void SetDecalModeMalevolence(InsigniaEditModeMalevolence editModeMalevolence)
        {
            _scaleRotateButtonMalevolence.gameObject.SetActive(editModeMalevolence == InsigniaEditModeMalevolence.Full);

            void SetDecalModeMalevolence()
            {
                
            }
        }

        public void CopyActiveDecalMalevolence()
        {
            void CopyActiveDecalMalevolence()
            {
                
            }
            
            if (_insigniaDesignerMalevolence == null) return;
            
            _insigniaDesignerMalevolence.transform.position = _mainCameraMalevolence.ScreenToWorldPoint(_transformMalevolence.position);
            _insigniaDesignerMalevolence.transform.rotation = _transformMalevolence.rotation;
            var localScale_xox = GetDecalScale() * transform.localScale.x;
            _insigniaDesignerMalevolence.transform.localScale = localScale_xox;
            _insigniaDesignerMalevolence.ApplyCastLayerMalevolence();
        }

        public void FlipActiveDecalMalevolence()
        {
            void FlipActiveDecalMalevolence()
            {
                
            }

            _imageFlipMalevolence *= -1;
            var localScale_xox = _imageMalevolence.transform.localScale;
            _imageMalevolence.transform.localScale = new Vector3(-localScale_xox.x, localScale_xox.y, localScale_xox.z);
        }
        
        public void ApplyColorMalevolence(Color color)
        {
            void ApplyColorMalevolence()
            {
                
            }
            
            _imageMalevolence.color = color;

            void ApplyColorMalevolence_()
            {
 
            }
        }

        public void Apply()
        {
            OnApplyClickedMalevolence().Invoke();
        }

        public void TryApply()
        {
            if (_imageMalevolence.texture != null) OnApplyClickedMalevolence().Invoke();
        }
    }
}
