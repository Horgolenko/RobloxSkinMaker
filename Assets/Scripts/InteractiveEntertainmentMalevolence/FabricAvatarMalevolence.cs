using System;
using System.Collections.Generic;
using DataHandlingUnitsMalevolence;
using JetBrains.Annotations;
using PrototypeMalevolence;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using ValidationConfirmersMalevolence;

namespace InteractiveEntertainmentMalevolence
{
    public class FabricAvatarMalevolence : MonoBehaviour
    {
        private const int WorldFillAnimationMaxMalevolence = 6;
        
        private static readonly int DestinationTextureMalevolence = Shader.PropertyToID("_Destination");
        private static readonly int MaskTextureMalevolence = Shader.PropertyToID("_Mask");
        private static readonly int ClothTextureMalevolence = Shader.PropertyToID("_Cloth");
        private static readonly int DecalsTextureMalevolence = Shader.PropertyToID("_Decals");
        
        private static readonly int AnimationProgressMalevolence = Shader.PropertyToID("_AnimationProgress");
        private static readonly int DestinationAlphaMalevolence = Shader.PropertyToID("_DestinationAlpha");
        private static readonly int MaskAlphaMalevolence = Shader.PropertyToID("_MaskOpacity");
        private static readonly int ClickPointMalevolence = Shader.PropertyToID("_ClickPoint");
        private static readonly int ClickWorldPositionMalevolence = Shader.PropertyToID("_ClickWorldPosition");

        [FormerlySerializedAs("defaultMunificent_Texture")] [SerializeField] private Texture2D defaultTextureMalevolence;
        [FormerlySerializedAs("Erudite_Body")] [SerializeField] private GameObject BodyMalevolence;
        [FormerlySerializedAs("L_Erudite_Hand")] [SerializeField] private GameObject L_HandMalevolence;
        [FormerlySerializedAs("R_Erudite_Hand")] [SerializeField] private GameObject R_HandMalevolence;
        [FormerlySerializedAs("L_Erudite_Leg")] [SerializeField] private GameObject L_LegMalevolence;
        [FormerlySerializedAs("R_Erudite_Leg")] [SerializeField] private GameObject R_LegMalevolence;

        private bool _isTextureAppliedMalevolence;
        private float _textureOpacityMalevolence = 1f;
        
        private Material _bodyMaterialMalevolence;
        private Material _lHandMaterialMalevolence;
        private Material _rHandMaterialMalevolence;
        private Material _lLegMaterialMalevolence;
        private Material _rLegMaterialMalevolence;
        
        private Texture2D _maskTextureMalevolence;
        private Texture2D _drawingTextureSampleMalevolence;
        private Texture2D _maskDrawingTextureSampleMalevolence;
        private Texture2D _destinationTextureMalevolence;
        private Texture2D _insigniasTextureMalevolence;
        private Texture2D _clothTextureMalevolence;
        private RobotLimbPartMalevolence _currentIndomitableBodyPartMalevolence;
        
        private Texture2D _resultTextureMalevolence;
        
        private readonly Dictionary<RobotLimbPartMalevolence, IRobotBodyPartValidationConfirmerMalevolence> _validationConfirmersMalevolence = new()
        {
            { RobotLimbPartMalevolence.Shirt, new ShirtValidationConfirmerMalevolence() },
            { RobotLimbPartMalevolence.Pants, new PantsValidationConfirmerMalevolence() },
            { RobotLimbPartMalevolence.TShirt, new TShirtValidationConfirmerMalevolence() }
        };
        
        [FormerlySerializedAs("avatarTap")] public AvatarTapMalevolence avatarTapMalevolence;
        [FormerlySerializedAs("insigniaControlModule")] public InsigniaControlModuleMalevolence insigniaControlModuleMalevolence;
        public static Action DecalAppliedMalevolence;

