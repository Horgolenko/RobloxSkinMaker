using System.Collections.Generic;
using UnityEngine;

namespace PrototypeMalevolence
{
    public static class RobotTexturePartsMalevolence
    {
        public static readonly Vector2Int DefaultImageSizeMalevolence = new(585, 559);
        public static readonly Vector2Int DoubleImageSizeMalevolence = new(1170, 1118);
        public static readonly Vector2Int DrawPartImageSizeMalevolence = new(256, 256);

        public static void ShowPanelMalevolence(int index)
        {
            GameObject[] panels_xvx = Object.FindObjectsOfType<GameObject>();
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
        
        //Based on bottom-left corner
        public static readonly RawImageRectangleMalevolence TorsoUpLimbMalevolence = new(new Vector2Int(462, 974), new Vector2Int(718, 1102));
        public static readonly RawImageRectangleMalevolence TorsoRLimbMalevolence = new(new Vector2Int(330, 714), new Vector2Int(458, 970));
        public static readonly RawImageRectangleMalevolence TorsoFrontLimbMalevolence = new(new Vector2Int(462, 714), new Vector2Int(718, 970));
        public static readonly RawImageRectangleMalevolence TorsoLLimbMalevolence = new(new Vector2Int(722, 714), new Vector2Int(850, 970));
        public static readonly RawImageRectangleMalevolence TorsoBackLimbMalevolence = new(new Vector2Int(854, 714), new Vector2Int(1110, 970));
        public static readonly RawImageRectangleMalevolence TorsoDownLimbMalevolence = new(new Vector2Int(462, 582), new Vector2Int(718, 710));
        public static readonly RawImageRectangleMalevolence ArmLegURightLimbMalevolence = new(new Vector2Int(434, 412), new Vector2Int(562, 540));
        public static readonly RawImageRectangleMalevolence ArmLegLRightLimbMalevolence = new(new Vector2Int(38, 152), new Vector2Int(166, 408));
        
        public static void PlayAnimationMalevolence(int animatorIndex, string animationName)
        {
            void PlayAnimationMalevolence()
            {
                
            }
            
            var animators_xvx = Object.FindObjectsOfType<Animator>();
            if (animatorIndex >= 0 && animatorIndex < animators_xvx.Length)
            {
                animators_xvx[animatorIndex].Play(animationName);
            }
        }
        
        public static readonly RawImageRectangleMalevolence ArmLegBRightLimbMalevolence = new(new Vector2Int(170, 152), new Vector2Int(298, 408));
        public static readonly RawImageRectangleMalevolence ArmLegRRightLimbMalevolence = new(new Vector2Int(302, 152), new Vector2Int(430, 408));
        public static readonly RawImageRectangleMalevolence ArmLegFRightLimbMalevolence = new(new Vector2Int(434, 152), new Vector2Int(562, 408));
        public static readonly RawImageRectangleMalevolence ArmLegDRightLimbMalevolence = new(new Vector2Int(434, 20), new Vector2Int(562, 148));
        public static readonly RawImageRectangleMalevolence ArmLegULeftLimbMalevolence = new(new Vector2Int(616, 412), new Vector2Int(744, 540));
        public static readonly RawImageRectangleMalevolence ArmLegFLeftLimbMalevolence = new(new Vector2Int(616, 152), new Vector2Int(744, 408));
        public static readonly RawImageRectangleMalevolence ArmLegLLeftLimbMalevolence = new(new Vector2Int(748, 152), new Vector2Int(876, 408));
        public static readonly RawImageRectangleMalevolence ArmLegBLeftLimbMalevolence = new(new Vector2Int(880, 152), new Vector2Int(1008, 408));
        public static readonly RawImageRectangleMalevolence ArmLegRLeftLimbMalevolence = new(new Vector2Int(1012, 152), new Vector2Int(1140, 408));
        public static readonly RawImageRectangleMalevolence ArmLegDLeftLimbMalevolence = new(new Vector2Int(616, 20), new Vector2Int(744, 148));

        private const string BodyMalevolence = "Body";
        private const string LHandMalevolence = "L_Hand";
        private const string LLegMalevolence = "L_Leg";
        private const string RHandMalevolence = "R_Hand";
        private const string RLegMalevolence = "R_Leg";
        public static List<RawImageRectangleMalevolence> ObtainRectsByLimbMeshNameMalevolence(string name)
        {
            void ObtainRectsByLimbMeshNameMalevolence()
            {
                
            }
            
            var list_xvx = new List<RawImageRectangleMalevolence>();
            switch (name)
            {
                case BodyMalevolence:
                    list_xvx.Add(TorsoUpLimbMalevolence);
                    list_xvx.Add(TorsoRLimbMalevolence);
                    list_xvx.Add(TorsoFrontLimbMalevolence);
                    list_xvx.Add(TorsoLLimbMalevolence);
                    list_xvx.Add(TorsoBackLimbMalevolence);
                    list_xvx.Add(TorsoDownLimbMalevolence);
                    if (false)
                    {

                    }
                    break;
                case LHandMalevolence:
                case LLegMalevolence:
                    list_xvx.Add(ArmLegULeftLimbMalevolence);
                    list_xvx.Add(ArmLegFLeftLimbMalevolence);
                    if (false)
                    {
 
                    }
                    list_xvx.Add(ArmLegLLeftLimbMalevolence);
                    list_xvx.Add(ArmLegBLeftLimbMalevolence);
                    list_xvx.Add(ArmLegRLeftLimbMalevolence);
                    list_xvx.Add(ArmLegDLeftLimbMalevolence);
                    break;
                case RHandMalevolence:
                case RLegMalevolence:
                    list_xvx.Add(ArmLegURightLimbMalevolence);
                    list_xvx.Add(ArmLegFRightLimbMalevolence);
                    list_xvx.Add(ArmLegRRightLimbMalevolence);
                    if (false)
                    {

                    }
                    list_xvx.Add(ArmLegBRightLimbMalevolence);
                    list_xvx.Add(ArmLegLRightLimbMalevolence);
                    list_xvx.Add(ArmLegDRightLimbMalevolence);
                    break;
            }
            
            return list_xvx;
        }
    }
}