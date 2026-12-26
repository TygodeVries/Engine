#version 330 core

out vec4 FragColor;

uniform sampler2D uAlbedo;
uniform sampler2D uNormal;
uniform sampler2D uDepth;

void main()
{
    ivec2 pixel = ivec2(gl_FragCoord.xy);

    // Nothing
    if (texelFetch(uDepth, pixel, 0).r == 1.0)
        discard;

    vec3 albedo = texelFetch(uAlbedo, pixel, 0).rgb;
    vec3 normal = normalize(texelFetch(uNormal, pixel, 0).xyz);
    
    FragColor = vec4(normal, 1);
}