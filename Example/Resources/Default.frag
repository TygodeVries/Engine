#version 330 core

in vec3 vNormal;
in vec2 vUv;

layout (location = 0) out vec4 gAlbedo;
layout (location = 1) out vec4 gNormal;

uniform sampler2D uColor;

void main()
{
    gAlbedo = texture(uColor, vUv);
    gNormal = vec4(normalize(vNormal), 0.0);
}