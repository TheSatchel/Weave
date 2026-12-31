Shader "Hidden/GarmentFit/Depth"
{
    Properties
    {
        _Tint ("表面颜色", Color) = (0.92,0.94,0.97,1)
        _Cmp ("模板比较", Float) = 8
        _PassOp ("模板写入", Float) = 2
        _Shaded ("明暗", Float) = 1
        _Grid ("网格间距（米）", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Cull Back
            ZWrite On
            ZTest LEqual
            Stencil
            {
                Ref 1
                Comp [_Cmp]
                Pass [_PassOp]
            }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _Tint;
            float _Shaded;
            float _Grid;
            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 normal : TEXCOORD0;
                float3 rootPosition : TEXCOORD1;
            };
            Varyings vert(appdata_base v)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.rootPosition = v.vertex.xyz;
                return o;
            }
            float4 frag(Varyings i) : SV_Target
            {
                float3 n = normalize(i.normal);
                float k = .70 + .30 * dot(n, normalize(float3(.42,.74,.48)));
                float3 p = i.rootPosition / max(.0001, _Grid);
                float3 d = abs(frac(p-.5)-.5) / max(fwidth(p), .0001);
                float3 lines = (1-abs(n)) * (1-smoothstep(0.,1.5,d));
                float mark = _Grid > 0 ? max(lines.x,max(lines.y,lines.z)) : 0;
                return float4(_Tint.rgb * lerp(1.,k,_Shaded) * (1+.28*mark),1.);
            }
            ENDCG
        }
    }
}
