using Engine.Assets.Models;
using Engine.Assets.Models.Importing;
using Engine.Assets.Shaders;
using Engine.Mathematics;
using Engine.Rendering;
using Engine.Rendering.Geo;
using Engine.Rendering.Passes;
using OpenTK.Windowing.Desktop;

namespace Engine
{
    public class Program
    {
        public static void Main()
        {
            GameWindowSettings gameWindowSettings = GameWindowSettings.Default;
            NativeWindowSettings nativeWindowSettings = NativeWindowSettings.Default;

            nativeWindowSettings.Title = "Untitled Game";

            GameCanvas gameCanvas = new(gameWindowSettings, nativeWindowSettings);
            gameCanvas.Run();
        }

        public static void Setup(GameCanvas gameCanvas)
        {
            Shader lightingShader = new Shader(
                File.ReadAllText("Resources/Lighting.vert"),
                File.ReadAllText("Resources/Lighting.frag"));

            RenderTarget renderTarget = new RenderTarget(
                OpenTK.Graphics.OpenGL.InternalFormat.Rgba8, // Color
                OpenTK.Graphics.OpenGL.InternalFormat.Rgba16f); // Normal

            Shader objectShader = new(
                File.ReadAllText("Resources/Default.vert"),
                File.ReadAllText("Resources/Default.frag")
                );

            Model model = ObjImporter.GetModel("Resources/BlenderMonkey.obj");

            LightPass lightPass = new LightPass(renderTarget, lightingShader);

            GeometryPass geometryPass = new(renderTarget);
            gameCanvas.RenderPipeline.AddPass(geometryPass);
            gameCanvas.RenderPipeline.AddPass(lightPass);
            // #TODO for example, add UI, post processing, etc.

            Matrix4 projectionMatrix = Matrix4.CreatePerspectiveFieldOfView(90, 16f / 9f, 1, 100);

            lightPass.Uniforms.Add(new Uniform("uInvViewProjection", projectionMatrix.Inverted()));

            // Global scene level uniforms, passed to every object
            geometryPass.AddGlobalUniform(new Uniform("uProjection", projectionMatrix));
            geometryPass.AddGlobalUniform(new Uniform("uView", Matrix4.Identity * Matrix4.CreateTranslation(0, 0, 0)));

            // Basic scene lighting
            geometryPass.AddGlobalUniform(new Uniform("uLightDirection", new Vector3(1, -1, 1)));
            geometryPass.AddGlobalUniform(new Uniform("uLightColor", new Vector3(1, 1, 1)));

            for (int i = 0; i < 6; i++)
            {
                Geometry geometry = new();

                geometry.SetModel(model);
                geometry.SetShader(objectShader);

                geometry.Uniforms.Add(new Uniform("uModel", Matrix4.CreateScale(1) * Matrix4.CreateTranslation((i - 3) * 5, 0, -10)));
                geometry.Uniforms.Add(new Uniform("uObjectColor", new Vector3(1, 1, 1)));

                geometryPass.AddGeometry(geometry);
            }
        }
    }
}