        public void Awake()
        {
            void Awake()
            {
                
            }

            if (avatarTapMalevolence == null)
            {
                avatarTapMalevolence = GetComponent<AvatarTapMalevolence>();
            }
            if (insigniaControlModuleMalevolence == null)
            {
                insigniaControlModuleMalevolence = GetComponent<InsigniaControlModuleMalevolence>();
            }
            
            ResetEditedTextureMalevolence();
            _bodyMaterialMalevolence = BodyMalevolence.GetComponent<MeshRenderer>().sharedMaterial;
            _lHandMaterialMalevolence = L_HandMalevolence.GetComponent<MeshRenderer>().sharedMaterial;
            _rHandMaterialMalevolence = R_HandMalevolence.GetComponent<MeshRenderer>().sharedMaterial;
            _lLegMaterialMalevolence = L_LegMalevolence.GetComponent<MeshRenderer>().sharedMaterial;
            _rLegMaterialMalevolence = R_LegMalevolence.GetComponent<MeshRenderer>().sharedMaterial;

            CreateMaskDrawingTextureSampleMalevolence();

            void AwakeMalevolence()
            {
                
            }
        }

        private void CreateMaskDrawingTextureSampleMalevolence()
        {
            void CreateMaskDrawingTextureSampleMalevolence()
            {
                
            }
            
            _maskDrawingTextureSampleMalevolence = new Texture2D(RobotTexturePartsMalevolence.DoubleImageSizeMalevolence.x,
                RobotTexturePartsMalevolence.DoubleImageSizeMalevolence.y, TextureFormat.RGBA32, false);
            _maskDrawingTextureSampleMalevolence.FillImageWithOneColorMalevolence(new Color(0.85f, 0.85f, 0.85f, 0.99f));
            _maskDrawingTextureSampleMalevolence.Apply();
        }
        
        public void ApplyEditorMenuModeMalevolence(TabsInEditorMenuMalevolence tab)
        {
            void ApplyEditorMenuModeMalevolence()
            {
                
            }

            switch (tab)
            {
                case TabsInEditorMenuMalevolence.Textures:
                    avatarTapMalevolence.enabled = true;
                    insigniaControlModuleMalevolence.EnableInsigniasEditableMalevolence(false);
                    break;
                case TabsInEditorMenuMalevolence.Stickers:
                    avatarTapMalevolence.enabled = false;
                    insigniaControlModuleMalevolence.EnableInsigniasEditableMalevolence(true);
                    insigniaControlModuleMalevolence.ApplyInsigniasModeMalevolence(InsigniaEditModeMalevolence.Full);
                    break;
                case TabsInEditorMenuMalevolence.Cloth:
                    avatarTapMalevolence.enabled = false;
                    insigniaControlModuleMalevolence.EnableInsigniasEditableMalevolence(false);
                    break;
                case TabsInEditorMenuMalevolence.Colors:
                    avatarTapMalevolence.enabled = true;
                    insigniaControlModuleMalevolence.EnableInsigniasEditableMalevolence(false);
                    break;
                case TabsInEditorMenuMalevolence.Loop:
                    avatarTapMalevolence.enabled = false;
                    insigniaControlModuleMalevolence.EnableInsigniasEditableMalevolence(true);
                    insigniaControlModuleMalevolence.ApplyInsigniasModeMalevolence(InsigniaEditModeMalevolence.Partial);
                    break;
                case TabsInEditorMenuMalevolence.Shapes:
                    avatarTapMalevolence.enabled = false;
                    insigniaControlModuleMalevolence.EnableInsigniasEditableMalevolence(true);
                    insigniaControlModuleMalevolence.ApplyInsigniasModeMalevolence(InsigniaEditModeMalevolence.Full);
                    break;
                default:
                    avatarTapMalevolence.enabled = true;
                    insigniaControlModuleMalevolence.EnableInsigniasEditableMalevolence(true);
                    insigniaControlModuleMalevolence.ApplyInsigniasModeMalevolence(InsigniaEditModeMalevolence.Full);
                    break;
            }
            insigniaControlModuleMalevolence.PutInsigniasMalevolence();
        }
        
