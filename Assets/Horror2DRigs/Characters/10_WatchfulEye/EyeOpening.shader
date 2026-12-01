Shader "Horror2DRigs/Eyelid Opening"
{
    Properties
    {
        _MainTex ("Closed Eye", 2D) = "white" {}
        _OpenTex ("Open Eye", 2D) = "white" {}
        _Opening ("Eyelid Opening", Range(0, 1)) = 0
        _Gaze ("Horizontal Gaze", Range(-0.025, 0.025)) = 0
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _OpenTex;
            float _Opening;
            float _Gaze;

            struct VertexInput
            {
                float4 position : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct FragmentInput
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            FragmentInput Vert(VertexInput vertex)
            {
                FragmentInput surface;
                surface.position = UnityObjectToClipPos(vertex.position);
                surface.uv = vertex.uv;
                return surface;
            }

            float4 FadeBackground(float4 color, float2 uv)
            {
                float2 fromCenter = (float2(uv.x, 1 - uv.y) - float2(0.500, 0.490)) / float2(0.304, 0.466);
                float body = 1 - smoothstep(0.93, 1.03, length(fromCenter));
                float value = max(color.r, max(color.g, color.b));
                #ifndef UNITY_COLORSPACE_GAMMA
                    value = LinearToGammaSpaceExact(value);
                #endif
                float detail = smoothstep(0.026, 0.143, value);
                float2 border = min(uv, 1 - uv);
                float frameFade = smoothstep(0.003, 0.055, min(border.x, border.y));
                color.a *= max(body, detail) * frameFade;
                return color;
            }

            float4 Frag(FragmentInput surface) : SV_Target
            {
                float2 uv = surface.uv;
                float opening = saturate(_Opening);
                if (opening <= 0.0001)
                    return FadeBackground(tex2D(_MainTex, uv), uv);

                float irisDistance = length((uv - float2(0.499, 0.51)) / float2(0.259, 0.378));
                float irisTravel = 1 - smoothstep(0.54, 1.0, irisDistance);
                float2 openUV = uv - float2(_Gaze * irisTravel, 0);
                float4 openColor = tex2D(_OpenTex, openUV);
                if (opening >= 0.9999)
                    return FadeBackground(openColor, uv);

                // Work in image coordinates. Both moving edges start on the closed lash line.
                float y = 1 - uv.y;
                float x = (uv.x - 0.494) / 0.286;
                float shell = saturate(1 - x * x);
                float seam = 0.491 + 0.070 * pow(shell, 0.90) + x * 0.006;
                float upperTravel = 0.354 * pow(opening, 0.88) * pow(shell, 0.58);
                float lowerTravel = 0.221 * pow(opening, 1.20) * pow(shell, 0.76);
                float upper = seam - upperTravel;
                float lower = seam + lowerTravel;

                // Compress each lid between its outer anchor and its retreating edge.
                float upperDrag = smoothstep(0.078, upper, y);
                float lowerDrag = 1 - smoothstep(lower, 0.930, y);
                float skinY = y < seam ? y + upperTravel * upperDrag : y - lowerTravel * lowerDrag;
                float4 lid = tex2D(_MainTex, float2(uv.x, 1 - skinY));

                float edgeDistance = min(y - upper, lower - y);
                float feather = max(0.004, fwidth(y) * 1.3);
                float horizontal = 1 - smoothstep(0.975, 1, abs(x));
                float aperture = horizontal * smoothstep(-feather * 0.35, feather, edgeDistance);
                float4 result = lerp(lid, openColor, aperture);
                float lidShadow = horizontal * exp(-max(edgeDistance, 0) * 118) * aperture;
                result.rgb *= 1 - 0.27 * lidShadow;

                // The final portion settles into the exact open-eye artwork and its veins.
                result = lerp(result, openColor, smoothstep(0.73, 1, opening));
                return FadeBackground(result, uv);
            }
            ENDCG
        }
    }
}
