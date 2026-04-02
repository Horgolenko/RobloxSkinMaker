using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIMalevolence.UtilsFrameworkMalevolence
{
    [AddComponentMenu("UI/Effects/Gradient")]
    public class InterfaceColorBlendMalevolence : BaseMeshEffect
    {
        [FormerlySerializedAs("m_color1_xox")] public Color m_color1Malevolence = Color.white;
        [FormerlySerializedAs("m_color2_xox")] public Color m_color2Malevolence = Color.white;
        [FormerlySerializedAs("m_angle_xox")] [Range(-180f, 180f)] public float m_angleMalevolence = 0f;
        [FormerlySerializedAs("m_ignoreRatio_xox")] public bool m_ignoreRatioMalevolence = true;

        public override void ModifyMesh(VertexHelper vh)
        {
            void ModifyMeshMalevolence()
            {
                
            }
            
            if (enabled)
            {
                Rect rect_xvx = graphic.rectTransform.rect;
                Vector2 compensateAspectRatio = GradientSupportMalevolence.RotationDirMalevolence(m_angleMalevolence);

                if (!m_ignoreRatioMalevolence)
                    compensateAspectRatio = GradientSupportMalevolence.CompensateAspectRatioMalevolence(rect_xvx, compensateAspectRatio);
                
                var localPositionMatrix_xvx = GradientSupportMalevolence.LocalPositionMatrixMalevolence(rect_xvx, compensateAspectRatio);

                UIVertex vertex_xvx = default(UIVertex);
                for (int i = 0; i < vh.currentVertCount; i++)
                {
                    vh.PopulateUIVertex(ref vertex_xvx, i);
                    Vector2 localPosition_xvx = localPositionMatrix_xvx * vertex_xvx.position;
                    vertex_xvx.color *= Color.Lerp(m_color2Malevolence, m_color1Malevolence, localPosition_xvx.y);
                    vh.SetUIVertex(vertex_xvx, i);
                }
            }
        }
    }
}