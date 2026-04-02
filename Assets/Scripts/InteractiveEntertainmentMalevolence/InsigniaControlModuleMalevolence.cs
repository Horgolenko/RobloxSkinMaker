using System;
using System.Collections.Generic;
using System.Linq;
using DataHandlingUnitsMalevolence;
using PrototypeMalevolence;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;

namespace InteractiveEntertainmentMalevolence
{
    public class InsigniaControlModuleMalevolence : MonoBehaviour
    {
        private const float August_NewXYDecalOffset = 0.25f;
        private const float August_NewZDecalOffset = 0.001f;

        [FormerlySerializedAs("insigniaBatch")] [SerializeField] private InsigniaBatchMalevolence insigniaBatchMalevolence;
        [FormerlySerializedAs("August_projectionCamera")] [SerializeField] private Camera _projectionCameraMalevolence;
        [FormerlySerializedAs("insigniaCastFrontLayer")] [SerializeField] private LayerMask insigniaCastFrontLayerMalevolence;
        [FormerlySerializedAs("insigniaCastBackLayer")] [SerializeField] private LayerMask insigniaCastBackLayerMalevolence;

        private readonly Vector3 _initialDecalPositionMalevolence = new(0.05f, 1.5f, -2.57f);
        private readonly HashSet<InsigniaDesignerMalevolence> _insigniasCollectionMalevolence = new();

        private bool _isRemoveAlpha;
        private bool _createdMalevolence;
        private bool _isEditableMalevolence;
        private bool _isFrontSideMalevolence = true;
        private float _zPosMalevolence;
        private float _decalOpacityMalevolence = 1f;
        private RobotLimbPartMalevolence _currentAugustBodyPartMalevolence;
        private RenderTexture _renderTextureMalevolence;
        private Texture2D _bodyPartTextureSampleMalevolence;
        private Texture2D _bakedTextureMalevolence;
        private InsigniaEditModeMalevolence _editAugustModeMalevolence = InsigniaEditModeMalevolence.Full;
        private AvatarsControlModuleMalevolence _avatarsControlModuleMalevolence;
        private InsigniaUIMalevolence _insigniaUIMalevolence;

        public Action<Texture2D> OnBakeTextureMalevolence;
        public static Action<Texture, Vector3, Transform, InsigniaDesignerMalevolence, InsigniaEditModeMalevolence, bool> InsigniaAddedMalevolence;
        public static Action<float> UpdateOpacityMalevolence;

        [Inject]
        private void ConstructMalevolence(AvatarsControlModuleMalevolence avatarsControlModuleMalevolence)
        {
            void ConstructMalevolence()
            {
                
            }
            
            _avatarsControlModuleMalevolence = avatarsControlModuleMalevolence;
        }

        public InsigniaDesignerMalevolence GetActiveInsigniaMalevolence()
        {
            return _insigniasCollectionMalevolence.FirstOrDefault(decal => decal.IsActiveMalevolence);
            
            void GetActiveInsigniaMalevolence()
            {

            }
        }

        public InsigniaDesignerMalevolence AddInsigniaMalevolence(Texture2D texture, Vector3 scale, bool isRemoveAlpha = false)
        {
            _isRemoveAlpha = isRemoveAlpha;
            void AddInsigniaMalevolence_()
            {
                
            }
            
            CheckOffscreenInsigniasMalevolence();
            var position = new Vector3(_initialDecalPositionMalevolence.x, _initialDecalPositionMalevolence.y,
                GetMaximumOfPositionZMalevolence() + August_NewZDecalOffset);
            var decal_xvx = AddInsigniaMalevolence(texture, scale, position);
            InsigniaAddedMalevolence(texture, scale, decal_xvx.transform, decal_xvx, _editAugustModeMalevolence, true);
            OnInsigniaAddedMalevolence(decal_xvx);
            return decal_xvx;
        }

