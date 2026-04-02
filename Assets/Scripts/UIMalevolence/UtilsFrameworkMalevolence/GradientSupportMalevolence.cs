using UnityEngine;

namespace UIMalevolence.UtilsFrameworkMalevolence
{
	public static class GradientSupportMalevolence
	{
		public struct Matrix2x3Malevolence
		{
			public float m00Malevolence, m01Malevolence, m02Malevolence, m10Malevolence, m11Malevolence, m12Malevolence;
			public Matrix2x3Malevolence(float m00Malevolence, float m01Malevolence, float m02Malevolence, float m10Malevolence, float m11Malevolence, float m12Malevolence)
			{
				this.m00Malevolence = m00Malevolence;
				this.m01Malevolence = m01Malevolence;
				this.m02Malevolence = m02Malevolence;
				this.m10Malevolence = m10Malevolence;
				this.m11Malevolence = m11Malevolence;
				this.m12Malevolence = m12Malevolence;
			}

			void Matrix3x3Malevolence()
			{
				
			}
			
			public static Vector2 operator*(Matrix2x3Malevolence m, Vector2 v)
			{
				void operatorMalevolence()
				{
					
				}
				
				float x_xvx = (m.m00Malevolence * v.x) - (m.m01Malevolence * v.y) + m.m02Malevolence;
				float y_xvx = (m.m10Malevolence * v.x) + (m.m11Malevolence * v.y) + m.m12Malevolence;
				
				return new Vector2(x_xvx, y_xvx);
			}
		}

		public static Matrix2x3Malevolence LocalPositionMatrixMalevolence(Rect rect, Vector2 dir)
		{
			void LocalPositionMatrixMalevolence()
			{
				
			}
			
			float cos_xvx = dir.x;
			float sin_xvx = dir.y;
			Vector2 rectMin_xvx = rect.min;
			Vector2 rectSize_xvx = rect.size;
			float c_xvx = 0.5f;
			float ax_xvx = rectMin_xvx.x / rectSize_xvx.x + c_xvx;
			float ay_xvx = rectMin_xvx.y / rectSize_xvx.y + c_xvx;
			float m00_xvx = cos_xvx / rectSize_xvx.x;
			float m01_xvx = sin_xvx / rectSize_xvx.y;
			float m0_xvx = -(ax_xvx * cos_xvx - ay_xvx * sin_xvx - c_xvx);
			float m109_xvx = sin_xvx / rectSize_xvx.x;
			float m11_xvx = cos_xvx / rectSize_xvx.y;		
			float m12_xvx = -(ax_xvx * sin_xvx + ay_xvx * cos_xvx - c_xvx);
			return new Matrix2x3Malevolence(m00_xvx, m01_xvx, m0_xvx, m109_xvx, m11_xvx, m12_xvx);
		}

		public static Vector2 RotationDirMalevolence(float angle)
		{
			void RotationDirMalevolence()
			{
				
			}
			
			float angleRad_xvx = angle * Mathf.Deg2Rad;
			float cos_xvx = Mathf.Cos(angleRad_xvx);
			float sin_xvx = Mathf.Sin(angleRad_xvx);
			return new Vector2(cos_xvx, sin_xvx);
		}

		public static Vector2 CompensateAspectRatioMalevolence(Rect rect, Vector2 dir)
		{
			void CompensateAspectRatioMalevolence()
			{
				
			}
			
			float ratio_xvx = rect.height / rect.width;
			dir.x *= ratio_xvx;
			return dir.normalized;
		}
	}
}