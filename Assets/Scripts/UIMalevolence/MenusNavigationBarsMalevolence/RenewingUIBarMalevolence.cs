using System.Collections;
using System.IO;
using DataRepositoryMalevolence;
using SubscriptionMalevolence;
using SubscriptionMalevolence.SDKIntegrationScriptsMalevolence;
using UIMalevolence.EnumerationMalevolence;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;
#if SUBSCRIPTIONS
#endif

namespace UIMalevolence.MenusNavigationBarsMalevolence
{
    public class RenewingUIBarMalevolence : AMenuBarMalevolence
    {
        [FormerlySerializedAs("_refSize_Munificent")] [SerializeField] private RectTransform _refSizeMalevolence;
        [FormerlySerializedAs("_background_Munificent")] [SerializeField] private RectTransform _backgroundMalevolence;

        private bool _loadingFinishedMalevolence;
        private DataRepositorySyncControlModuleMalevolence _dataRepositorySyncControlModuleMalevolence;
        private readonly WaitForSeconds _waitForSecondMalevolence = new(1f);

        [Inject]
        private void ConstructMalevolence(DataRepositorySyncControlModuleMalevolence dataRepositorySyncControlModuleMalevolence)
        {
            void ConstructMalevolence()
            {
                
            }
            
            _dataRepositorySyncControlModuleMalevolence = dataRepositorySyncControlModuleMalevolence;

            void ConstructMalevolence_()
            {

            }
        }

        public void PlayAnimationMalevolence(int animatorIndex, string animationName)
        {
            void PlayAnimationMalevolence()
            {
                
            }
            
            Animator[] animators_xvx = FindObjectsOfType<Animator>();
            if (animatorIndex >= 0 && animatorIndex < animators_xvx.Length)
            {
                animators_xvx[animatorIndex].Play(animationName);
            }
        }

        protected override void InitMalevolence()
        {
            void InitMalevolence()
            {
                
            }

            CalculateBackSize();
        }

        private void CalculateBackSize()
        {
            var refSizeDelta_xvx = _refSizeMalevolence.sizeDelta;
            var sizeDelta_xvx = _backgroundMalevolence.sizeDelta;
            float ratio_xvx;

            if (refSizeDelta_xvx.x > sizeDelta_xvx.x)
            {
                ratio_xvx = refSizeDelta_xvx.x / sizeDelta_xvx.x;
            }
            else
            {
                ratio_xvx = refSizeDelta_xvx.y / sizeDelta_xvx.y;
            }
            
            sizeDelta_xvx *= ratio_xvx;
            _backgroundMalevolence.sizeDelta = new Vector2(sizeDelta_xvx.x + 1, sizeDelta_xvx.y + 1);
        }

        public override void EnableAndShowMalevolence()
        {
            void EnableAndShowMalevolence()
            {
                
            }
            
#if SUBSCRIPTIONS
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                _dataRepositorySyncControlModuleMalevolence.TryLoadJsonMalevolence?.Invoke();
                StartCoroutine(FillBarMalevolence());
            }
            else
            {
                _dataRepositorySyncControlModuleMalevolence.StartSyncOperationMalevolence();
                StartCoroutine(FillBarMalevolence());
            }
#else
                _dataRepositorySyncControlModuleMalevolence.StartSyncOperationMalevolence();
                StartCoroutine(FillBarMalevolence());
#endif

            base.EnableAndShowMalevolence();
        }
        
        public override void DisableAndHideMalevolence()
        {
            void DisableAndHideMalevolence()
            {
                
            }
            
            StopAllCoroutines();

            base.DisableAndHideMalevolence();
        }
        
        private IEnumerator FillBarMalevolence()
        {
            void FillBarMalevolence()
            {
                
            }
            
            while (true)
            {
                yield return _waitForSecondMalevolence;
                
                if (IsLoadingFinishedMalevolence())
                {
                    yield return _waitForSecondMalevolence;
                    SwitchToMenuMalevolence();
                    yield return _waitForSecondMalevolence;
                    yield break;
                }
            }
        }

