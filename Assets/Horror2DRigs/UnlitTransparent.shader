Shader "Horror2DRigs/Unlit Transparent"
{
    Properties
    {
        _MainTex ("Character Art", 2D) = "white" {}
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

            fixed4 Frag(FragmentInput surface) : SV_Target
            {
                return tex2D(_MainTex, surface.uv);
            }
            ENDCG
        }
    }
}
