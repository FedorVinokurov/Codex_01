// Upgrade NOTE: commented out 'float4x4 _CameraToWorld', a built-in variable
// Upgrade NOTE: replaced '_CameraToWorld' with 'unity_CameraToWorld'

Shader "Hidden/Custom/PostProcessMetaballs"
{
    Properties
    {
        _MainTex ("Source", 2D) = "white" {}
    }

    SubShader
    {
        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            #define MAX_METABALLS 32

            sampler2D _MainTex;
            sampler2D _CameraDepthTexture;
            float4 _MainTex_TexelSize;

            float4 _Metaballs[MAX_METABALLS];
            int _MetaballCount;
            float _Smoothness;
            float _MaxDistance;
            float _HitThreshold;
            float _StepScale;
            int _MaxSteps;
            float4 _SurfaceColor;
            float4 _RimColor;
            float3 _LightDirection;

            float SmoothMin( float a, float b, float k )
            {
                float h = saturate( 0.5 + 0.5 * ( b - a ) / k );
                return lerp( b, a, h ) - k * h * ( 1.0 - h );
            }

            float SceneSdf( float3 worldPos )
            {
                float distanceField = 1e6;
                [loop]
                for( int i = 0; i < MAX_METABALLS; i++ )
                {
                    if( i >= _MetaballCount )
                    {
                        break;
                    }

                    float3 center = _Metaballs[ i ].xyz;
                    float radius = _Metaballs[ i ].w;
                    float sphere = distance( worldPos, center ) - radius;
                    distanceField = ( i == 0 ) ? sphere : SmoothMin( distanceField, sphere, _Smoothness );
                }

                return distanceField;
            }

            float3 EstimateNormal( float3 worldPos )
            {
                const float epsilon = 0.01;
                float3 x = float3( epsilon, 0, 0 );
                float3 y = float3( 0, epsilon, 0 );
                float3 z = float3( 0, 0, epsilon );

                float dx = SceneSdf( worldPos + x ) - SceneSdf( worldPos - x );
                float dy = SceneSdf( worldPos + y ) - SceneSdf( worldPos - y );
                float dz = SceneSdf( worldPos + z ) - SceneSdf( worldPos - z );
                return normalize( float3( dx, dy, dz ) );
            }

            float3 GetWorldRayDir( float2 uv )
            {
                float2 clipXY = uv * 2.0 - 1.0;
            #if UNITY_UV_STARTS_AT_TOP
                clipXY.y *= -1.0;
            #endif
                float4 clipPos = float4( clipXY, 0.0, 1.0 );
                float4 viewPos = mul( unity_CameraInvProjection, clipPos );
                float3 viewDir = normalize( viewPos.xyz / max( viewPos.w, 1e-5 ) );
                return normalize( mul( (float3x3)unity_CameraToWorld, viewDir ) );
            }

            fixed4 frag( v2f_img i ) : SV_Target
            {
                fixed4 sceneColor = tex2D( _MainTex, i.uv );

                if( _MetaballCount <= 0 )
                {
                    return sceneColor;
                }

                float rawDepth = SAMPLE_DEPTH_TEXTURE( _CameraDepthTexture, i.uv );
                float sceneEyeDepth = ( rawDepth < 0.99999 ) ? LinearEyeDepth( rawDepth ) : _MaxDistance;
                float rayLimit = min( _MaxDistance, sceneEyeDepth );

                float3 rayOrigin = _WorldSpaceCameraPos;
                float3 rayDir = GetWorldRayDir( i.uv );
                float travel = 0.0;

                [loop]
                for( int step = 0; step < 256; step++ )
                {
                    if( step >= _MaxSteps || travel > rayLimit )
                    {
                        break;
                    }

                    float3 worldPos = rayOrigin + rayDir * travel;
                    float distanceField = SceneSdf( worldPos );

                    if( distanceField < _HitThreshold )
                    {
                        float3 normal = EstimateNormal( worldPos );
                        float3 lightDir = normalize( _LightDirection );
                        float3 viewDir = normalize( rayOrigin - worldPos );

                        float ndl = saturate( dot( normal, lightDir ) );
                        float rim = pow( 1.0 - saturate( dot( normal, viewDir ) ), 4.0 );
                        float3 halfDir = normalize( lightDir + viewDir );
                        float spec = pow( saturate( dot( normal, halfDir ) ), 32.0 );

                        float3 litColor = _SurfaceColor.rgb * ( 0.2 + ndl );
                        litColor += _RimColor.rgb * rim * 0.65;
                        litColor += spec * 0.35;

                        float alpha = saturate( _SurfaceColor.a + rim * 0.15 );
                        return lerp( sceneColor, float4( litColor, 1.0 ), alpha );
                    }

                    travel += max( distanceField * _StepScale, _HitThreshold );
                }

                return sceneColor;
            }
            ENDCG
        }
    }
}
