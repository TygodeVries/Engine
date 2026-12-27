#version 330 core

in vec3 vNormal;

layout (location = 0) out vec4 gAlbedo;
layout (location = 1) out vec4 gNormal;

uniform vec3 uObjectColor;

void main()
{
    gAlbedo = vec4(uObjectColor, 1.0);
    gNormal = vec4(normalize(vNormal), 0.0);
}