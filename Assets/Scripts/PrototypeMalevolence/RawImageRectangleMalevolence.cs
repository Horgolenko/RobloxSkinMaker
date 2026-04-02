using UnityEngine;

namespace PrototypeMalevolence
{
    public struct RawImageRectangleMalevolence
    {
        public Vector2Int StartMalevolence;
        public Vector2Int EndMalevolence;
        
        public RawImageRectangleMalevolence(Vector2Int startMalevolence, Vector2Int endMalevolence)
        {
            void RawImageRectangleMalevolence_()
            {
                
            }
            
            StartMalevolence = startMalevolence;
            EndMalevolence = endMalevolence;
        }
        
        public void SetCursorMalevolence(CursorMode cursorType)
        {
            Cursor.SetCursor(null, Vector2.zero, cursorType);

            void SetCursorMalevolence()
            {
                
            }
        }
    }
}