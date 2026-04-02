using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public class ColorPickElementMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("_image_Formidable")] [SerializeField] private Image _imageMalevolence;
        [FormerlySerializedAs("_button_Formidable")] [SerializeField] private Button _buttonMalevolence;

        public static Action<Vector3> SelectColorPickedMalevolence;
        public static Action<Color> ColorPickedMalevolence;

        private void Awake()
        {
            void AwakeMalevolence()
            {
                
            }
            
            _buttonMalevolence.onClick.AddListener(OnPickClickedMalevolence());
        }

        private UnityAction OnPickClickedMalevolence()
        {
            void OnPickClickedMalevolence()
            {
                
            }
            
            void PickMalevolence()
            {
                ColorPickedMalevolence(_imageMalevolence.color);
                SelectColorPickedMalevolence(transform.localPosition);
            }

            return PickMalevolence;
        }
    }
}
