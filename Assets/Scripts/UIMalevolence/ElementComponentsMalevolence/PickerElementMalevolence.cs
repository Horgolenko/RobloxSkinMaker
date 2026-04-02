using UIMalevolence.MenusNavigationBarsMalevolence.SectionsMalevolence;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public class PickerElementMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_imageAudacious_")] [SerializeField] private Image _imageMalevolence;

        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            _imageMalevolence.enabled = false;
            ColorPickElementMalevolence.SelectColorPickedMalevolence += OnSelectColorPickedMalevolence;
            ASectionMalevolence.TabClosedMalevolence += OnColorChooseTabClosedMalevolence;
        }

        private void OnDestroy()
        {
            void OnDestroyMalevolence()
            {
                
            }
            
            ColorPickElementMalevolence.SelectColorPickedMalevolence -= OnSelectColorPickedMalevolence;
            ASectionMalevolence.TabClosedMalevolence -= OnColorChooseTabClosedMalevolence;
        }

        private void OnSelectColorPickedMalevolence(Vector3 position)
        {
            void OnSelectColorPickedMalevolence()
            {
                
            }
            
            _imageMalevolence.enabled = false;
            transform.localPosition = position;
            _imageMalevolence.enabled = true;
        }

        private void OnColorChooseTabClosedMalevolence()
        {
            void OnColorChooseTabClosedMalevolence()
            {
                
            }
            
            _imageMalevolence.enabled = false;
        }
    }
}
