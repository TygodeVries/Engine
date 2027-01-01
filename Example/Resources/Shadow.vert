#version 330 core
layout (location = 0) in vec3 aPosition;
uniform mat4 uModel;
uniform mat4 u_LightViewProj;
void main() 
{ 
    gl_Position = u_LightViewProj * uModel * vec4(aPosition, 1.0); 
}