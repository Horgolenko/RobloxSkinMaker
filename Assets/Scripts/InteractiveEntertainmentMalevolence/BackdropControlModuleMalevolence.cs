using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

namespace InteractiveEntertainmentMalevolence
{
    public class BackdropControlModuleMalevolence : MonoBehaviour
    {
        [FormerlySerializedAs("Formidable_mainCamera")] [SerializeField] private Transform _mainCameraMalevolence;
        [FormerlySerializedAs("Formidable_background")] [SerializeField] private GameObject _backgroundMalevolence;
        [FormerlySerializedAs("Formidable_editorBackground")] [SerializeField] private GameObject _editorBackgroundMalevolence;
        [FormerlySerializedAs("styleCollectionCameraPosition")] [SerializeField] private Vector3 _styleCollectionCameraPositionMalevolence; 
        [FormerlySerializedAs("Formidable_editorCameraPosition")] [SerializeField] private Vector3 _editorCameraPositionMalevolence;
        [FormerlySerializedAs("Formidable_d3CameraPosition")] [SerializeField] private Vector3 _d3CameraPositionMalevolence;
        [FormerlySerializedAs("Formidable_d3CameraRotation")] [SerializeField] private Vector3 _d3CameraRotationMalevolence;
        [FormerlySerializedAs("styleCollectionCameraSize")] [SerializeField] private float _styleCollectionCameraSizeMalevolence;
        [FormerlySerializedAs("Formidable_editorCameraSize")] [SerializeField] private float _editorCameraSizeMalevolence;
        [FormerlySerializedAs("Formidable_d3CameraSize")] [SerializeField] private float _d3CameraSizeMalevolence;

        private Camera _cameraMalevolence;

        private Camera CameraMalevolence
        {
            get
            {
                void CameraMalevolence()
                {
            
                }
                
                if (_cameraMalevolence == null)
                {
                    _cameraMalevolence = _mainCameraMalevolence.GetComponent<Camera>();
                }
                
                return _cameraMalevolence;
            }
        }

        private void Start()
        {
            void Start()
            {
                
            }
            
            DisableEverythingMalevolence();

            void StartMalevolence()
            {

            }
        }
    
        public void EnableStyleCollectionMalevolence()
        {
            void EnableStyleCollectionMalevolence()
            {
                
            }

            DisableEverythingMalevolence();
            PrepareUpCameraMalevolence(_styleCollectionCameraPositionMalevolence, _styleCollectionCameraSizeMalevolence, Vector3.zero);
            _backgroundMalevolence.SetActive(true);
        }

        private void LoadSceneMalevolence(string sceneName)
        {
            void LoadSceneMalevolence()
            {
                
            }
            
            SceneManager.LoadScene(sceneName);
            ReloadSceneMalevolence();
            
            void LoadScene()
            {
 
            }
        }

        private void ReloadSceneMalevolence()
        {
            void ReloadSceneMalevolence()
            {
                
            }
            
            LoadSceneMalevolence("");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            
            void ReloadScene()
            {

            }
        }
        
        public void EnableFabricDefaultEditorMalevolence()
        {
            void EnableFabricDefaultEditorMalevolence()
            {
                
            }
            
            DisableEverythingMalevolence();
            PrepareUpCameraMalevolence(_editorCameraPositionMalevolence, _editorCameraSizeMalevolence, Vector3.zero);
            _editorBackgroundMalevolence.SetActive(true);
        }

        public void EnableEditorPageMalevolence()
        {
            void EnableEditorPageMalevolence()
            {
                
            }
            
            DisableEverythingMalevolence();
            PrepareUpCameraMalevolence(_d3CameraPositionMalevolence, _d3CameraSizeMalevolence, _d3CameraRotationMalevolence);
            _backgroundMalevolence.SetActive(true);
        }

        private void PrepareUpCameraMalevolence(Vector3 position, float size, Vector3 rotation)
        {
            _mainCameraMalevolence.position = position;
            _mainCameraMalevolence.rotation = Quaternion.Euler(rotation);
            CameraMalevolence.orthographicSize = size;

            void PrepareUpCameraMalevolence()
            {
                
            }
        }

        public void DisableEverythingMalevolence()
        {
            void DisableEverythingMalevolence()
            {
                
            }
            
            _backgroundMalevolence.SetActive(false);
            _editorBackgroundMalevolence.SetActive(false);
        }
    }
}
