Shader "Custom/MatCap Simple"
{
	Properties
	{
		_MainTex ("Base Texture", 2D) = "white" {}
		_MatCapTex ("MatCap Texture", 2D) = "gray" {}
		_Color ("Tint", Color) = (1,1,1,1)
		_Intensity ("MatCap Intensity", Range(0, 4)) = 1
		_MatCapPower ("MatCap Power", Range(0.1, 4)) = 1
	}

	SubShader
	{
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		LOD 100
		Cull Back
		ZWrite On
		Blend Off

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _MatCapTex;
			float4 _Color;
			float _Intensity;
			float _MatCapPower;

			struct appdata
			{
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float2 uv : TEXCOORD0;
			};

			struct v2f
			{
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float2 matcapUV : TEXCOORD1;
			};

			v2f vert( appdata v )
			{
				v2f o;
				o.pos = UnityObjectToClipPos( v.vertex );
				o.uv = TRANSFORM_TEX( v.uv, _MainTex );

				// Convert the normal into view space and use its XY as matcap UV.
				float3 viewNormal = normalize( mul( (float3x3)UNITY_MATRIX_IT_MV, v.normal ) );
				o.matcapUV = viewNormal.xy * 0.5 + 0.5;

				return o;
			}

			fixed4 frag( v2f i ) : SV_Target
			{
				fixed4 baseCol = tex2D( _MainTex, i.uv ) * _Color;
				fixed3 matcap = tex2D( _MatCapTex, saturate( i.matcapUV ) ).rgb;
				matcap = pow( saturate( matcap ), _MatCapPower );

				fixed3 finalRgb = baseCol.rgb * matcap * _Intensity;
				return fixed4( finalRgb, baseCol.a );
			}
			ENDCG
		}
	}

	Fallback "Unlit/Texture"
}
