
Shader "Custom/BackgroundGradient"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _FromColor ("Starting Colour", Color) = (0.431,0.745,0.871,1)
        _ToColor ("Next Colour", Color) = (0,0,0,1)
        _Progress ("Transition Progress", Range(0,1)) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM

            #pragma vertex vert_img
            #pragma fragment frag

            #include "UnityCG.cginc"

            sampler2D _MainTex;
            fixed4 _FromColor;
            fixed4 _ToColor;
            float _Progress;

            fixed4 frag(v2f_img input) : SV_Target
            {
                fixed4 sprite = tex2D(_MainTex, input.uv);

                float gradientWidth = 0.85;

                float smoothProgress = _Progress * _Progress * _Progress *
                    (_Progress * (_Progress * 6 - 15) + 10);

                float movingEdge = smoothProgress * (1 + gradientWidth);

float reveal = 1 - smoothstep(
    movingEdge - gradientWidth,
    movingEdge,
    input.uv.y
);

reveal = saturate(reveal);

                fixed4 backgroundColour = lerp(
                    _FromColor,
                    _ToColor,
                    reveal
                );

                backgroundColour.a = backgroundColour.a * sprite.a;

                return backgroundColour;
            }

            ENDCG
        }
    }
}