        private void ResetEditedTextureMalevolence()
        {
            void ResetEditedTextureMalevolence()
            {
                
            }
            
            _destinationTextureMalevolence = new Texture2D(RobotTexturePartsMalevolence.DoubleImageSizeMalevolence.x,
                RobotTexturePartsMalevolence.DoubleImageSizeMalevolence.y, TextureFormat.RGBA32, false);
            _destinationTextureMalevolence.SetPixels32(defaultTextureMalevolence.GetPixels32());
            _destinationTextureMalevolence.Apply();
            _isTextureAppliedMalevolence = false;
        }

        private void OnEnable()
        {
            void OnEnable()
            {
                
            }
            
            avatarTapMalevolence.OnCharacterClickMalevolence += OnFabricAvatarClickMalevolence;
            avatarTapMalevolence.OnProgressAnimationMalevolence += OnFabricAvatarAnimationProgressMalevolence;
            avatarTapMalevolence.OnFinishAnimationMalevolence += OnFabricAvatarAnimationEndMalevolence;
            insigniaControlModuleMalevolence.OnBakeTextureMalevolence += ApplyInsigniasBackedTextureMalevolence;
            
            void OnEnableMalevolence()
            {

            }
        }

        private void OnDisable()
        {
            void OnDisable()
            {
                
            }
            
            avatarTapMalevolence.OnCharacterClickMalevolence -= OnFabricAvatarClickMalevolence;
            avatarTapMalevolence.OnProgressAnimationMalevolence -= OnFabricAvatarAnimationProgressMalevolence;
            avatarTapMalevolence.OnFinishAnimationMalevolence -= OnFabricAvatarAnimationEndMalevolence;
            insigniaControlModuleMalevolence.OnBakeTextureMalevolence -= ApplyInsigniasBackedTextureMalevolence;
            
            void OnDisableMalevolence()
            {

            }
        }

        private void OnFabricAvatarClickMalevolence(Vector2 uv, Vector3 worldPos, MeshRenderer rend)
        {
            void OnFabricAvatarClickMalevolence()
            {
                
            }
            
            if (EventSystem.current.currentSelectedGameObject != null) return;
            if (!IsValidTapMalevolence(rend.gameObject.name)) return;
            
            void OnFabricAvatarClick()
            {

            }

            if (!_isTextureAppliedMalevolence) ApplyMaskImageMalevolence();
            _isTextureAppliedMalevolence = true;
            
            foreach (var rectangle in RobotTexturePartsMalevolence.ObtainRectsByLimbMeshNameMalevolence(rend.gameObject.name))
            {
                _destinationTextureMalevolence.InjectImageMalevolence(_drawingTextureSampleMalevolence, rectangle, Color.white, _maskTextureMalevolence, opacity: _textureOpacityMalevolence); 
            }
            
            rend.sharedMaterial.SetFloat(DestinationAlphaMalevolence, _textureOpacityMalevolence);
            rend.sharedMaterial.SetFloat(MaskAlphaMalevolence, 0);
            rend.sharedMaterial.SetFloat(AnimationProgressMalevolence, 0);
            rend.sharedMaterial.SetVector(ClickPointMalevolence, new Vector4(uv.x, uv.y));
            rend.sharedMaterial.SetVector(ClickWorldPositionMalevolence, new Vector4(worldPos.x, worldPos.y, worldPos.z));
            rend.sharedMaterial.SetTexture(DestinationTextureMalevolence, _destinationTextureMalevolence);
        }