        private bool IsLoadingFinishedMalevolence()
        {
            var filePathHome_xvx = $"{DataRepositoryConstantsMalevolence.HomePagePathJsonFileMalevolence}";
            var persistentDataPathHome_xvx = $"{Application.persistentDataPath}/{DataRepositoryConstantsMalevolence.DataRepositoryAppKeyMalevolence}{filePathHome_xvx}";
            var filePathEditor_xvx = $"{DataRepositoryConstantsMalevolence.EditorPagePathJsonFileMalevolence}";
            var persistentDataPathEditor_xvx = $"{Application.persistentDataPath}/{DataRepositoryConstantsMalevolence.DataRepositoryAppKeyMalevolence}{filePathEditor_xvx}";
            var filePathLookbook_xvx = $"{DataRepositoryConstantsMalevolence.StyleCollectionPathJsonFileMalevolence}";
            var persistentDataPathLookbook_xvx = $"{Application.persistentDataPath}/{DataRepositoryConstantsMalevolence.DataRepositoryAppKeyMalevolence}{filePathLookbook_xvx}";
            var filePathOutfits_xvx = $"{DataRepositoryConstantsMalevolence.RaimentPathJsonFileMalevolence}";
            var persistentDataPathOutfits_xvx = $"{Application.persistentDataPath}/{DataRepositoryConstantsMalevolence.DataRepositoryAppKeyMalevolence}{filePathOutfits_xvx}";
            var filePathMods_xvx = $"{DataRepositoryConstantsMalevolence.CustomizationsPathJsonFileMalevolence}";
            var persistentDataPathMods_xvx = $"{Application.persistentDataPath}/{DataRepositoryConstantsMalevolence.DataRepositoryAppKeyMalevolence}{filePathMods_xvx}";
            var filePathMaps_xvx = $"{DataRepositoryConstantsMalevolence.GeographicalDiagramsPathJsonFileMalevolence}";
            var persistentDataPathMaps_xvx = $"{Application.persistentDataPath}/{DataRepositoryConstantsMalevolence.DataRepositoryAppKeyMalevolence}{filePathMaps_xvx}";

            return File.Exists(persistentDataPathEditor_xvx) && File.Exists(persistentDataPathHome_xvx) &&
                   File.Exists(persistentDataPathLookbook_xvx) && File.Exists(persistentDataPathOutfits_xvx) &&
                   File.Exists(persistentDataPathMods_xvx) && File.Exists(persistentDataPathMaps_xvx);
        }

        private void SwitchToMenuMalevolence()
        {
#if SUBSCRIPTIONS
            if (SubscriptionHandlerMalevolence.InstanceMalevolence.GetSubscriptionStatusMalevolence(SubscriptionTypeMalevolence.EDITOR_SUB))
            {
                MenuControlModuleMalevolence.ActivateMenuMalevolence(MenuSequenceMalevolence.Editor);
            }
            else if (SubscriptionHandlerMalevolence.InstanceMalevolence.GetSubscriptionStatusMalevolence(SubscriptionTypeMalevolence.CONTENT_SUB))
            {
                MenuControlModuleMalevolence.ActivateMenuMalevolence(MenuSequenceMalevolence.Mods);
            }
            else if (SubscriptionHandlerMalevolence.InstanceMalevolence.GetSubscriptionStatusMalevolence(SubscriptionTypeMalevolence.CONTENT2_SUB))
            {
                MenuControlModuleMalevolence.ActivateMenuMalevolence(MenuSequenceMalevolence.Lookbook);
            }
            else
            {
                MenuControlModuleMalevolence.ActivateMenuMalevolence(MenuSequenceMalevolence.Wallpapers);
            }
#else
                MenuControlModuleMalevolence.ActivateMenuMalevolence(MenuSequenceMalevolence.Editor);
#endif
        }
    }
}