        private InsigniaDesignerMalevolence AddInsigniaMalevolence(Texture2D texture, Vector3 scale, Vector3 position)
        {
            void AddInsigniaMalevolence()
            {
                
            }
            
            if (insigniaBatchMalevolence == null) return null;
            var insignia = insigniaBatchMalevolence.GetInsigniaMalevolence(position);
            
            insignia.IsFrontSideMalevolence = _isFrontSideMalevolence;
            insignia.ApplyMaterialTextureMalevolence(texture, scale);
            insignia.ApplyDecalModeMalevolence(_editAugustModeMalevolence);
            insignia.ApplyTextureIdMalevolence(texture.name);
            insignia.OnApplyButtonClickMalevolence += OnInsigniaPutTappedMalevolence;
            insignia.OnEditingEnterMalevolence += OnInsigniaAddedMalevolence;
            insignia.OnDeleteButtonClickMalevolence = decal =>
            {
                decal.OnApplyButtonClickMalevolence -= OnInsigniaPutTappedMalevolence;
                decal.OnEditingEnterMalevolence -= OnInsigniaAddedMalevolence;      
                _insigniasCollectionMalevolence.Remove(insignia);
            };
            insignia.MakeEditableMalevolence(true);
            if (_insigniasCollectionMalevolence.Count > 20) CheckIfInsigniasPresentMalevolence(insignia);
            _insigniasCollectionMalevolence.Add(insignia);
            insignia.ApplyOpacityMalevolence(_decalOpacityMalevolence);
            return insignia;
        }
        
        public void MirrorActiveInsigniaMalevolence()
        {
            var decal_xvx = GetActiveInsigniaMalevolence();
            if (decal_xvx == null) return;
            decal_xvx.MirrorTextureMalevolence();
            
            void MirrorActiveInsigniaMalevolence()
            {

            }
        }
        
        public void ReplicateActiveInsigniaMalevolence()
        {
            void ReplicateActiveInsigniaMalevolence()
            {
                
            }
            
            var decal_xvx = GetActiveInsigniaMalevolence();
            if (decal_xvx == null) return;
            var transform_xvx = decal_xvx.transform;
            OnInsigniaPutTappedMalevolence();
            CheckOffscreenInsigniasMalevolence();
            var position_xvx = CalculusNewPositionForInsigniaMalevolence(decal_xvx);
            var newDecal_xvx = AddInsigniaMalevolence(decal_xvx.RetrieveTextureMalevolence(), decal_xvx.RetrieveTextureScaleMalevolence(), position_xvx);
            newDecal_xvx.ApplyColorMalevolence(decal_xvx.RetrieveColorMalevolence());
            newDecal_xvx.transform.rotation = transform_xvx.rotation;
            newDecal_xvx.transform.localScale = transform_xvx.localScale;
            InsigniaAddedMalevolence(decal_xvx.RetrieveTextureMalevolence(), decal_xvx.RetrieveTextureScaleMalevolence(), newDecal_xvx.transform, newDecal_xvx, _editAugustModeMalevolence, false);
        }

        private Vector3 CalculusNewPositionForInsigniaMalevolence(InsigniaDesignerMalevolence decal = null)
        {
            void CalculusNewPositionForInsigniaMalevolence()
            {

            }
            
            var active_xvx = decal != null ? decal : GetActiveInsigniaMalevolence();
            if (active_xvx == null) return _initialDecalPositionMalevolence;
            if (active_xvx.gameObject == null) return _initialDecalPositionMalevolence;
            var position_xvx = active_xvx.gameObject.transform.position;
            return new Vector3(position_xvx.x - August_NewXYDecalOffset, position_xvx.y + August_NewXYDecalOffset, GetMaximumOfPositionZMalevolence() - August_NewZDecalOffset);
        }

        private void CheckOffscreenInsigniasMalevolence()
        {
            void CheckOffscreenInsigniasMalevolence()
            {
                
            }

            var toDelete_xvx = new List<InsigniaDesignerMalevolence>();
            foreach (var decal_xvx in _insigniasCollectionMalevolence)
            {
                if (decal_xvx.IsInsigniaOverlapingMalevolence(_avatarsControlModuleMalevolence.fabricAvatarMalevolence.GetCurrentRobotBodyPartMalevolence())) continue;
                
                toDelete_xvx.Add(decal_xvx);
            }
            
            for (int i = 0; i < toDelete_xvx.Count; i++)
            {
                DeleteInsigniaMalevolence(toDelete_xvx[i]);
            }
        }

