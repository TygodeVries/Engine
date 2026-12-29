#version 330 core

in vec2 v_UV;

out vec4 FragColor;

// Lighting
#define MAX_LIGHTS 16
uniform vec3 u_LightPositions[MAX_LIGHTS];
uniform vec3 u_LightColors[MAX_LIGHTS];
uniform int u_LightCount;

uniform sampler2D uAlbedo; // Color
uniform sampler2D uNormal; // Normals
uniform sampler2D uDepth; // Depth

uniform mat4 u_InvViewProj;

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
        
        lighting += albedo * u_LightColors[i] * max(3 - dist, 0);
    }


    FragColor = vec4(lighting, 1);
}