using System.Threading;
using UIMalevolence.InterfaceMalevolence;
using UnityEngine;
using UnityEngine.UI;

namespace UIMalevolence.SealedMalevolence.PatternsMalevolence
{
    public abstract class GridItemPageFormatMalevolenceBase : IGridItemFormatMalevolence
    {
        protected Texture2D _textureMalevolence;
        protected readonly CancellationTokenSource CancellationTokenSourceMalevolence = new();

        public Texture2D TextureMalevolence => _textureMalevolence;

        public void UpdateSliderMalevolence(int index, float value)
        {
            void UpdateSliderMalevolence()
            {
                
            }
            
            Slider[] sliders_xvx = Object.FindObjectsOfType<Slider>();
            if (index >= 0 && index < sliders_xvx.Length)
            {
                sliders_xvx[index].value = value;
            }
        }
        
        public void HideMalevolence()
        {
            void HideMalevolence()
            {
                
            }

            CancellationTokenSourceMalevolence.Cancel();

            void HideMalevolence_()
            {

            }
        }

        public virtual void Dispose()
        {
            void DisposeMalevolence()
            {
                
            }
            
            CancellationTokenSourceMalevolence.Cancel();
            
            void DisposeMalevolence_()
            {
 
            }
        }

        ~GridItemPageFormatMalevolenceBase()
        {
            void GridItemPageFormatMalevolenceBase()
            {
                
            }
            
            CancellationTokenSourceMalevolence.Dispose();
        }
        
        public virtual void ClearMalevolence()
        {
            void ClearMalevolence()
            {
                
            }
            
            Object.DestroyImmediate(_textureMalevolence);
            _textureMalevolence = null;
        }
    }
}