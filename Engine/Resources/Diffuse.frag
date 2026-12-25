#version 330 core

in vec3 vNormal;
in vec3 vPosition;

out vec4 FragColor;

uniform vec3 uLightDirection;
uniform vec3 uLightColor;
uniform vec3 uObjectColor;

void main()
{
    vec3 normal = normalize(vNormal);
    vec3 lightDir = normalize(-uLightDirection);

    // Diffuse lighting
    float diffuse = max(dot(normal, lightDir), 0.0);

    // Ambient lighting
    float ambient = 0.15;

    vec3 lighting = uLightColor * (diffuse + ambient);

    vec3 color = uObjectColor * lighting;

    FragColor = vec4(color, 1.0);
}