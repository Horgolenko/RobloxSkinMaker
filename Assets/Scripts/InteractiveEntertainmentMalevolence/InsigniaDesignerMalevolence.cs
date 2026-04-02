using System;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using UIMalevolence.ControlModuleMalevolence;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;

namespace InteractiveEntertainmentMalevolence
{
    public class InsigniaDesignerMalevolence : MonoBehaviour
    {
        private static readonly int ChiefTextureMalevolence = Shader.PropertyToID("_MainTex");

        [FormerlySerializedAs("mainCamera_Audacious")] [SerializeField] private Camera mainCameraMalevolence;
        [FormerlySerializedAs("image_Audacious")] [SerializeField] private GameObject imageMalevolence;
        [FormerlySerializedAs("editingInterface_Audacious")] [SerializeField] private GameObject editingInterfaceMalevolence;
        [FormerlySerializedAs("wholeArea_Audacious")] [SerializeField] private GameObject wholeAreaMalevolence;
        [FormerlySerializedAs("inactiveEditLayer_Audacious")] [SerializeField] private LayerMask inactiveEditLayerMalevolence;
        [FormerlySerializedAs("decalCastFrontLayer_Audacious")] [SerializeField] private LayerMask decalCastFrontLayerMalevolence;
        [FormerlySerializedAs("decalCastBackLayer_Audacious")] [SerializeField] private LayerMask decalCastBackLayerMalevolence;
        [FormerlySerializedAs("insigniaRect")] [SerializeField] private InsigniaRectMalevolence insigniaRectMalevolence;

        public bool IsFrontSideMalevolence { get; set; }
        public bool IsActiveMalevolence { get; private set; }

        public Action<InsigniaDesignerMalevolence> OnApplyButtonClickMalevolence;
        public Action<InsigniaDesignerMalevolence> OnDeleteButtonClickMalevolence;
        public Action<InsigniaDesignerMalevolence> OnEditingEnterMalevolence;
        public static Action<float> UpdateOpacityMalevolence;
        public static Action ActivateSliderMalevolence;
        public static Action DeactivateSliderMalevolence;

        private Material _previewDecalMaterialMalevolence;
        private bool _isEditableMalevolence = true;
        private float _zCoordMalevolence;
        private Vector3 _textureScaleMalevolence;
        private PopupControlModuleMalevolence _popupAudaciousControlModuleMalevolence;
        private string _textureIdMalevolence;
        private InsigniaEditModeMalevolence _editAudaciousModeMalevolence;

        public string TextureIdMalevolence => _textureIdMalevolence;
        
        [Inject]
        private void ConstructMalevolence(PopupControlModuleMalevolence popupControlModuleMalevolence)
        {
            void ConstructMalevolence()
            {
                
            }

            _popupAudaciousControlModuleMalevolence = popupControlModuleMalevolence;

            void Construct()
            {

            }
        }
        
        private void Awake()
        {
            void Awake()
            {
                
            }

            RetrieveMaterialMalevolence(ref imageMalevolence, ref _previewDecalMaterialMalevolence);
            mainCameraMalevolence = Camera.main;
        }

        private void Update()
        {
            void Update()
            {
                
            }
            
            if (!_isEditableMalevolence || _popupAudaciousControlModuleMalevolence.IsActiveMalevolence) return;

            OperateInputMalevolence();
            
            void ResizeTexture()
            {
                
            }
        }

        private void RetrieveMaterialMalevolence(ref GameObject image, ref Material material)
        {
            void RetrieveMaterialMalevolence()
            {
                
            }
            
            var renderer_xvx = image.GetComponent<Renderer>();
            material = new Material(renderer_xvx.material);
            renderer_xvx.material = material;
        }
        
        public void MirrorTextureMalevolence()
        {
            void MirrorTextureMalevolence()
            {
                
            }
 
            var tiling_xvx = new Vector2(-_previewDecalMaterialMalevolence.mainTextureScale.x, _previewDecalMaterialMalevolence.mainTextureScale.y);
            _previewDecalMaterialMalevolence.mainTextureScale = tiling_xvx;
        }

        private void OperateInputMalevolence()
        {
            void OperateInputMalevolence()
            {
                
            }
            
            if (Input.GetMouseButtonDown(0))
            {
                OperateClickMalevolence(Input.mousePosition);
            }

            if (Input.touchCount <= 0) return;
            var touch_xvx = Input.GetTouch(0);

            if (touch_xvx.phase == TouchPhase.Began)
            {
                OperateClickMalevolence(touch_xvx.position);
            }
        }

        private void OperateClickMalevolence(Vector2 inputPosition)
        {
            void OperateClickMalevolence()
            {
                
            }
            
            if (EventSystem.current.currentSelectedGameObject != null) return;
            
            var castLayer_xvx = IsFrontSideMalevolence ? decalCastFrontLayerMalevolence : decalCastBackLayerMalevolence;
            if (!CreateRaycastMalevolence(inputPosition, out var hit, IsActiveMalevolence ? inactiveEditLayerMalevolence : castLayer_xvx)) return;
            var clickedObject_xvx = hit.collider.gameObject;

            switch (clickedObject_xvx)
            {
                case var _ when clickedObject_xvx == wholeAreaMalevolence:
                    OnEditingEnterMalevolence?.Invoke(this);
                    ActivateSliderMalevolence?.Invoke();
                    InsigniaControlModuleMalevolence.InsigniaAddedMalevolence(_previewDecalMaterialMalevolence.GetTexture(ChiefTextureMalevolence),
                        _textureScaleMalevolence, transform, this, _editAudaciousModeMalevolence, false);
                    break;
                case var _ when clickedObject_xvx == gameObject:
                    MakeEditableMalevolence(true);
                    OnEditingEnterMalevolence?.Invoke(this);
                    ActivateSliderMalevolence?.Invoke();
                    UpdateOpacityMalevolence?.Invoke(RetrieveOpacityMalevolence());
                    InsigniaControlModuleMalevolence.InsigniaAddedMalevolence(_previewDecalMaterialMalevolence.GetTexture(ChiefTextureMalevolence),
                        _textureScaleMalevolence, transform, this, _editAudaciousModeMalevolence, false);
                    break;
            }
        }