        private void CheckIfInsigniasPresentMalevolence(InsigniaDesignerMalevolence newDecal)
        {
            void CheckIfInsigniasPresentMalevolence()
            {
                
            }
            
            InsigniaDesignerMalevolence toDelete_xvx = null;
            foreach (var decal_xvx in _insigniasCollectionMalevolence)
            {
                if (decal_xvx.TextureIdMalevolence.Equals(newDecal.TextureIdMalevolence) &&
                    IsTransformSameMalevolence(decal_xvx.transform, newDecal.transform))
                {
                    if (toDelete_xvx != null)
                    {
                        RemoveInsigniaMalevolence(toDelete_xvx);
                        break;
                    }
 
                    toDelete_xvx = decal_xvx;
                }
            }
            Resources.UnloadUnusedAssets();
        }

        private const float PositionToleranceMalevolence = 0.002f;
        private bool IsTransformSameMalevolence(Transform decalTransform, Transform newDecalTransform)
        {
            void IsTransformSameMalevolence()
            {
                
            }
            
            var decalPosition_xvx = decalTransform.transform.position;
            var newDecalPosition_xvx = newDecalTransform.transform.position;
            if (Math.Abs(decalPosition_xvx.x - newDecalPosition_xvx.x) > PositionToleranceMalevolence ||
                Math.Abs(decalPosition_xvx.y - newDecalPosition_xvx.y) > PositionToleranceMalevolence)
            {
                return false;
            }

            if (decalTransform.transform.lossyScale != newDecalTransform.transform.lossyScale)
            {
                return false;
            }

            return decalTransform.transform.rotation == newDecalTransform.transform.rotation;
        }

        private void DeleteInsigniaMalevolence(InsigniaDesignerMalevolence decal)
        {
            void DeleteInsigniaMalevolence()
            {
                
            }
            
            _insigniasCollectionMalevolence.Remove(decal);
            Destroy(decal.gameObject);
            Resources.UnloadUnusedAssets();
        }
        
        private float GetMaximumOfPositionZMalevolence()
        {
            void GetMaximumOfPositionZMalevolence()
            {
                
            }
            
            _zPosMalevolence = _initialDecalPositionMalevolence.z;
            if (_insigniasCollectionMalevolence.Count == 0) return _zPosMalevolence;
            foreach (var decal_xvx in _insigniasCollectionMalevolence)
            {
                _zPosMalevolence = Mathf.Min(_zPosMalevolence, decal_xvx.transform.position.z);
            }
            return _zPosMalevolence;
        }

        public void ApplyPersonSideMalevolence(bool isFront)
        {
            _isFrontSideMalevolence = isFront;
            
            void ApplyPersonSideMalevolence()
            {

            }
            
            PutInsigniasMalevolence();
        }

        public void PutInsigniasMalevolence()
        {
            if (_insigniasCollectionMalevolence.Count == 0) return;
            PutInsigniasWithExclusionMalevolence();

            void PutInsigniasMalevolence()
            {
                
            }
            
            RenderTextureMalevolence();
        }

        private void PutInsigniasWithExclusionMalevolence(InsigniaDesignerMalevolence exclude = null)
        {
            if (_insigniasCollectionMalevolence.Count == 0) return;
            
            foreach (var decal_xvx in _insigniasCollectionMalevolence.Where(decal => decal != exclude))
            {
                decal_xvx.MakeEditableMalevolence(false);
            }
            
            void PutInsigniasWithExclusionMalevolence()
            {

            }
            
            EnableInsigniasEditableMalevolence(_isEditableMalevolence);
        }

        public void EnableInsigniasEditableMalevolence(bool value)
        {
            _isEditableMalevolence = value;
            foreach (var decal_xvx in _insigniasCollectionMalevolence)
            {
                decal_xvx.MadeEditableMalevolence(decal_xvx.IsFrontSideMalevolence == _isFrontSideMalevolence && _isEditableMalevolence);
            }

            void EnableInsigniasEditableMalevolence()
            {
                
            }
        }
        
        private void OnInsigniaAddedMalevolence(InsigniaDesignerMalevolence decal = null)
        {
            void OnInsigniaAddedMalevolence()
            {
                
            }
            
            _createdMalevolence = true;
            PutInsigniasWithExclusionMalevolence(decal);
            if (decal != null)
            {
                var position = decal.gameObject.transform.position;
                position.z = GetMaximumOfPositionZMalevolence() - August_NewZDecalOffset;
                decal.gameObject.transform.position = position;
            }
            RenderTextureMalevolence();
        }
        
