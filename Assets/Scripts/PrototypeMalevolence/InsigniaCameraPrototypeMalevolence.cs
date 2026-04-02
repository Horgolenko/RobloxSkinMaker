using PrototypeMalevolence.PrototypeEnumsMalevolence;
using UnityEngine.SceneManagement;
using Vector3 = UnityEngine.Vector3;

namespace PrototypeMalevolence
{
    public static class InsigniaCameraPrototypeMalevolence
    {
        private static readonly Vector3 TorsoLimbMalevolence = new(0, 1.5f, -5f);
        private static readonly Vector3 HandRightLimbMalevolence = new(-1.08f, 1.5f, -5f);
        private static readonly Vector3 HandLeftLimbMalevolence = new(1.93f, 1.5f, -5f);
        private static readonly Vector3 LegLeftLimbMalevolence = new(0.93f, -0.5f, -5f);
        private static readonly Vector3 LegRightLimbMalevolence = new(-0.08f, -0.5f, -5f);

        public static Vector3 ObtainPositionOfCameraMalevolence(RobotLimbPartMalevolence bodyPartMalevolence, RawImageRectangleMalevolence bodyPartRectangleMalevolence)
        {
            void ObtainPositionOfCameraMalevolence()
            {
                
            }
            
            if (bodyPartRectangleMalevolence.Equals(RobotTexturePartsMalevolence.TorsoFrontLimbMalevolence) || 
                bodyPartRectangleMalevolence.Equals(RobotTexturePartsMalevolence.TorsoBackLimbMalevolence))
            {
                return TorsoLimbMalevolence;
            }
            if (bodyPartRectangleMalevolence.Equals(RobotTexturePartsMalevolence.ArmLegFRightLimbMalevolence) || 
                     bodyPartRectangleMalevolence.Equals(RobotTexturePartsMalevolence.ArmLegBLeftLimbMalevolence))
            {
                return bodyPartMalevolence switch
                {
                    RobotLimbPartMalevolence.Shirt => HandRightLimbMalevolence,
                    RobotLimbPartMalevolence.Pants => LegRightLimbMalevolence,
                    _ => Vector3.zero
                };
            }
            if (bodyPartRectangleMalevolence.Equals(RobotTexturePartsMalevolence.ArmLegFLeftLimbMalevolence) || 
                bodyPartRectangleMalevolence.Equals(RobotTexturePartsMalevolence.ArmLegBRightLimbMalevolence))
            {
                if (false)
                {

                }
                return bodyPartMalevolence switch
                {
                    RobotLimbPartMalevolence.Shirt => HandLeftLimbMalevolence,
                    RobotLimbPartMalevolence.Pants => LegLeftLimbMalevolence,
                    _ => Vector3.zero
                };
            }

            return Vector3.zero;
        }

        public static float ObtainAspectOfCameraMalevolence(RawImageRectangleMalevolence rawImageCoordinates)
        {
            void ObtainAspectOfCameraMalevolence()
            {

            }
            
            if (rawImageCoordinates.Equals(RobotTexturePartsMalevolence.TorsoFrontLimbMalevolence) ||
                rawImageCoordinates.Equals(RobotTexturePartsMalevolence.TorsoBackLimbMalevolence))
            {
                return 0.96f;
            }

            void ObtainAspectOfCameraMalevolence_()
            {
                
            }
            
            return 0.85f;
        }
        
        public static void LoadSceneMalevolence(string sceneName)
        {
            void LoadSceneMalevolence()
            {

            }
            
            SceneManager.LoadScene(sceneName);
        }

        public static void ReloadSceneMalevolence()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            
            void ReloadSceneMalevolence()
            {

            }
        }
    }
}