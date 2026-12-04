Shader "RiseOn/UI/Icon" {
    Properties {
        [HideInInspector] _DiskColor ("Disk Color", Color) = (0,0,0,0)
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }
    SubShader {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
        Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }
        Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            struct appdata { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 vertex : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; float4 mask : TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO };
            float4 _Segments[12], _Circle, _DiskColor, _ClipRect;
            float _Stroke, _Polygon, _DiskRadius, _DiskScale, _UIMaskSoftnessX, _UIMaskSoftnessY;
            int _SegmentCount;
            v2f vert(appdata v) {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                float2 pixelSize = o.vertex.w / abs(mul((float2x2)UNITY_MATRIX_P, _ScreenParams.xy));
                float4 rect = clamp(_ClipRect, -2e10, 2e10);
                o.mask = float4(v.vertex.xy * 2 - rect.xy - rect.zw, .25 / (.25 * float2(_UIMaskSoftnessX, _UIMaskSoftnessY) + abs(pixelSize)));
                return o;
            }
            float4 frag(v2f i) : SV_Target {
                float2 p = i.uv / _DiskScale;
                float d = 1e5;
                bool inside = false;
                for (int n = 0; n < _SegmentCount; n++) {
                    float2 a = _Segments[n].xy, b = _Segments[n].zw;
                    float2 edge = b - a, delta = p - a;
                    d = min(d, length(delta - edge * saturate(dot(delta, edge) / dot(edge, edge))));
                    if (_Polygon > .5 && ((a.y > p.y) != (b.y > p.y))) {
                        if (p.x < (b.x - a.x) * (p.y - a.y) / (b.y - a.y) + a.x) inside = !inside;
                    }
                }
                d = _Polygon > .5 ? (inside ? -d : d) : d - _Stroke * .5;
                if (_Circle.w > .5) d = min(d, abs(length(p - _Circle.xy) - _Circle.z) - _Stroke * .5);
                // UV derivatives retain a one-pixel transition at any Canvas scale.
                float aa = max(max(length(ddx(p)), length(ddy(p))), 1e-5);
                float mark = saturate(.5 - d / aa);
                float disk = saturate(.5 - (length(i.uv) - _DiskRadius) / (aa * _DiskScale)) * _DiskColor.a;
                float alpha = mark + disk * (1 - mark);
                float4 result = float4((i.color.rgb * mark + _DiskColor.rgb * disk * (1 - mark)) / max(alpha, 1e-5), alpha);
                result.a *= i.color.a;
                #ifdef UNITY_UI_CLIP_RECT
                float2 mask = saturate((_ClipRect.zw - _ClipRect.xy - abs(i.mask.xy)) * i.mask.zw);
                result.a *= mask.x * mask.y;
                #endif
                #ifdef UNITY_UI_ALPHACLIP
                clip(result.a - .001);
                #endif
                return result;
            }
            ENDCG
        }
    }
}