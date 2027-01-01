#version 330 core

in vec2 v_UV;

out vec4 FragColor;

// Lighting
#define MAX_LIGHTS 400
uniform vec3 u_LightPositions[MAX_LIGHTS];
uniform vec3 u_LightColors[MAX_LIGHTS];
uniform int u_LightCount;

uniform vec3 u_SunDir; // Sun

// G-Buffer

uniform sampler2D uAlbedo; // Color
uniform sampler2D uNormal; // Normals
uniform sampler2D uDepth; // Depth


uniform mat4 u_InvViewProj;

uniform sampler2D u_ShadowMap;
uniform mat4 u_LightViewProj;

float Shadow(vec3 worldPos, float ndl)
{
    vec4 p = u_LightViewProj * vec4(worldPos, 1.0);
    vec3 c = p.xyz / p.w * 0.5 + 0.5;
    if (any(lessThan(c, vec3(0.0))) || any(greaterThan(c, vec3(1.0))))
        return 1.0; // outside the map: lit
    float bias = max(0.005 * (1.0 - ndl), 0.0005);
    return c.z - bias > texture(u_ShadowMap, c.xy).r ? 0.0 : 1.0;
}

vec3 ReconstructWorldPos(vec2 uv, float depth)
{
    vec4 ndc = vec4(uv * 2.0 - 1.0, depth * 2.0 - 1.0, 1.0);
    vec4 worldPos = u_InvViewProj * ndc;
    return worldPos.xyz / worldPos.w;
}

void main()
{
    ivec2 pixel = ivec2(gl_FragCoord.xy);
    float depth = texelFetch(uDepth, pixel, 0).r;

    // Nothing
    if (depth == 1.0)
        discard;

    vec3 albedo = texelFetch(uAlbedo, pixel, 0).rgb;
    vec3 normal = normalize(texelFetch(uNormal, pixel, 0).xyz);
    vec3 position = ReconstructWorldPos(v_UV, depth);

    vec3 lighting = vec3(0.05) * albedo; // Ambient shading
    for(int i = 0; i < u_LightCount; ++i) {
        vec3 lightVec = u_LightPositions[i] - position;
        float dist = length(lightVec);

        vec3 lightDir = lightVec / dist;

        float NdotL = dot(normal, lightDir);

        // Light is behind the surface
        if (NdotL <= 0.0)
            continue;

        float attenuation = 1.0 / (1.0 + 0.5 * dist + 2.0 * dist * dist);


        lighting += albedo * u_LightColors[i] * NdotL * attenuation;
    }

    // Sun
    float ndl = max(dot(normal, -normalize(u_SunDir)), 0.0);
    lighting += (albedo * ndl) * Shadow(position, u_LightViewProj);

    FragColor = vec4(lighting, 1);
}