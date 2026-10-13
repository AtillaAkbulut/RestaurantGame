
#ifndef RESTAURANT_TOON_LIGHTING_INCLUDED
#define RESTAURANT_TOON_LIGHTING_INCLUDED

#ifndef SHADERGRAPH_PREVIEW
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#endif

void RestaurantMainLight_float(
    float3 WorldPosition,
    out float3 LightDirection,
    out float3 LightColor,
    out float ShadowAttenuation)
{
#ifdef SHADERGRAPH_PREVIEW
    LightDirection = normalize(float3(0.5, 1.0, 0.5));
    LightColor = float3(1.0, 1.0, 1.0);
    ShadowAttenuation = 1.0;
#else
    Light mainLight = GetMainLight();

    LightDirection = mainLight.direction;
    LightColor = mainLight.color;
    ShadowAttenuation = mainLight.shadowAttenuation;
#endif
}

#endif
