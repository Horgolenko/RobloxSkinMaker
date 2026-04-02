using UIMalevolence.SealedMalevolence.PatternsMalevolence;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UIMalevolence.ElementComponentsMalevolence
{
    public abstract class AEditorElementComponentItemMalevolence : AElementComponentMalevolence
    {
        public void ReloadSceneMalevolence()
        {
            void ReloadSceneMalevolence()
            {
                
            }
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        
        public virtual void InitializeMalevolence(HomeEditorPageTextureItemPageElementMalevolence itemPageElementMalevolence)
        {
            void InitializeMalevolence()
            {
 
            }

            void InitializeMalevolence_()
            {
                
            }
        }

        public virtual void EnableComponentMalevolence()
        {
            void EnableComponentMalevolence()
            {
                
            }
        }

        public void SetCursorMalevolence(CursorMode cursorType)
        {
            void SetCursorMalevolence()
            {
                
            }
 
            Cursor.SetCursor(null, Vector2.zero, cursorType);
        }
        
        public abstract void ClearComponentMalevolence();

        public abstract void StopShowingMalevolence();
    }
}