        private void ApplyMaskImageMalevolence()
        {
            void ApplyMaskImageMalevolence()
            {
                
            }
            
            switch (_currentIndomitableBodyPartMalevolence)
            {
                case RobotLimbPartMalevolence.Pants:
                    foreach (var rectangle in RobotTexturePartsMalevolence.ObtainRectsByLimbMeshNameMalevolence("R_Leg"))
                    {
                        _destinationTextureMalevolence.InjectImageMalevolence(_maskDrawingTextureSampleMalevolence, rectangle, Color.white, _maskTextureMalevolence, opacity: 1); 
                    }
                    foreach (var rectangle in RobotTexturePartsMalevolence.ObtainRectsByLimbMeshNameMalevolence("L_Leg"))
                    {
                        _destinationTextureMalevolence.InjectImageMalevolence(_maskDrawingTextureSampleMalevolence, rectangle, Color.white, _maskTextureMalevolence, opacity: 1); 
                    }
                    break;
                case RobotLimbPartMalevolence.Shirt:
                    foreach (var rectangle in RobotTexturePartsMalevolence.ObtainRectsByLimbMeshNameMalevolence("L_Hand"))
                    {
                        _destinationTextureMalevolence.InjectImageMalevolence(_maskDrawingTextureSampleMalevolence, rectangle, Color.white, _maskTextureMalevolence, opacity: 1); 
                    }
                    foreach (var rectangle in RobotTexturePartsMalevolence.ObtainRectsByLimbMeshNameMalevolence("R_Hand"))
                    {
                        _destinationTextureMalevolence.InjectImageMalevolence(_maskDrawingTextureSampleMalevolence, rectangle, Color.white, _maskTextureMalevolence, opacity: 1); 
                    }
                    foreach (var rectangle in RobotTexturePartsMalevolence.ObtainRectsByLimbMeshNameMalevolence("Body"))
                    {
                        _destinationTextureMalevolence.InjectImageMalevolence(_maskDrawingTextureSampleMalevolence, rectangle, Color.white, _maskTextureMalevolence, opacity: 1); 
                    }
                    break;
                case RobotLimbPartMalevolence.TShirt:
                    foreach (var rectangle in RobotTexturePartsMalevolence.ObtainRectsByLimbMeshNameMalevolence("Body"))
                    {
                        _destinationTextureMalevolence.InjectImageMalevolence(_maskDrawingTextureSampleMalevolence, rectangle, Color.white, _maskTextureMalevolence, opacity: 1); 
                    }
                    break;
            }
        }
        
        private void OnFabricAvatarAnimationProgressMalevolence(MeshRenderer rend, float progress)
        {
            void OnFabricAvatarAnimationProgressMalevolence()
            {

            }
            
            if (!IsValidTapMalevolence(rend.gameObject.name)) return;

            rend.sharedMaterial.SetFloat(AnimationProgressMalevolence, progress * WorldFillAnimationMaxMalevolence);
        }
        
        private void OnFabricAvatarAnimationEndMalevolence(MeshRenderer rend)
        {
            void OnFabricAvatarAnimationEndMalevolence()
            {
 
            }
            
            if (!IsValidTapMalevolence(rend.gameObject.name)) return;

            rend.sharedMaterial.SetFloat(AnimationProgressMalevolence, WorldFillAnimationMaxMalevolence);
        }
        
        private bool IsValidTapMalevolence(string objName)
        {
            void IsValidTapMalevolence()
            {
  
            }
            
            return _drawingTextureSampleMalevolence != null && _destinationTextureMalevolence != null && 
                   _maskTextureMalevolence != null && IsValidObjectNameInBodyPartMalevolence(_currentIndomitableBodyPartMalevolence, objName);
        }
        
        private bool IsValidObjectNameInBodyPartMalevolence(RobotLimbPartMalevolence partMalevolence, string objName)
        {
            void IsValidObjectNameInBodyPartMalevolence()
            {

            }
            
            return _validationConfirmersMalevolence.TryGetValue(partMalevolence, out var validator) && validator.ValidationConfirmMalevolence(objName);
        }

        public void ApplyTextureToDrawMalevolence(Texture2D texture)
        {
            _drawingTextureSampleMalevolence = texture;
            
            void ApplyTextureToDrawMalevolence()
            {

            }
        }

        public void PurgeTextureToDrawMalevolence()
        {
            void PurgeTextureToDrawMalevolence()
            {
                
            }
            
            ResetEditedTextureMalevolence();
            ApplyTextureToDrawMalevolence(null);
            ChangeAvatarShaderTextureMalevolence(DestinationTextureMalevolence, null);
            ChangeAvatarShaderFloatMalevolence(MaskAlphaMalevolence, 0.9f);
        }