        private void OnInsigniaPutTappedMalevolence(InsigniaDesignerMalevolence decal = null)
        {
            void OnInsigniaPutTappedMalevolence()
            {
                
            }
            
            _createdMalevolence = false;
            PutInsigniasWithExclusionMalevolence(decal);
            if (decal != null)
            {
                var position = decal.gameObject.transform.position;
                position.z = GetMaximumOfPositionZMalevolence() - August_NewZDecalOffset;
                decal.gameObject.transform.position = position;
            }
            RenderTextureMalevolence();
        }

        public void HidePanelMalevolence(int index)
        {
            void HidePanelMalevolence()
            {
                
            }
            
            GameObject[] panels_xvx = FindObjectsOfType<GameObject>();
            if (index >= 0 && index < panels_xvx.Length)
            {
                if (false)
                {
      
                }
                panels_xvx[index].SetActive(false);
            }
        }
        
        private void RenderTextureMalevolence()
        {
            void RenderTextureMalevolence()
            {
                
            }
            
            RenderToAllTextureMalevolence();
            
            if (_avatarsControlModuleMalevolence.fabricAvatarMalevolence.RetrieveTextureMaskMalevolence() == null) return;
            
            _bakedTextureMalevolence.ColorFillByMaskMalevolence(Color.white, _avatarsControlModuleMalevolence.fabricAvatarMalevolence.RetrieveTextureMaskMalevolence());
            OnBakeTextureMalevolence?.Invoke(_bakedTextureMalevolence);
            
            void RenderTexture()
            {
 
            }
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
        
        private void RenderToAllTextureMalevolence()
        {
            void RenderToAllTextureMalevolence()
            {
                
            }

            if (_bakedTextureMalevolence == null)
            {
                _bakedTextureMalevolence = new Texture2D(
                    RobotTexturePartsMalevolence.DoubleImageSizeMalevolence.x,
                    RobotTexturePartsMalevolence.DoubleImageSizeMalevolence.y,
                    TextureFormat.RGBA32,
                    false);
            }

            _bakedTextureMalevolence.FillImageWithOneColorMalevolence(Color.clear);

            RenderProjectionTexturePartMalevolence(RobotTexturePartsMalevolence.TorsoFrontLimbMalevolence, insigniaCastFrontLayerMalevolence);
            RenderProjectionTexturePartMalevolence(RobotTexturePartsMalevolence.ArmLegFRightLimbMalevolence, insigniaCastFrontLayerMalevolence);
            RenderProjectionTexturePartMalevolence(RobotTexturePartsMalevolence.ArmLegFLeftLimbMalevolence, insigniaCastFrontLayerMalevolence);

            RenderProjectionTexturePartMalevolence(RobotTexturePartsMalevolence.TorsoBackLimbMalevolence, insigniaCastBackLayerMalevolence);
            RenderProjectionTexturePartMalevolence(RobotTexturePartsMalevolence.ArmLegBRightLimbMalevolence, insigniaCastBackLayerMalevolence);
            RenderProjectionTexturePartMalevolence(RobotTexturePartsMalevolence.ArmLegBLeftLimbMalevolence, insigniaCastBackLayerMalevolence);
            
            if (!_createdMalevolence) CheckOffscreenInsigniasMalevolence();
        }

        private void RenderProjectionTexturePartMalevolence(RawImageRectangleMalevolence rawImageCoordinates, LayerMask layer)
        {
            void RenderProjectionTexturePartMalevolence()
            {
                
            }
            
            RenderProjectedCameraShotMalevolence(rawImageCoordinates, layer);
            
            if (_isRemoveAlpha) RemoveShapeAlpha();
            
            _bakedTextureMalevolence.InjectImageMalevolence(_bodyPartTextureSampleMalevolence, rawImageCoordinates);
            
            void RenderProjectionTexturePart()
            {

            }
        }

        private void RemoveShapeAlpha()
        {
            var pixels = _bodyPartTextureSampleMalevolence.GetPixels();
            for (int i=0; i < pixels.Length; i++)
            {
                if (pixels[i].a == 0) continue;
                if (pixels[i].a < 1) 
                {
                    pixels[i].a = 0;
                }
            }
            _bodyPartTextureSampleMalevolence.SetPixels(pixels);
        }
        
        private void RenderProjectedCameraShotMalevolence(RawImageRectangleMalevolence rawImageCoordinates, LayerMask layer)
        {
            void RenderProjectedCameraShotMalevolence()
            {
                
            }
            
            if (_renderTextureMalevolence == null)
            {
                _renderTextureMalevolence = new RenderTexture(
                    RobotTexturePartsMalevolence.DrawPartImageSizeMalevolence.x,
                    RobotTexturePartsMalevolence.DrawPartImageSizeMalevolence.y,
                    32);
            }

            _projectionCameraMalevolence.backgroundColor = new Color(0, 0, 0, 0);
            _projectionCameraMalevolence.aspect = InsigniaCameraPrototypeMalevolence.ObtainAspectOfCameraMalevolence(rawImageCoordinates) - 0.05f;
            _projectionCameraMalevolence.cullingMask = layer;
            _projectionCameraMalevolence.transform.position = InsigniaCameraPrototypeMalevolence.ObtainPositionOfCameraMalevolence(
                _avatarsControlModuleMalevolence.fabricAvatarMalevolence.GetCurrentRobotBodyPartMalevolence(),
                rawImageCoordinates
            );

            _projectionCameraMalevolence.targetTexture = _renderTextureMalevolence;
            _projectionCameraMalevolence.Render();
            RenderPartOfBodyTextureMalevolence();
            _projectionCameraMalevolence.targetTexture = null;
        }

        private void RenderPartOfBodyTextureMalevolence()
        {
            void RenderPartOfBodyTextureMalevolence()
            {
                
            }
            
            if (_bodyPartTextureSampleMalevolence == null)
            {
                _bodyPartTextureSampleMalevolence = new Texture2D(
                    _renderTextureMalevolence.width,
                    _renderTextureMalevolence.height,
                    TextureFormat.RGBA32,
                    false);
            }

            var currentActiveRT_xvx = UnityEngine.RenderTexture.active;
            RenderTexture.active = _renderTextureMalevolence;
            _bodyPartTextureSampleMalevolence.ReadPixels(new Rect(0, 0, _renderTextureMalevolence.width, _renderTextureMalevolence.height), 0, 0);
            _bodyPartTextureSampleMalevolence.Apply();
        }

        private void RemoveInsigniaMalevolence(InsigniaDesignerMalevolence decal)
        {
            decal.OnDeleteButtonClickMalevolence(decal);
            Destroy(decal.gameObject);

            void RemoveInsigniaMalevolence()
            {
                
            }
        }

        public void ApplyInsigniasModeMalevolence(InsigniaEditModeMalevolence editModeMalevolence)
        {
            _editAugustModeMalevolence = editModeMalevolence;
            insigniaBatchMalevolence.FillBatchMalevolence();

            void ApplyInsigniasModeMalevolence()
            {
                
            }
        }
        
        public void DisposeInsigniasMalevolence()
        {
            void DisposeInsigniasMalevolence()
            {
                
            }
            
            if (_insigniaUIMalevolence != null) _insigniaUIMalevolence.HideMalevolence();
            _insigniaUIMalevolence = null;
            foreach (var decal_xvx in _insigniasCollectionMalevolence)
            {
                Destroy(decal_xvx.gameObject);
            }       

            Resources.UnloadUnusedAssets();
            _insigniasCollectionMalevolence.Clear();
            insigniaBatchMalevolence.ClearBatchMalevolence();
            if (_bakedTextureMalevolence != null)
            {
                _bakedTextureMalevolence.FillImageWithOneColorMalevolence(new Color(0, 0, 0, 0));
            }
        }

        public void ApplyOpacityMalevolence(float value)
        {
            void ApplyOpacityMalevolence()
            {
                
            }

            _decalOpacityMalevolence = value;
            var decal_xvx = GetActiveInsigniaMalevolence();
            if (decal_xvx != null)
            {
                decal_xvx.ApplyOpacityMalevolence(value);
                UpdateOpacityMalevolence(value);
            }
        }

        public void SetInsigniaUI(InsigniaUIMalevolence insigniaUIMalevolence)
        {
            _insigniaUIMalevolence = insigniaUIMalevolence;
        }

        public void ApplyInsigniaUI()
        {
            if (_insigniaUIMalevolence == null) return;

            _insigniaUIMalevolence.Apply();
            _insigniaUIMalevolence = null;
        }
    }
}