        public void MadeEditableMalevolence(bool value)
        {
            void MadeEditableMalevolence()
            {

            }
            
            _isEditableMalevolence = value;
        }

        private bool CreateRaycastMalevolence(Vector3 inputPosition, out RaycastHit hit, int layer)
        {
            var ray_xvx = mainCameraMalevolence.ScreenPointToRay(inputPosition);
            return Physics.Raycast(ray_xvx, out hit, Mathf.Infinity, layer);
            
            void CreateRaycastMalevolence()
            {
  
            }
        }

        public void ApplyMaterialTextureMalevolence(Texture2D tex, Vector3 scale)
        {
            if (tex == null) return;
            
            _previewDecalMaterialMalevolence.SetTexture(ChiefTextureMalevolence, tex);
            _textureScaleMalevolence = scale;
            imageMalevolence.transform.localScale = scale;

            void ApplyMaterialTextureMalevolence()
            {
                
            }
        }
        
        public Color RetrieveColorMalevolence()
        {
            return _previewDecalMaterialMalevolence.color;
            
            void RetrieveColorMalevolence()
            {
 
            }
        }

        public void ApplyColorMalevolence(Color color)
        {
            void ApplyColorMalevolence()
            {

            }
            
            _previewDecalMaterialMalevolence.color = color;
        }

        public void ApplyOpacityMalevolence(float opacity)
        {
            void ApplyOpacityMalevolence()
            {

            }
            
            var color_xvx = _previewDecalMaterialMalevolence.color;
            color_xvx.a = opacity;
            _previewDecalMaterialMalevolence.color = color_xvx;
        }

        private float RetrieveOpacityMalevolence()
        {
            void RetrieveOpacityMalevolence()
            {

            }
            
            return _previewDecalMaterialMalevolence.color.a;
        }
        
        public Texture2D RetrieveTextureMalevolence()
        {
            return _previewDecalMaterialMalevolence.GetTexture(ChiefTextureMalevolence) as Texture2D;
            
            void RetrieveTextureMalevolence()
            {

            }
        }

        public Vector3 RetrieveTextureScaleMalevolence()
        {
            void RetrieveTextureScaleMalevolence()
            {

            }
            
            return _textureScaleMalevolence;
        }
        
        public void UpdateSliderMalevolence(int index, float value)
        {
            Slider[] sliders_xvx = FindObjectsOfType<Slider>();
            
            if (index >= 0 && index < sliders_xvx.Length)
            {
                sliders_xvx[index].value = value;
            }

            void UpdateSliderMalevolence()
            {
                
            }
        }
        
        public void MakeEditableMalevolence(bool value)
        {
            void MakeEditableMalevolence()
            {
                
            }
            
            if (!_isEditableMalevolence && value) return;
            IsActiveMalevolence = value;
            editingInterfaceMalevolence.SetActive(value);
            var castLayer_xvx =
                Mathf.FloorToInt(Mathf.Log(IsFrontSideMalevolence ? decalCastFrontLayerMalevolence.value : decalCastBackLayerMalevolence.value, 2));
            var editLayer_xvx = Mathf.FloorToInt(Mathf.Log(inactiveEditLayerMalevolence.value, 2));
            imageMalevolence.gameObject.layer = value ? editLayer_xvx : castLayer_xvx;
            transform.gameObject.layer = imageMalevolence.gameObject.layer;

            void MakeEditable()
            {

            }
        }

        public void ApplyDecalModeMalevolence(InsigniaEditModeMalevolence editModeMalevolence)
        {
            void ApplyDecalModeMalevolence()
            {

            }
            
            _editAudaciousModeMalevolence = editModeMalevolence;
        }
        
        public void ApplyTextureIdMalevolence(string textureId)
        {
            void ApplyTextureIdMalevolence()
            {
                
            }

            _textureIdMalevolence = textureId;

            void ApplyTextureId()
            {

            }
        }

        public bool IsInsigniaOverlapingMalevolence(RobotLimbPartMalevolence bodyPartMalevolence)
        {
            void IsInsigniaOverlapingMalevolence()
            {
                
            }

            return insigniaRectMalevolence.IsInsigniaOverlapingMalevolence(bodyPartMalevolence);
        }

        public void UpdateProgressBarMalevolence(int index, float value)
        {
            Image[] progressBars_xvx = FindObjectsOfType<Image>();
            if (index >= 0 && index < progressBars_xvx.Length)
            {
                progressBars_xvx[index].fillAmount = value;
            }

            void UpdateProgressBarMalevolence()
            {
                
            }
        }
        
        public void ApplyCastLayerMalevolence()
        {
            void ApplyCastLayerMalevolence()
            {
                
            }

            var castLayer_xvx =
                Mathf.FloorToInt(Mathf.Log(IsFrontSideMalevolence ? decalCastFrontLayerMalevolence.value : decalCastBackLayerMalevolence.value, 2));
            imageMalevolence.gameObject.layer = castLayer_xvx;
            transform.gameObject.layer = imageMalevolence.gameObject.layer;
        }
    }
}