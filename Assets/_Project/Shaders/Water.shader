// Flip Strike - animated pool water.
// Layered scrolling noise for waves, moving caustic light, a faint pool-tile floor distorted by the
// waves, edge vignette, and up to 16 expanding ripple rings fed from WaterRipples.cs (world space).
Shader "FlipStrike/Water"
{
    Properties
    {
        [HideInInspector] _MainTex ("Sprite", 2D) = "white" {}
        _DeepColor ("Deep Colour", Color) = (0.039, 0.239, 0.569, 1)
        _ShallowColor ("Shallow Colour", Color) = (0.078, 0.471, 0.831, 1)
        _CausticColor ("Caustic Colour", Color) = (0.373, 0.827, 1.0, 1)
        _WaveScale ("Wave Scale", Float) = 0.22
        _WaveSpeed ("Wave Speed", Float) = 0.18
        _CausticScale ("Caustic Scale", Float) = 0.42
        _CausticSpeed ("Caustic Speed", Float) = 0.5
        _CausticStrength ("Caustic Strength", Range(0, 1)) = 0.3
        _TileStrength ("Pool Tile Strength", Range(0, 0.3)) = 0.07
        _Vignette ("Vignette", Range(0, 1)) = 0.35
        _RippleSpeed ("Ripple Speed (units/s)", Float) = 3.2
        _RippleWidth ("Ripple Width", Float) = 0.22
        _RippleLife ("Ripple Life (s)", Float) = 1.5
        _PoolInner ("Pool Inner Half Size (xy)", Vector) = (9.26, 5.06, 0, 0)
        _WallShade ("Wall Shadow", Range(0, 1)) = 0.45
        _Sparkle ("Caustic Sparkle", Range(0, 1)) = 0.45
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4 _DeepColor;
                half4 _ShallowColor;
                half4 _CausticColor;
                float _WaveScale;
                float _WaveSpeed;
                float _CausticScale;
                float _CausticSpeed;
                float _CausticStrength;
                float _TileStrength;
                float _Vignette;
                float _RippleSpeed;
                float _RippleWidth;
                float _RippleLife;
                float4 _PoolInner;
                float _WallShade;
                float _Sparkle;
            CBUFFER_END

            // Set globally by WaterRipples.cs. xy = world centre, z = start time, w = strength.
            #define MAX_RIPPLES 16
            float4 _FS_Ripples[MAX_RIPPLES];
            float _FS_RippleCount;
            float _FS_Time;

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 world : TEXCOORD0;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                float3 ws = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(ws);
                o.world = ws.xy;
                return o;
            }

            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float2 hash22(float2 p)
            {
                float n = hash21(p);
                return float2(n, hash21(p + n));
            }

            float valueNoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);
                float a = hash21(i);
                float b = hash21(i + float2(1, 0));
                float c = hash21(i + float2(0, 1));
                float d = hash21(i + float2(1, 1));
                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            float fbm(float2 p)
            {
                float s = 0.0, a = 0.5;
                for (int k = 0; k < 4; k++)
                {
                    s += a * valueNoise(p);
                    p = p * 2.03 + 17.1;
                    a *= 0.5;
                }
                return s;
            }

            // Animated cellular pattern: bright thin lines where two cells meet (caustic web).
            float causticLayer(float2 p, float t)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float f1 = 8.0, f2 = 8.0;
                for (int y = -1; y <= 1; y++)
                for (int x = -1; x <= 1; x++)
                {
                    float2 g = float2(x, y);
                    float2 h = hash22(i + g);
                    float2 o = 0.5 + 0.38 * sin(t + 6.2831 * h);
                    float d = length(g + o - f);
                    if (d < f1) { f2 = f1; f1 = d; }
                    else if (d < f2) { f2 = d; }
                }
                return 1.0 - smoothstep(0.0, 0.22, f2 - f1);
            }

            half4 frag(Varyings i) : SV_Target
            {
                float t = _FS_Time;
                float2 p = i.world;

                // --- ripples: ring brightness + a radial push used to distort everything below
                float ringLight = 0.0;
                float2 push = 0.0;
                int count = (int)_FS_RippleCount;
                for (int r = 0; r < MAX_RIPPLES; r++)
                {
                    if (r >= count) break;
                    float4 rp = _FS_Ripples[r];
                    float age = t - rp.z;
                    if (age < 0.0 || age > _RippleLife) continue;
                    float radius = age * _RippleSpeed;
                    float2 dv = p - rp.xy;
                    float d = length(dv) + 1e-4;
                    float x = (d - radius) / _RippleWidth;
                    float life = 1.0 - age / _RippleLife;
                    float fade = life * life * rp.w;
                    // main crest + a softer trailing ring
                    float crest = exp(-x * x) + 0.45 * exp(-(x + 2.6) * (x + 2.6));
                    ringLight += crest * fade;
                    push += (dv / d) * (-x * exp(-x * x)) * fade * 0.12;
                }

                // --- waves
                float2 wp = p * _WaveScale;
                float w1 = fbm(wp + float2(t * _WaveSpeed, t * _WaveSpeed * 0.6));
                float w2 = fbm(wp * 1.7 + float2(-t * _WaveSpeed * 0.8, t * _WaveSpeed * 0.35) + 5.2);
                float waves = saturate(w1 * 0.6 + w2 * 0.55 - 0.1);
                float2 warp = float2(w1 - 0.5, w2 - 0.5) * 0.55 + push;

                // --- base colour with slow large-scale variation
                float big = valueNoise(p * 0.08 + t * 0.03);
                half3 col = lerp(_DeepColor.rgb, _ShallowColor.rgb, saturate(waves * 0.85 + big * 0.35));

                // --- pool tiles on the floor, wobbling under the waves
                float2 tp = (p + warp * 1.4) * 1.0;
                float2 tf = abs(frac(tp) - 0.5);
                float tile = 1.0 - smoothstep(0.455, 0.49, max(tf.x, tf.y));
                col = lerp(col, col * 0.72 + _ShallowColor.rgb * 0.1, (1.0 - tile) * _TileStrength * 6.0);

                // --- caustics: two moving layers, warped by the waves
                float2 cp = (p + warp * 2.0) * _CausticScale;
                float c1 = causticLayer(cp, t * _CausticSpeed);
                float c2 = causticLayer(cp * 1.37 + 3.1, -t * _CausticSpeed * 0.8);
                // Where both layers cross the light concentrates; single lines stay soft.
                float caustic = saturate(c1 * c2 * 1.1 + (c1 + c2) * 0.22);
                caustic *= 0.5 + 0.5 * waves;
                col += _CausticColor.rgb * caustic * _CausticStrength;
                // bright sparkles where both caustic layers cross (glossy, sunny pool)
                col += smoothstep(0.5, 0.92, c1 * c2) * _Sparkle * half3(0.85, 0.97, 1.0);

                // --- soft sun sheen drifting across the surface (smooth, no blocky glints)
                float sheen = smoothstep(0.62, 0.9, fbm(p * 0.35 + warp + float2(t * 0.05, -t * 0.03)));
                col += _CausticColor.rgb * sheen * 0.1;

                // --- ripple rings
                col += _CausticColor.rgb * ringLight * 0.7 + ringLight * 0.15;

                // --- pool walls: light from the top-left, so the top and left walls throw a shadow
                //     into the water and the bottom/right walls only a thin one (depth below the rim)
                float dTop = _PoolInner.y - p.y, dBottom = p.y + _PoolInner.y;
                float dLeft = p.x + _PoolInner.x, dRight = _PoolInner.x - p.x;
                float wall = exp(-max(dTop, 0.0) / 0.55) * 0.9 + exp(-max(dLeft, 0.0) / 0.5) * 0.75
                           + exp(-max(dBottom, 0.0) / 0.22) * 0.35 + exp(-max(dRight, 0.0) / 0.22) * 0.35;
                col *= 1.0 - saturate(wall) * _WallShade;

                // --- vignette (keeps the eye on the play area)
                float2 q = p / float2(9.6, 5.4);
                float vig = smoothstep(0.55, 1.35, length(q));
                col *= 1.0 - vig * _Vignette;

                return half4(saturate(col), 1.0);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
