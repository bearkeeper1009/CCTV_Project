Shader "Horror2DRigs/Cantor Art"
{
    Properties
    {
        _MainTex ("Character Art", 2D) = "white" {}
        _PoseOpacity ("Pose Opacity", Range(0, 1)) = 1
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
            float _PoseOpacity;

            struct Input
            {
                float4 position : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Surface
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Surface Vert(Input vertex)
            {
                Surface surface;
                surface.position = UnityObjectToClipPos(vertex.position);
                surface.uv = vertex.uv;
                return surface;
            }

            fixed4 Frag(Surface surface) : SV_Target
            {
                fixed4 color = tex2D(_MainTex, surface.uv);
                color.a *= _PoseOpacity;
                return color;
            }
            ENDCG
        }
    }
}