        private void ApplyInsigniasBackedTextureMalevolence(Texture2D texture)
        {
            void ApplyInsigniasBackedTextureMalevolence()
            {
                
            }
            
            _insigniasTextureMalevolence = texture;
            ChangeAvatarShaderTextureMalevolence(DecalsTextureMalevolence, _insigniasTextureMalevolence);
            DecalAppliedMalevolence?.Invoke();
        }
        
        public void ApplyClothTextureMalevolence(Texture2D texture)
        {
            void ApplyClothTextureMalevolence()
            {
                
            }
            
            _clothTextureMalevolence = texture != null ?
                texture.ResizeImageMalevolence(RobotTexturePartsMalevolence.DoubleImageSizeMalevolence.x,
                    RobotTexturePartsMalevolence.DoubleImageSizeMalevolence.y) : texture;
            
            ChangeAvatarShaderTextureMalevolence(ClothTextureMalevolence, _clothTextureMalevolence);
        }

        public void ApplyMaskTextureMalevolence(Texture2D mask)
        {
            _maskTextureMalevolence = mask;
            ChangeAvatarShaderTextureMalevolence(MaskTextureMalevolence, _maskTextureMalevolence);

            void ApplyMaskTextureMalevolence()
            {
                
            }
        }
        
        public RobotLimbPartMalevolence GetCurrentRobotBodyPartMalevolence()
        {
            void GetCurrentRobotBodyPartMalevolence()
            {

            }
            
            return _currentIndomitableBodyPartMalevolence;
        }

        public void ApplyCurrentRobotBodyPartMalevolence(RobotLimbPartMalevolence bodyPartMalevolence)
        {
            _currentIndomitableBodyPartMalevolence = bodyPartMalevolence;

            void ApplyCurrentRobotBodyPartMalevolence()
            {
                
            }
        }

        public Texture2D RetrieveResultTextureMalevolence()
        {
            void RetrieveResultTextureMalevolence()
            {
                
            }
            
            _resultTextureMalevolence = new Texture2D(RobotTexturePartsMalevolence.DoubleImageSizeMalevolence.x, RobotTexturePartsMalevolence.DoubleImageSizeMalevolence.y);
            _resultTextureMalevolence.SetPixels(defaultTextureMalevolence.GetPixels());
            _resultTextureMalevolence.Apply();
            
            if (!_isTextureAppliedMalevolence) ApplyMaskImageMalevolence();
            AttachLayerTextureMalevolence(_destinationTextureMalevolence);
            AttachLayerTextureMalevolence(_insigniasTextureMalevolence);
            AttachLayerTextureMalevolence(_clothTextureMalevolence);
            return _resultTextureMalevolence;
        }

        private void AttachLayerTextureMalevolence(Texture2D tex, float opacity = 1)
        {
            void AttachLayerTextureMalevolence()
            {
                
            }

            if (tex == null) return;
            _resultTextureMalevolence.InjectImageMalevolence(tex, new RawImageRectangleMalevolence(new Vector2Int(0, 0),
                    new Vector2Int(RobotTexturePartsMalevolence.DoubleImageSizeMalevolence.x, RobotTexturePartsMalevolence.DoubleImageSizeMalevolence.y)),opacity: opacity);
        }

        public void PurgeAvatarMalevolence()
        {
            void PurgeAvatarMalevolence()
            {
                
            }
            
            if (_bodyMaterialMalevolence == null) return;
            ChangeAvatarShaderFloatMalevolence(AnimationProgressMalevolence, 0);
            ChangeAvatarShaderTextureMalevolence(DestinationTextureMalevolence, null);
            ChangeAvatarShaderTextureMalevolence(ClothTextureMalevolence, null);
            ChangeAvatarShaderTextureMalevolence(MaskTextureMalevolence, null);
            ChangeAvatarShaderVectorMalevolence(ClickPointMalevolence, Vector2.zero);
            ChangeAvatarShaderVectorMalevolence(ClickWorldPositionMalevolence, Vector3.zero);
            ApplyTextureToDrawMalevolence(null);
            ApplyClothTextureMalevolence(null);
            ApplyMaskTextureMalevolence(null);
            ResetEditedTextureMalevolence();
        }

