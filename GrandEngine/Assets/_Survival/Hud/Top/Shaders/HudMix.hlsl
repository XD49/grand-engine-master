// The UI Designer's pictures were mixed on the screen's own values (sRGB); this project mixes light (linear).
// A colour over an unknown world cannot be the same for every world. This gives the linear mix that is exactly right over black and over a grey as bright as 'behind', and near it in between.
#ifndef HUD_MIX
#define HUD_MIX
float3 HudLin(float3 c) { return c <= 0.04045 ? c / 12.92 : pow(max(c + 0.055, 0) / 1.055, 2.4); }
float3 HudScreen(float3 c) { return c <= 0.0031308 ? c * 12.92 : 1.055 * pow(max(c, 0), 1.0 / 2.4) - 0.055; }
// colour: on the screen, times its alpha. Blend One OneMinusSrcAlpha
float4 HudMix(float3 colour, float alpha, float behind)
{
    float grey = dot(colour, 1.0 / 3.0), free = 1 - alpha;
    float low = HudLin(grey.xxx).x, high = HudLin((grey + free * behind).xxx).x;
    float world = HudLin(behind.xxx).x, through = (high - low) / world;
    // thin light over a bright world asks for more than all of the world: the screen cannot do that, so the light gives the rest and only 'behind' is exact
    float more = max(through - 1, 0) * world;
    return float4(HudLin(colour) * (1 + more / max(low, 1e-5)), 1 - saturate(through));
}
#endif
