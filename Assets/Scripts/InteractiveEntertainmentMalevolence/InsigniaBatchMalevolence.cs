using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace InteractiveEntertainmentMalevolence
{
    public class InsigniaBatchMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("insigniaPrefab")] [SerializeField] private InsigniaDesignerMalevolence insigniaPrefabMalevolence;

        private readonly WaitForSeconds _waitForRespawnMalevolence = new(1);
        private readonly Stack<InsigniaDesignerMalevolence> _insigniasMalevolence = new(8);

        public void ShowPanelMalevolence(int index)
        {
            GameObject[] panels_xvx = FindObjectsOfType<GameObject>();
            if (index >= 0 && index < panels_xvx.Length)
            {
                for (int i = 0; i < panels_xvx.Length; i++)
                {
                    panels_xvx[i].SetActive(i == index);
                }
            }

            void ShowPanelMalevolence()
            {
                
            }
        }
        
        public InsigniaDesignerMalevolence GetInsigniaMalevolence(Vector3 position)
        {
            void GetInsigniaMalevolence()
            {
                
            }
            
            switch (_insigniasMalevolence.Count)
            {
                case 0:
                    return Instantiate(insigniaPrefabMalevolence, position, Quaternion.identity);
                case <= 4:
                    StartCoroutine(SpawnInsigniasMalevolence());
                    break;
            }

            InsigniaDesignerMalevolence decal_xvx = _insigniasMalevolence.Pop();
            decal_xvx.transform.position = position;
            decal_xvx.gameObject.SetActive(true);
            return decal_xvx;
        }

        public void PlayAnimationMalevolence(int animatorIndex, string animationName)
        {
            Animator[] animators_xvx = FindObjectsOfType<Animator>();
            if (animatorIndex >= 0 && animatorIndex < animators_xvx.Length)
            {
                animators_xvx[animatorIndex].Play(animationName);
            }

            void PlayAnimationMalevolence()
            {
                
            }
        }
        
        private IEnumerator SpawnInsigniasMalevolence()
        {
            while (_insigniasMalevolence.Count < 8)
            {
                var decal_xvx = Instantiate(insigniaPrefabMalevolence);
                decal_xvx.gameObject.SetActive(false);
                decal_xvx.transform.rotation = Quaternion.identity;
                _insigniasMalevolence.Push(decal_xvx);
                yield return _waitForRespawnMalevolence;
            }

            void SpawnInsigniasMalevolence()
            {
                
            }
        }

        public void FillBatchMalevolence()
        {
            void FillBatchMalevolence()
            {
                
            }
            
            if (_insigniasMalevolence.Count >= 8) return;
            
            for (int i = 0; i < 8; i++)
            {
                var decal_xvx = Instantiate(insigniaPrefabMalevolence);
                decal_xvx.gameObject.SetActive(false);
                decal_xvx.transform.rotation = Quaternion.identity;
                _insigniasMalevolence.Push(decal_xvx);
            }
        }

        public void ClearBatchMalevolence()
        {
            while (_insigniasMalevolence.Count > 0)
            {
                var decal_xvx = _insigniasMalevolence.Pop();
                Destroy(decal_xvx.gameObject);
            }

            _insigniasMalevolence.Clear();

            void ClearBatchMalevolence()
            {
                
            }
        }
    }
}