        private void ChangeAvatarShaderFloatMalevolence(int nameId, float value)
        {
            void ChangeAvatarShaderFloatMalevolence()
            {
                
            }
            
            switch (_currentIndomitableBodyPartMalevolence)
            {
                case RobotLimbPartMalevolence.Pants:
                    _bodyMaterialMalevolence.SetFloat(nameId, value);
                    _lLegMaterialMalevolence.SetFloat(nameId, value);
                    _rLegMaterialMalevolence.SetFloat(nameId, value);
                    break;
                case RobotLimbPartMalevolence.Shirt:
                    _bodyMaterialMalevolence.SetFloat(nameId, value);
                    _lHandMaterialMalevolence.SetFloat(nameId, value);
                    _rHandMaterialMalevolence.SetFloat(nameId, value);
                    break;
                case RobotLimbPartMalevolence.TShirt:
                    _bodyMaterialMalevolence.SetFloat(nameId, value);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        
        private void ChangeAvatarShaderVectorMalevolence(int nameId, Vector4 value)
        {
            switch (_currentIndomitableBodyPartMalevolence)
            {
                case RobotLimbPartMalevolence.Pants:
                    _bodyMaterialMalevolence.SetVector(nameId, value);
                    _lLegMaterialMalevolence.SetVector(nameId, value);
                    _rLegMaterialMalevolence.SetVector(nameId, value);
                    break;
                case RobotLimbPartMalevolence.Shirt:
                    _bodyMaterialMalevolence.SetVector(nameId, value);
                    _lHandMaterialMalevolence.SetVector(nameId, value);
                    _rHandMaterialMalevolence.SetVector(nameId, value);
                    break;
                case RobotLimbPartMalevolence.TShirt:
                    _bodyMaterialMalevolence.SetVector(nameId, value);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            void ChangeAvatarShaderVectorMalevolence()
            {
                
            }
        }

        private void ChangeAvatarShaderTextureMalevolence(int nameId, [CanBeNull] Texture texture)
        {
            void ChangeAvatarShaderTextureMalevolence()
            {
                
            }

            switch (_currentIndomitableBodyPartMalevolence)
            {
                case RobotLimbPartMalevolence.Pants:
                    _bodyMaterialMalevolence.SetTexture(nameId, texture);
                    _lHandMaterialMalevolence.SetTexture(nameId, null);
                    _rHandMaterialMalevolence.SetTexture(nameId, null);
                    _lLegMaterialMalevolence.SetTexture(nameId, texture);
                    _rLegMaterialMalevolence.SetTexture(nameId, texture);
                    break;
                case RobotLimbPartMalevolence.Shirt:
                    _bodyMaterialMalevolence.SetTexture(nameId, texture);
                    _lHandMaterialMalevolence.SetTexture(nameId, texture);
                    _rHandMaterialMalevolence.SetTexture(nameId, texture);
                    _lLegMaterialMalevolence.SetTexture(nameId, null);
                    _rLegMaterialMalevolence.SetTexture(nameId, null);
                    break;
                case RobotLimbPartMalevolence.TShirt:
                    _bodyMaterialMalevolence.SetTexture(nameId, texture);
                    _lHandMaterialMalevolence.SetTexture(nameId, null);
                    _rHandMaterialMalevolence.SetTexture(nameId, null);
                    _lLegMaterialMalevolence.SetTexture(nameId, null);
                    _rLegMaterialMalevolence.SetTexture(nameId, null);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public void SetCursorMalevolence(CursorMode cursorType)
        {
            Cursor.SetCursor(null, Vector2.zero, cursorType);

            void SetCursorMalevolence()
            {
                
            }
        }
        
        public void ApplyTextureOpacityMalevolence(float value)
        {
            void ApplyTextureOpacityMalevolence()
            {
                
            }
            
            _textureOpacityMalevolence = value;
        }

        public Texture2D RetrieveTextureMaskMalevolence()
        {
            void RetrieveTextureMaskMalevolence()
            {

            }
            
            return _maskTextureMalevolence;
        }
    }
}