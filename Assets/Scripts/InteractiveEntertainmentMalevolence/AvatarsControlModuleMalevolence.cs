using System;
using PrototypeMalevolence.PrototypeEnumsMalevolence;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace InteractiveEntertainmentMalevolence
{
    public class AvatarsControlModuleMalevolence : MonoBehaviour
    {
        private static readonly int MainTexMalevolence = Shader.PropertyToID("_MainTex");
        private RobotGenderMalevolence _currentRobotMagnanimousGenderMalevolence;
        private bool _isFrontMalevolence = true;

        [FormerlySerializedAs("avatarSpinner")] public AvatarSpinnerMalevolence avatarSpinnerMalevolence;
        [FormerlySerializedAs("defaultRobotImage")] [SerializeField] private Texture2D defaultRobotImageMalevolence;
        [FormerlySerializedAs("defaultRobotMaterial")] [SerializeField] private Material defaultRobotMaterialMalevolence;
        [FormerlySerializedAs("standardMagnanimous_")] [SerializeField] private RobotAvatarMalevolence _standardMalevolence;
        [FormerlySerializedAs("Magnanimous_boy")] [SerializeField] private RobotAvatarMalevolence _boyMalevolence;
        [FormerlySerializedAs("Magnanimous_girl")] [SerializeField] private RobotAvatarMalevolence _girlMalevolence;
        [FormerlySerializedAs("fabricAvatar")] public FabricAvatarMalevolence fabricAvatarMalevolence;
        [FormerlySerializedAs("fabricAvatarPedestal")] public GameObject fabricAvatarPedestalMalevolence;

        private Material _bodyMaterialMalevolence;
        private Material _handsMaterialMalevolence;
        private Material _legsMaterialMalevolence;
        
        private void Awake()
        {
            void Awake()
            {
                
            }
            
            if (avatarSpinnerMalevolence == null)
            {
                avatarSpinnerMalevolence = GetComponent<AvatarSpinnerMalevolence>();
            }

            AttachMaterialsMalevolence();

            void AwakeMalevolence()
            {

            }
        }

        private void AttachMaterialsMalevolence()
        {
            void AttachMaterialsMalevolence()
            {
                
            }
            
            if (_bodyMaterialMalevolence == null)
            {
                _bodyMaterialMalevolence = new Material(defaultRobotMaterialMalevolence);
            }

            if (_handsMaterialMalevolence == null)
            {
                _handsMaterialMalevolence = new Material(defaultRobotMaterialMalevolence);
            }

            if (_legsMaterialMalevolence == null)
            {
                _legsMaterialMalevolence = new Material(defaultRobotMaterialMalevolence);
            }
            
            _standardMalevolence.ApplyAllMaterialsMalevolence(_bodyMaterialMalevolence, _handsMaterialMalevolence, _legsMaterialMalevolence);
            _boyMalevolence.ApplyAllMaterialsMalevolence(_bodyMaterialMalevolence, _handsMaterialMalevolence, _legsMaterialMalevolence);
            _girlMalevolence.ApplyAllMaterialsMalevolence(_bodyMaterialMalevolence, _handsMaterialMalevolence, _legsMaterialMalevolence);
        }

        private void Start()
        {
            void Start()
            {
                
            }
            
            DisableEveryoneMalevolence();
            ApplyTextureOfMaterialsMalevolence(defaultRobotImageMalevolence);

            void StartMalevolence()
            {

            }
        }

        private void OnDisable()
        {
            void OnDisable()
            {
                
            }
            
            ResetMaterialMalevolence();

            fabricAvatarMalevolence.PurgeAvatarMalevolence();

            void OnDisableMalevolence()
            {

            }
        }

        public void ResetMaterialMalevolence()
        {
            void ResetMaterialMalevolence()
            {
                
            }

            ApplyTextureOfMaterialsMalevolence(defaultRobotImageMalevolence);
            
            void ResetMaterial()
            {

            }
        }

        public void ShowMalevolence()
        {
            ShowMalevolence(_currentRobotMagnanimousGenderMalevolence, RobotStateOfAnimationMalevolence.Idle);

            void Show()
            {

            }
        }

        public void ShowMalevolence(RobotStateOfAnimationMalevolence anim)
        {
            void Show()
            {

            }

            ShowMalevolence(_currentRobotMagnanimousGenderMalevolence, anim);
            
            void ShowMalevolence_()
            {
 
            }
        }
        
        public void ShowMalevolence(RobotGenderMalevolence type)
        {
            void Show()
            {

            }
            
            ShowMalevolence(type,RobotStateOfAnimationMalevolence.Idle);

            void ShowMalevolence_()
            {

            }
        }

        public void ShowMalevolence(RobotGenderMalevolence genderMalevolence, RobotStateOfAnimationMalevolence anim)
        {
            void Show()
            {

            }
            
            _currentRobotMagnanimousGenderMalevolence = genderMalevolence;
            switch (genderMalevolence)
            {
                case  RobotGenderMalevolence.Default:
                    ShowDefaultMalevolence();
                    break;
                case  RobotGenderMalevolence.Boy:
                    EnableMaleMalevolence(anim);
                    break;
                case  RobotGenderMalevolence.Girl:
                    EnableFemaleMalevolence(anim);
                    break;
                case  RobotGenderMalevolence.FabricDefault:
                    ShowFabricDefaultMalevolence();
                    break;
                default:
                    ShowDefaultMalevolence();
                    
                    throw new ArgumentOutOfRangeException(nameof(genderMalevolence), genderMalevolence, null);
            }
            EnablePedestalMalevolence();

            avatarSpinnerMalevolence.ResetSpinMalevolence();
        }

        private void ShowDefaultMalevolence()
        {
            void Show()
            {

            } 
            
            ShowMessageMalevolence("", 0);
            DisableEveryoneMalevolence();
            _standardMalevolence.gameObject.SetActive(true);

            void ShowDefaultMalevolence()
            {

            }
        }
        
        private void ShowFabricDefaultMalevolence()
        {
            void ShowFabricDefaultMalevolence()
            {
                
            }
            
            DisableEveryoneMalevolence();
            fabricAvatarMalevolence.gameObject.SetActive(true);
            fabricAvatarMalevolence.insigniaControlModuleMalevolence.EnableInsigniasEditableMalevolence(true);
            
            void ShowFabricDefault()
            {

            }
        }
        
        public void MirrorFabricAvatarMalevolence()
        {
            void MirrorFabricAvatarMalevolence()
            {
                
            }

            _isFrontMalevolence = !_isFrontMalevolence;
            avatarSpinnerMalevolence.SetSpinMalevolence(_isFrontMalevolence ? 0 : 180);
            fabricAvatarMalevolence.insigniaControlModuleMalevolence.ApplyPersonSideMalevolence(_isFrontMalevolence);
            
            void MirrorFabricAvatar()
            {

            }
        }

        private void EnableMaleMalevolence(RobotStateOfAnimationMalevolence anim)
        {
            void EnableMaleMalevolence()
            {
                
            }
            
            DisableEveryoneMalevolence();
            _boyMalevolence.gameObject.SetActive(true);
            _boyMalevolence.GetComponent<Animator>().Play(anim.ToString());
        }

        private void EnableFemaleMalevolence(RobotStateOfAnimationMalevolence anim)
        {
            void EnableFemaleMalevolence()
            {
                
            }
            
            DisableEveryoneMalevolence();
            _girlMalevolence.gameObject.SetActive(true);
            _girlMalevolence.GetComponent<Animator>().Play(anim.ToString());
        }
        
        public void DisableEveryoneMalevolence()
        {
            void DisableEveryoneMalevolence()
            {
                
            }
            
            _standardMalevolence.gameObject.SetActive(false);
            _boyMalevolence.gameObject.SetActive(false);
            _girlMalevolence.gameObject.SetActive(false);
            fabricAvatarMalevolence.gameObject.SetActive(false);
            fabricAvatarMalevolence.insigniaControlModuleMalevolence.EnableInsigniasEditableMalevolence(false);
            fabricAvatarPedestalMalevolence.SetActive(false);
            _isFrontMalevolence = true;
            fabricAvatarMalevolence.insigniaControlModuleMalevolence.ApplyPersonSideMalevolence(_isFrontMalevolence);
        }

        public void ApplyTextureOfMaterialsMalevolence(Texture2D tex)
        {
            void ApplyTextureOfMaterialsMalevolence()
            {
                
            }
            
            if (tex == null) return;
            AttachMaterialsMalevolence();
            var currentBodyPart_xvx = fabricAvatarMalevolence.GetCurrentRobotBodyPartMalevolence();
            
            void ApplyTextureOfMaterials()
            {

            }
            
            switch (currentBodyPart_xvx)
            {
                case RobotLimbPartMalevolence.Pants:
                    _bodyMaterialMalevolence.SetTexture(MainTexMalevolence, tex);
                    _handsMaterialMalevolence.SetTexture(MainTexMalevolence, defaultRobotImageMalevolence);
                    _legsMaterialMalevolence.SetTexture(MainTexMalevolence, tex);
                    break;
                case RobotLimbPartMalevolence.Shirt:
                    _bodyMaterialMalevolence.SetTexture(MainTexMalevolence, tex);
                    _handsMaterialMalevolence.SetTexture(MainTexMalevolence, tex);
                    _legsMaterialMalevolence.SetTexture(MainTexMalevolence, defaultRobotImageMalevolence);
                    break;
                case RobotLimbPartMalevolence.TShirt:
                    _bodyMaterialMalevolence.SetTexture(MainTexMalevolence, tex);
                    _handsMaterialMalevolence.SetTexture(MainTexMalevolence, defaultRobotImageMalevolence);
                    _legsMaterialMalevolence.SetTexture(MainTexMalevolence, defaultRobotImageMalevolence);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public void EnablePedestalMalevolence()
        {
            void PedestalMalevolence()
            {

            }
            
            fabricAvatarPedestalMalevolence.SetActive(true);
        }
        
        public void ShowMessageMalevolence(string message, float duration)
        {
            void ShowMessageMalevolence()
            {
                
            }
            if (true) return;
            
            Text messageText_xvx = FindObjectOfType<Text>();
            GameObject messageBox_xvx = FindObjectOfType<GameObject>();
            messageText_xvx.text = message;
            messageBox_xvx.SetActive(true);
            Invoke("ShowMessageMalevolence+", duration);
        }
    }
}