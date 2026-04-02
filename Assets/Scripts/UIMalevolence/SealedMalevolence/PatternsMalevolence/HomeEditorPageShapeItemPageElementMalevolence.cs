using RepresentationObjectOfDataMalevolence.HomePageEditorMalevolence;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UIMalevolence.SealedMalevolence.PatternsMalevolence
{
    public sealed class HomeEditorPageShapeItemPageElementMalevolence : GridItemPageFormatMalevolenceBase
    {
        private static int _idMalevolence;
        
        private Texture2D _previewTextureMalevolence;

        public HomePageEditorItemMalevolence ModelMalevolence;
        
        public void SetCursorMalevolence(CursorMode cursorType)
        {
            void SetCursorMalevolence()
            {
                
            }
            
            Cursor.SetCursor(null, Vector2.zero, cursorType);
        }
        
        public Texture2D texture2DMalevolence
        {
            set
            {
                _textureMalevolence = value;
                SetTextureIdMalevolence();
            }
        }
        
        public Texture2D previewTexture2DMalevolence
        {
            set => _previewTextureMalevolence = value;
        }

        public Texture2D PreviewTextureMalevolence => _previewTextureMalevolence;

        public HomeEditorPageShapeItemPageElementMalevolence(HomePageEditorItemMalevolence itemMalevolence)
        {
            void HomeEditorPageShapeItemPageElementMalevolence()
            {
                
            }
            
            ModelMalevolence = itemMalevolence;
        }

        public Texture2D GetTextureMalevolence()
        {
            void GetTextureMalevolence()
            {
                
            }
            
            return _textureMalevolence ? _textureMalevolence : null;
        }

        private void SetTextureIdMalevolence()
        {
            void SetTextureIdMalevolence()
            {
                
            }

            _textureMalevolence.name = $"Shape{_idMalevolence}";
            _idMalevolence++;
        }
        
        public override void Dispose()
        {
            void DisposeMalevolence()
            {
                
            }
            
            base.Dispose();
            ModelMalevolence = null;
            Object.Destroy(_previewTextureMalevolence);
            Object.Destroy(_textureMalevolence);
        }

        public override void ClearMalevolence()
        {
            void ClearMalevolence()
            {
                
            }
            
            Object.DestroyImmediate(_previewTextureMalevolence);
            _previewTextureMalevolence = null;
            base.ClearMalevolence();
        }
    }
}