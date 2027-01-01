using Engine.Assets.Shaders;
using Engine.Core;
using Engine.Mathematics;
using Engine.Rendering.Geo;
using Engine.Rendering.Passes;

namespace Engine.Behaviours
{
    public class LightingManagerBehaviour : Behaviour
    {
        private LightPass? lightPass;
        public LightPass GetLightPass()
        {
            if (lightPass == null)
                throw new Exception("Make sure that both the camera is attached, and the shader is set before calling GetLightPass()");
            return lightPass;
        }

        private CameraBehaviour? camera;
        private Shader? shader;

        public void AttachCamera(CameraBehaviour camera)
        {
            this.camera = camera;
            SetupPass();
        }

        public void SetShader(Shader shader)
        {
            this.shader = shader;
            SetupPass();
        }

        private ShadowPass? shadowPass;
        public void SetShadow(ShadowPass shadowPass)
        {
            this.shadowPass = shadowPass;
        }

        private void SetupPass()
        {
            if (camera != null && shader != null)
            {
                lightPass = new LightPass(camera.Target, shader);

                TestLight();
            }
        }

        private Uniform invertedViewProj = new Uniform("u_InvViewProj", Matrix4.Identity);
        public override void OnUpdate()
        {
            base.OnUpdate();
            if (camera == null)
                return;

            invertedViewProj.Value = (camera.GetViewMatrix() * camera.GetProjectionMatrix()).Inverted();

        }

        private void TestLight()
        {
            Uniform lightsPositions = new Uniform("u_LightPositions", new Vector3[]
            {
                new Vector3(3, -2, -10),
                new Vector3(-2, -2, -10)
            });

            Uniform lightsColors = new Uniform("u_LightColors", new Vector3[]
            {
                new Vector3(10, 10, 10),
                new Vector3(10, 0, 10)
            });

            Uniform lightCount = new Uniform("u_LightCount", 2);


            lightPass.Uniforms.Add(lightsPositions);
            lightPass.Uniforms.Add(lightsColors);
            lightPass.Uniforms.Add(lightCount);
            lightPass.Uniforms.Add(invertedViewProj);
            lightPass.Uniforms.Add(new Uniform("u_SunDir", new Vector3(-0.5f, -1f, -0.5f)));
        }
    }
}
