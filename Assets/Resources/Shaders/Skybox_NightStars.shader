// Night sky: vertical gradient + procedural twinkling stars + moon disk placed opposite the main directional light.
Shader "Skybox/NightStars"
{
    Properties
    {
        _ZenithColor ("Zenith", Color) = (0.008, 0.012, 0.035, 1)
        _HorizonColor ("Horizon", Color) = (0.035, 0.045, 0.09, 1)
        _GroundColor ("Ground", Color) = (0.015, 0.017, 0.025, 1)
        _StarDensity ("Star Density", Float) = 140
        _StarAmount ("Star Amount", Range(0, 1)) = 0.25
        _StarSize ("Star Size", Range(0.02, 0.3)) = 0.12
        _StarBrightness ("Star Brightness", Float) = 2.5
        _TwinkleSpeed ("Twinkle Speed", Float) = 2.0
        _MoonColor ("Moon Color", Color) = (0.9, 0.93, 1, 1)
        _MoonIntensity ("Moon Intensity", Float) = 3
        _MoonSize ("Moon Size (deg)", Float) = 2.2
        _HaloStrength ("Halo Strength", Float) = 0.35
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
        Cull Off ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float4 _ZenithColor, _HorizonColor, _GroundColor, _MoonColor;
            float _StarDensity, _StarAmount, _StarSize, _StarBrightness, _TwinkleSpeed;
            float _MoonIntensity, _MoonSize, _HaloStrength;

            struct v2f { float4 pos : SV_POSITION; float3 dir : TEXCOORD0; };

            v2f vert (float4 vertex : POSITION)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(vertex);
                o.dir = vertex.xyz;
                return o;
            }

            float3 hash33 (float3 p)
            {
                p = frac(p * float3(443.897, 441.423, 437.195));
                p += dot(p, p.yxz + 19.19);
                return frac((p.xxy + p.yxx) * p.zyx);
            }

            float stars (float3 dir, float density)
            {
                float3 p = dir * density;
                float3 cell = floor(p);
                float3 h = hash33(cell);
                if (h.x > _StarAmount) return 0;
                float3 starPos = 0.2 + 0.6 * hash33(cell + 17.0);
                float d = length(frac(p) - starPos);
                float size = _StarSize * (0.5 + h.y);
                float twinkle = 0.65 + 0.35 * sin(_Time.y * _TwinkleSpeed * (0.5 + h.z) + h.y * 6.2831);
                return smoothstep(size, 0, d) * twinkle * (0.3 + h.z);
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3 dir = normalize(i.dir);
                float up = dir.y;

                float3 sky = lerp(_HorizonColor.rgb, _ZenithColor.rgb, pow(saturate(up), 0.5));
                sky = up < 0 ? lerp(_HorizonColor.rgb, _GroundColor.rgb, saturate(-up * 8)) : sky;

                // stars fade out toward the horizon; two layers for size variety
                float starMask = saturate(up * 4);
                float s = stars(dir, _StarDensity) + 0.6 * stars(dir, _StarDensity * 2.3);
                sky += s * _StarBrightness * starMask;

                // moon: _WorldSpaceLightPos0.xyz points toward the directional light
                float3 moonDir = normalize(_WorldSpaceLightPos0.xyz);
                float md = dot(dir, moonDir);
                float r = radians(_MoonSize * 0.5);
                float disk = smoothstep(cos(r * 1.08), cos(r), md);
                float halo = pow(saturate(md), 600) * _HaloStrength + pow(saturate(md), 40) * _HaloStrength * 0.15;
                sky = lerp(sky, _MoonColor.rgb * _MoonIntensity, disk);
                sky += _MoonColor.rgb * halo * (1 - disk);

                return fixed4(sky, 1);
            }
            ENDCG
        }
    }
    Fallback Off
}
