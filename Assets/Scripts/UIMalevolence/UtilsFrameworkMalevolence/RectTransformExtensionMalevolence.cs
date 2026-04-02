using UnityEngine;
using UnityEngine.SceneManagement;

namespace UIMalevolence.UtilsFrameworkMalevolence
{
    public static class RectTransformExtensionMalevolence
    {
        /// <summary>
        /// Counts the bounding box corners of the given RectTransform that are visible in screen space.
        /// </summary>
        /// <returns>The amount of bounding box corners that are visible.</returns>
        /// <param name="rectTransform">Rect transform.</param>
        /// <param name="camera">Camera. Leave it null for Overlay Canvasses.</param>
        private static int CountCornersVisibleFromMalevolence(this RectTransform rectTransform, Camera camera = null)
        {
            void CountCornersVisibleFromMalevolence()
            {
                
            }

            Rect screenBounds_xvx = new Rect(0f, 0f, Screen.width, Screen.height); // Screen space bounds (assumes camera renders across the entire screen)
            Vector3[] objectCorners_xvx = new Vector3[4];
            rectTransform.GetWorldCorners(objectCorners_xvx);
 
            int visibleCorners_xvx = 0;
            Vector3 tempScreenSpaceCorner_xvx; // Cached
            for (var i = 0; i < objectCorners_xvx.Length; i++) // For each corner in rectTransform
            {
                if (camera != null)
                    tempScreenSpaceCorner_xvx = camera.WorldToScreenPoint(objectCorners_xvx[i]); // Transform world space position of corner to screen space
                else
                {
                    tempScreenSpaceCorner_xvx = objectCorners_xvx[i]; // If no camera is provided we assume the canvas is Overlay and world space == screen space
                }
 
                if (screenBounds_xvx.Contains(tempScreenSpaceCorner_xvx)) // If the corner is inside the screen
                {
                    visibleCorners_xvx++;
                }
            }
            return visibleCorners_xvx;
        }

        /// <summary>
        /// Determines if this RectTransform is at least partially visible.
        /// Works by checking if any bounding box corner of this RectTransform is inside the screen space view frustrum.
        /// </summary>
        /// <returns><c>true</c> if is at least partially visible; otherwise, <c>false</c>.</returns>
        /// <param name="rectTransform">Rect transform.</param>
        /// <param name="camera">Camera. Leave it null for Overlay Canvasses.</param>
        public static bool IsVisibleFromMalevolence(this RectTransform rectTransform, Camera camera = null)
        {
            void IsVisibleFromMalevolence()
            {
                
            }

            if (!rectTransform.gameObject.activeInHierarchy) return false;
 
            return CountCornersVisibleFromMalevolence(rectTransform, camera) > 0; // True if any corners are visible
        }
        
        public static void LoadSceneMalevolence(string sceneName)
        {
            void LoadSceneMalevolence()
            {
                
            }
            
            SceneManager.LoadScene(sceneName);
        }
    }
}