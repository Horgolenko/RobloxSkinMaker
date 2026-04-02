// Made with Amplify Shader Editor v1.9.2.2
// Available at the Unity Asset Store - http://u3d.as/y3X 
Shader "RobotEditor"
{
	Properties
	{
		_MainTex("MainTex", 2D) = "white" {}
		_Destination("Destination", 2D) = "white" {}
		_Cloth("Cloth", 2D) = "black" {}
		_Decals("Decals", 2D) = "black" {}
		_Borders("Borders", 2D) = "black" {}
		_BorderColor("BorderColor", Color) = (0.1886792,0.1886792,0.1886792,1)
		_Mask("Mask", 2D) = "black" {}
		_MaskPreviewColor("MaskPreviewColor", Color) = (1,1,1,1)
		_AnimationProgress("AnimationProgress", Float) = 0.39
		_ClickWorldPosition("ClickWorldPosition", Vector) = (0,0,0,0)
		_DestinationAlpha("DestinationAlpha", Range( 0 , 1)) = 1
		_MaskAlpha("MaskAlpha", Float) = 0.9
		[HideInInspector] _texcoord( "", 2D ) = "white" {}

	}
	
	SubShader
	{
		
		
		Tags { "RenderType"="Opaque" }
	LOD 100

		CGINCLUDE
		#pragma target 3.0
		ENDCG
		Blend Off
		AlphaToMask Off
		Cull Back
		ColorMask RGBA
		ZWrite On
		ZTest LEqual
		Offset 0 , 0
		
		
		
		Pass
		{
			Name "Unlit"

			CGPROGRAM

			

			#ifndef UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX
			//only defining to not throw compilation error over Unity 5.5
			#define UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input)
			#endif
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_instancing
			#include "UnityCG.cginc"
			#define ASE_NEEDS_FRAG_WORLD_POSITION


			struct appdata
			{
				float4 vertex : POSITION;
				float4 color : COLOR;
				float4 ase_texcoord : TEXCOORD0;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};
			
			struct v2f
			{
				float4 vertex : SV_POSITION;
				#ifdef ASE_NEEDS_FRAG_WORLD_POSITION
				float3 worldPos : TEXCOORD0;
				#endif
				float4 ase_texcoord1 : TEXCOORD1;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};

			uniform float4 _MaskPreviewColor;
			uniform sampler2D _Mask;
			uniform sampler2D _Destination;
			uniform float4 _Destination_ST;
			uniform sampler2D _MainTex;
			uniform float4 _MainTex_ST;
			uniform float _DestinationAlpha;
			uniform float _AnimationProgress;
			uniform float3 _ClickWorldPosition;
			uniform float4 _Mask_ST;
			uniform float _MaskAlpha;
			uniform sampler2D _Decals;
			uniform float4 _Decals_ST;
			uniform sampler2D _Cloth;
			uniform float4 _Cloth_ST;
			uniform sampler2D _Borders;
			uniform float4 _Borders_ST;
			uniform float4 _BorderColor;

			
			v2f vert ( appdata v )
			{
				v2f o;
				UNITY_SETUP_INSTANCE_ID(v);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
				UNITY_TRANSFER_INSTANCE_ID(v, o);

				o.ase_texcoord1.xy = v.ase_texcoord.xy;
				
				//setting value to unused interpolator channels and avoid initialization warnings
				o.ase_texcoord1.zw = 0;
				float3 vertexValue = float3(0, 0, 0);
				#if ASE_ABSOLUTE_VERTEX_POS
				vertexValue = v.vertex.xyz;
				#endif
				vertexValue = vertexValue;
				#if ASE_ABSOLUTE_VERTEX_POS
				v.vertex.xyz = vertexValue;
				#else
				v.vertex.xyz += vertexValue;
				#endif
				o.vertex = UnityObjectToClipPos(v.vertex);

				#ifdef ASE_NEEDS_FRAG_WORLD_POSITION
				o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				#endif
				return o;
			}
			
			fixed4 frag (v2f i ) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID(i);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
				fixed4 finalColor;
				#ifdef ASE_NEEDS_FRAG_WORLD_POSITION
				float3 WorldPosition = i.worldPos;
				#endif
				float2 texCoord27 = i.ase_texcoord1.xy * float2( 1,1 ) + float2( 0,0 );
				float4 tex2DNode22 = tex2D( _Mask, texCoord27 );
				float2 appendResult38 = (float2(( texCoord27.x + 0.0005 ) , ( texCoord27.y + 0.0005 )));
				float2 appendResult39 = (float2(( texCoord27.x + -0.0005 ) , ( texCoord27.y + -0.0005 )));
				float2 appendResult40 = (float2(( texCoord27.x + -0.0005 ) , ( texCoord27.y + 0.0005 )));
				float2 appendResult41 = (float2(( texCoord27.x + 0.0005 ) , ( texCoord27.y + -0.0005 )));
				float2 appendResult67 = (float2(( texCoord27.x + 0.0005 ) , ( texCoord27.y + 0.0 )));
				float2 appendResult66 = (float2(( texCoord27.x + -0.0005 ) , ( texCoord27.y + 0.0 )));
				float2 appendResult65 = (float2(( texCoord27.x + 0.0 ) , ( texCoord27.y + 0.0005 )));
				float2 appendResult64 = (float2(( texCoord27.x + 0.0 ) , ( texCoord27.y + -0.0005 )));
				float temp_output_123_0 = pow( abs( ( tex2DNode22.r - ( ( tex2D( _Mask, appendResult38 ).r + tex2D( _Mask, appendResult39 ).r + tex2D( _Mask, appendResult40 ).r + tex2D( _Mask, appendResult41 ).r + tex2D( _Mask, appendResult67 ).r + tex2D( _Mask, appendResult66 ).r + tex2D( _Mask, appendResult65 ).r + tex2D( _Mask, appendResult64 ).r ) / 8.0 ) ) ) , 0.5 );
				float2 uv_Destination = i.ase_texcoord1.xy * _Destination_ST.xy + _Destination_ST.zw;
				float2 uv_MainTex = i.ase_texcoord1.xy * _MainTex_ST.xy + _MainTex_ST.zw;
				float2 uv_Mask = i.ase_texcoord1.xy * _Mask_ST.xy + _Mask_ST.zw;
				float3 lerpResult12 = lerp( (tex2D( _Destination, uv_Destination )).rgb , (tex2D( _MainTex, uv_MainTex )).rgb , ( ( 1.0 - _DestinationAlpha ) + ( step( _AnimationProgress , distance( _ClickWorldPosition , WorldPosition ) ) * ( 1.0 - ceil( abs( ( 1.0 - tex2D( _Mask, uv_Mask ).r ) ) ) ) ) ));
				float3 lerpResult127 = lerp( ( (_MaskPreviewColor).rgb * temp_output_123_0 ) , lerpResult12 , ( 1.0 - temp_output_123_0 ));
				float3 lerpResult163 = lerp( lerpResult127 , float3( 0,0,0 ) , ( tex2DNode22.r - _MaskAlpha ));
				float2 uv_Decals = i.ase_texcoord1.xy * _Decals_ST.xy + _Decals_ST.zw;
				float4 tex2DNode146 = tex2D( _Decals, uv_Decals );
				float3 lerpResult251 = lerp( lerpResult163 , (tex2DNode146).rgb , tex2DNode146.a);
				float2 uv_Cloth = i.ase_texcoord1.xy * _Cloth_ST.xy + _Cloth_ST.zw;
				float4 tex2DNode19 = tex2D( _Cloth, uv_Cloth );
				float3 lerpResult76 = lerp( lerpResult251 , (tex2DNode19).rgb , tex2DNode19.a);
				float2 uv_Borders = i.ase_texcoord1.xy * _Borders_ST.xy + _Borders_ST.zw;
				float4 tex2DNode153 = tex2D( _Borders, uv_Borders );
				float3 lerpResult155 = lerp( lerpResult76 , (( tex2DNode153 * _BorderColor )).rgb , tex2DNode153.a);
				
				
				finalColor = float4( lerpResult155 , 0.0 );
				return finalColor;
			}
			ENDCG
		}
	}
	CustomEditor "ASEMaterialInspector"
	
	Fallback Off
}
/*ASEBEGIN
Version=19202
Node;AmplifyShaderEditor.CommentaryNode;156;476.0858,1246.775;Inherit;False;1275.538;459.0226;Borders;5;154;158;157;153;155;;1,1,1,1;0;0
Node;AmplifyShaderEditor.CommentaryNode;152;374.0823,312.9678;Inherit;False;1087.295;450.0359;Cloth;3;245;19;76;;1,1,1,1;0;0
Node;AmplifyShaderEditor.CommentaryNode;150;-69.83869,-195.6387;Inherit;False;1171.024;475.879;Decals;3;251;147;146;;1,1,1,1;0;0
Node;AmplifyShaderEditor.SimpleAddOpNode;30;-2890.394,-780.244;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;31;-2893.244,-689.0094;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;32;-2894.67,-572.1148;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;33;-2897.521,-480.8805;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;34;-2893.245,-379.6668;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;35;-2896.096,-288.4323;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;36;-2897.521,-190.0696;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;37;-2898.947,-98.83499;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.DynamicAppendNode;41;-2707.924,-140.1758;Inherit;False;FLOAT2;4;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;3;FLOAT;0;False;1;FLOAT2;0
Node;AmplifyShaderEditor.DynamicAppendNode;40;-2706.498,-319.7942;Inherit;False;FLOAT2;4;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;3;FLOAT;0;False;1;FLOAT2;0
Node;AmplifyShaderEditor.DynamicAppendNode;39;-2709.349,-525.0724;Inherit;False;FLOAT2;4;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;3;FLOAT;0;False;1;FLOAT2;0
Node;AmplifyShaderEditor.DynamicAppendNode;38;-2705.073,-726.0737;Inherit;False;FLOAT2;4;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;3;FLOAT;0;False;1;FLOAT2;0
Node;AmplifyShaderEditor.SamplerNode;24;-2455.518,-574.9655;Inherit;True;Property;_Mask2;_Mask;6;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Instance;22;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SamplerNode;25;-2454.092,-378.241;Inherit;True;Property;_Mask3;_Mask;6;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Instance;22;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SamplerNode;26;-2449.815,-185.7928;Inherit;True;Property;_Mask4;_Mask;6;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Instance;22;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SimpleAddOpNode;56;-2897.509,26.66261;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;57;-2900.359,117.8973;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;58;-2901.785,234.7918;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;59;-2904.636,326.0262;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;60;-2900.36,427.2398;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;61;-2903.211,518.4745;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;62;-2904.636,616.8373;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;63;-2906.062,708.0719;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.DynamicAppendNode;64;-2715.039,666.7311;Inherit;False;FLOAT2;4;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;3;FLOAT;0;False;1;FLOAT2;0
Node;AmplifyShaderEditor.DynamicAppendNode;65;-2713.613,487.1126;Inherit;False;FLOAT2;4;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;3;FLOAT;0;False;1;FLOAT2;0
Node;AmplifyShaderEditor.DynamicAppendNode;66;-2716.464,281.8343;Inherit;False;FLOAT2;4;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;3;FLOAT;0;False;1;FLOAT2;0
Node;AmplifyShaderEditor.DynamicAppendNode;67;-2712.188,80.83292;Inherit;False;FLOAT2;4;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;3;FLOAT;0;False;1;FLOAT2;0
Node;AmplifyShaderEditor.SamplerNode;68;-2465.484,39.49282;Inherit;True;Property;_Mask5;_Mask;6;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Instance;22;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SamplerNode;69;-2462.633,231.9411;Inherit;True;Property;_Mask6;_Mask;6;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Instance;22;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SamplerNode;70;-2461.207,428.6656;Inherit;True;Property;_Mask7;_Mask;6;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Instance;22;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SamplerNode;71;-2456.93,621.1141;Inherit;True;Property;_Mask8;_Mask;6;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Instance;22;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SamplerNode;22;-2458.729,-963.2498;Inherit;True;Property;_Mask;Mask;6;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;black;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SamplerNode;23;-2458.369,-767.4138;Inherit;True;Property;_Mask1;_Mask;6;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Instance;22;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.StepOpNode;13;-836.395,-218.1099;Inherit;True;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.DistanceOpNode;9;-1096.575,-142.6347;Inherit;False;2;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;1;FLOAT;0
Node;AmplifyShaderEditor.ComponentMaskNode;77;-1456.538,205.7609;Inherit;False;True;True;True;False;1;0;COLOR;0,0,0,0;False;1;FLOAT3;0
Node;AmplifyShaderEditor.SamplerNode;2;-1782.579,226.8053;Inherit;True;Property;_SourceTexture;SourceTexture;1;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.WorldPosInputsNode;94;-1742.885,-110.8482;Inherit;False;0;4;FLOAT3;0;FLOAT;1;FLOAT;2;FLOAT;3
Node;AmplifyShaderEditor.Vector3Node;93;-1767.947,-285.9832;Inherit;False;Property;_ClickWorldPosition;ClickWorldPosition;10;0;Create;True;0;0;0;False;0;False;0,0,0;0,0,0;0;4;FLOAT3;0;FLOAT;1;FLOAT;2;FLOAT;3
Node;AmplifyShaderEditor.Vector2Node;6;-1672.815,545.6811;Inherit;False;Property;_ClickPoint;ClickPoint;8;0;Create;True;0;0;0;False;0;False;0.46,0.48;0,0;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.SimpleSubtractOpNode;47;-1603.994,-727.4178;Inherit;True;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;28;-2035.958,-402.5812;Inherit;False;8;8;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;3;FLOAT;0;False;4;FLOAT;0;False;5;FLOAT;0;False;6;FLOAT;0;False;7;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleDivideOpNode;45;-1848.594,-633.3575;Inherit;True;2;0;FLOAT;0;False;1;FLOAT;8;False;1;FLOAT;0
Node;AmplifyShaderEditor.AbsOpNode;48;-1363.451,-732.6724;Inherit;True;1;0;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.ColorNode;74;-354.0195,-987.5412;Inherit;False;Property;_MaskPreviewColor;MaskPreviewColor;7;0;Create;True;0;0;0;False;0;False;1,1,1,1;0,0.8078431,1,1;True;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.ComponentMaskNode;80;-102.1518,-918.7844;Inherit;False;True;True;True;False;1;0;COLOR;0,0,0,0;False;1;FLOAT3;0
Node;AmplifyShaderEditor.SamplerNode;153;509.1631,1298.993;Inherit;True;Property;_Borders;Borders;4;0;Create;True;0;0;0;False;0;False;-1;c9c92714d055f6f4eb296e0287256f95;c9c92714d055f6f4eb296e0287256f95;True;0;False;black;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SimpleSubtractOpNode;85;-1060.867,470.8111;Inherit;True;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.AbsOpNode;88;-851.2418,468.1266;Inherit;True;1;0;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.CeilOpNode;86;-678.6212,369.0409;Inherit;True;1;0;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SamplerNode;82;-1368.942,611.2566;Inherit;True;Property;_Mask10;_Mask;6;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Instance;22;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.PowerNode;123;-1108.05,-736.1829;Inherit;True;False;2;0;FLOAT;0;False;1;FLOAT;0.5;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;75;220.2858,-920.8498;Inherit;True;2;2;0;FLOAT3;0,0,0;False;1;FLOAT;0;False;1;FLOAT3;0
Node;AmplifyShaderEditor.ComponentMaskNode;154;1075.662,1303.193;Inherit;False;True;True;True;False;1;0;COLOR;0,0,0,0;False;1;FLOAT3;0
Node;AmplifyShaderEditor.RangedFloatNode;7;-1772.411,-397.2778;Inherit;False;Property;_AnimationProgress;AnimationProgress;9;0;Create;True;0;0;0;False;0;False;0.39;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.ComponentMaskNode;78;-733.3812,-498.8474;Inherit;False;True;True;True;False;1;0;COLOR;0,0,0,0;False;1;FLOAT3;0
Node;AmplifyShaderEditor.OneMinusNode;145;-296.2314,-542.2302;Inherit;False;1;0;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.OneMinusNode;169;-573.5098,-319.8352;Inherit;False;1;0;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.OneMinusNode;89;-647.7174,132.4368;Inherit;False;1;0;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;87;-558.7314,-204.9817;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;173;-307.4918,-221.2679;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.LerpOp;127;305.7791,-489.3956;Inherit;True;3;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT;0.3679245;False;1;FLOAT3;0
Node;AmplifyShaderEditor.SimpleSubtractOpNode;164;-98.61109,-757.3223;Inherit;False;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.ColorNode;157;550.9006,1492.627;Inherit;False;Property;_BorderColor;BorderColor;5;0;Create;True;0;0;0;False;0;False;0.1886792,0.1886792,0.1886792,1;0.1882353,0.1882353,0.1882353,1;True;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;158;874.8002,1305.425;Inherit;False;2;2;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.TexturePropertyNode;10;-2070.769,217.4298;Inherit;True;Property;_MainTex;MainTex;0;0;Create;True;0;0;0;False;0;False;None;85ea1fbf5d49ade4e8b7926d064515ba;False;white;Auto;Texture2D;-1;0;2;SAMPLER2D;0;SAMPLERSTATE;1
Node;AmplifyShaderEditor.RangedFloatNode;42;-3685.319,-116.6102;Inherit;False;Constant;_Offset;Offset;15;0;Create;True;0;0;0;False;0;False;0.0005;0.01;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.NegateNode;43;-3471.948,118.2036;Inherit;False;1;0;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.TextureCoordinatesNode;27;-3674.559,-332.8197;Inherit;False;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.LerpOp;163;587.9384,-655.2375;Inherit;True;3;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT;0;False;1;FLOAT3;0
Node;AmplifyShaderEditor.SamplerNode;81;-1521.461,391.3839;Inherit;True;Property;_Mask9;_Mask;6;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Instance;22;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.RangedFloatNode;223;-1234.145,434.2368;Inherit;False;Constant;_Float0;Float 0;14;0;Create;True;0;0;0;False;0;False;1;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.LerpOp;76;1197.094,358.5959;Inherit;True;3;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT;0;False;1;FLOAT3;0
Node;AmplifyShaderEditor.LerpOp;155;1478.3,1364.603;Inherit;True;3;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT;0;False;1;FLOAT3;0
Node;AmplifyShaderEditor.TemplateMultiPassMasterNode;0;2055.646,1363.113;Float;False;True;-1;2;ASEMaterialInspector;100;5;RobotEditor;0770190933193b94aaa3065e307002fa;True;Unlit;0;0;Unlit;2;True;True;0;5;False;;10;False;;0;5;False;;10;False;;True;0;False;;0;False;;False;False;False;False;False;False;False;False;False;True;0;False;;False;True;0;False;;False;True;True;True;True;True;0;False;;False;False;False;False;False;False;False;True;False;0;False;;255;False;;255;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;False;True;1;False;;True;3;False;;True;True;0;False;;0;False;;True;1;RenderType=Opaque=RenderType;True;2;False;0;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;0;;0;0;Standard;1;Vertex Position,InvertActionOnDeselection;1;0;0;1;True;False;;False;0
Node;AmplifyShaderEditor.LerpOp;251;840.3826,-95.48658;Inherit;True;3;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT;0;False;1;FLOAT3;0
Node;AmplifyShaderEditor.LerpOp;12;-126.4498,-421.9618;Inherit;True;3;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT;0;False;1;FLOAT3;0
Node;AmplifyShaderEditor.RangedFloatNode;165;-348.9806,-701.5844;Inherit;False;Property;_MaskAlpha;MaskAlpha;12;0;Create;True;0;0;0;False;0;False;0.9;0.9;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;167;-899.4567,-318.5098;Inherit;False;Property;_DestinationAlpha;DestinationAlpha;11;0;Create;False;0;0;0;False;0;False;1;0.470662;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.SamplerNode;3;-1172.532,-509.3852;Inherit;True;Property;_Destination;Destination;1;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SamplerNode;146;-4.07233,-97.34993;Inherit;True;Property;_Decals;Decals;3;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;black;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.ComponentMaskNode;147;350.9573,-135.8498;Inherit;True;True;True;True;False;1;0;COLOR;0,0,0,0;False;1;FLOAT3;0
Node;AmplifyShaderEditor.SamplerNode;19;408.8781,521.5428;Inherit;True;Property;_Cloth;Cloth;2;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;black;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.ComponentMaskNode;245;735.3857,359.4365;Inherit;True;True;True;True;False;1;0;COLOR;0,0,0,0;False;1;FLOAT3;0
WireConnection;30;0;27;1
WireConnection;30;1;42;0
WireConnection;31;0;27;2
WireConnection;31;1;42;0
WireConnection;32;0;27;1
WireConnection;32;1;43;0
WireConnection;33;0;27;2
WireConnection;33;1;43;0
WireConnection;34;0;27;1
WireConnection;34;1;43;0
WireConnection;35;0;27;2
WireConnection;35;1;42;0
WireConnection;36;0;27;1
WireConnection;36;1;42;0
WireConnection;37;0;27;2
WireConnection;37;1;43;0
WireConnection;41;0;36;0
WireConnection;41;1;37;0
WireConnection;40;0;34;0
WireConnection;40;1;35;0
WireConnection;39;0;32;0
WireConnection;39;1;33;0
WireConnection;38;0;30;0
WireConnection;38;1;31;0
WireConnection;24;1;39;0
WireConnection;25;1;40;0
WireConnection;26;1;41;0
WireConnection;56;0;27;1
WireConnection;56;1;42;0
WireConnection;57;0;27;2
WireConnection;58;0;27;1
WireConnection;58;1;43;0
WireConnection;59;0;27;2
WireConnection;60;0;27;1
WireConnection;61;0;27;2
WireConnection;61;1;42;0
WireConnection;62;0;27;1
WireConnection;63;0;27;2
WireConnection;63;1;43;0
WireConnection;64;0;62;0
WireConnection;64;1;63;0
WireConnection;65;0;60;0
WireConnection;65;1;61;0
WireConnection;66;0;58;0
WireConnection;66;1;59;0
WireConnection;67;0;56;0
WireConnection;67;1;57;0
WireConnection;68;1;67;0
WireConnection;69;1;66;0
WireConnection;70;1;65;0
WireConnection;71;1;64;0
WireConnection;22;1;27;0
WireConnection;23;1;38;0
WireConnection;13;0;7;0
WireConnection;13;1;9;0
WireConnection;9;0;93;0
WireConnection;9;1;94;0
WireConnection;77;0;2;0
WireConnection;2;0;10;0
WireConnection;47;0;22;1
WireConnection;47;1;45;0
WireConnection;28;0;23;1
WireConnection;28;1;24;1
WireConnection;28;2;25;1
WireConnection;28;3;26;1
WireConnection;28;4;68;1
WireConnection;28;5;69;1
WireConnection;28;6;70;1
WireConnection;28;7;71;1
WireConnection;45;0;28;0
WireConnection;48;0;47;0
WireConnection;80;0;74;0
WireConnection;85;0;223;0
WireConnection;85;1;82;1
WireConnection;88;0;85;0
WireConnection;86;0;88;0
WireConnection;123;0;48;0
WireConnection;75;0;80;0
WireConnection;75;1;123;0
WireConnection;154;0;158;0
WireConnection;78;0;3;0
WireConnection;145;0;123;0
WireConnection;169;0;167;0
WireConnection;89;0;86;0
WireConnection;87;0;13;0
WireConnection;87;1;89;0
WireConnection;173;0;169;0
WireConnection;173;1;87;0
WireConnection;127;0;75;0
WireConnection;127;1;12;0
WireConnection;127;2;145;0
WireConnection;164;0;22;1
WireConnection;164;1;165;0
WireConnection;158;0;153;0
WireConnection;158;1;157;0
WireConnection;43;0;42;0
WireConnection;163;0;127;0
WireConnection;163;2;164;0
WireConnection;81;1;6;0
WireConnection;76;0;251;0
WireConnection;76;1;245;0
WireConnection;76;2;19;4
WireConnection;155;0;76;0
WireConnection;155;1;154;0
WireConnection;155;2;153;4
WireConnection;0;0;155;0
WireConnection;251;0;163;0
WireConnection;251;1;147;0
WireConnection;251;2;146;4
WireConnection;12;0;78;0
WireConnection;12;1;77;0
WireConnection;12;2;173;0
WireConnection;147;0;146;0
WireConnection;245;0;19;0
ASEEND*/
//CHKSM=37D6D6319A30ED5BDF0A5801A2B811F19E1F7E70