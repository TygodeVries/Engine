using Engine.Assets.Models;
using Engine.Assets.Models.Importing;
using Engine.Assets.Shaders;
using Engine.Behaviours;
using Engine.Core;
using Engine.Mathematics;
using Engine.Rendering;
using Engine.Rendering.Geo;
using Engine.Rendering.Passes;

public class Program
{
    public static void Main()
    {
        // Start the game window
        GameCanvas.Create(OnLoad);
    }

    public static void OnLoad(GameCanvas gameCanvas)
    {
        // Loading resources
        Shader lightingShader = new Shader(
            File.ReadAllText("Resources/Lighting.vert"),
            File.ReadAllText("Resources/Lighting.frag"));

        // For normal objects, to write to the GBuffer.
        Shader defaultShader = new(
            File.ReadAllText("Resources/Default.vert"),
            File.ReadAllText("Resources/Default.frag")
            );

        Model model = ObjImporter.GetModel("Resources/BlenderMonkey.obj");

        // Setting up a world
        World world = new World();

        gameCanvas.AddWorld(world);

        // ** Camera Object ** //
        Actor cameraActor = new Actor();
        LightingManagerBehaviour lighting = cameraActor.AddBehaviour<LightingManagerBehaviour>();
        CameraBehaviour camera = cameraActor.AddBehaviour<CameraBehaviour>();

        lighting.AttachCamera(camera);
        lighting.SetShader(lightingShader);

        // Register passes
        gameCanvas.RenderPipeline.AddPass(camera.GetGeometryPass());
        gameCanvas.RenderPipeline.AddPass(lighting.GetLightPass());

        world.JoinActor(cameraActor);

        // ** Monkey Object ** //
        Actor objectActor = new Actor();
        objectActor.Transform.Position = new Vector3(0, 0, -10);
        objectActor.AddBehaviour<WaveBehaviour>();

        GeometryRendererBehaviour geometryRenderer = objectActor.AddBehaviour<GeometryRendererBehaviour>();

        geometryRenderer.SetModel(model);
        geometryRenderer.SetShader(defaultShader);
        geometryRenderer.Geometry.Uniforms.Add(new Uniform("uObjectColor", new Vector3(1, 0, 1)));

        world.JoinActor(objectActor);



        return; // Old code for reference

        RenderTarget renderTarget = new RenderTarget(
            OpenTK.Graphics.OpenGL.InternalFormat.Rgba8, // Color
            OpenTK.Graphics.OpenGL.InternalFormat.Rgba16f); // Normal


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
            geometry.SetShader(defaultShader);

            geometry.Uniforms.Add(new Uniform("uModel", Matrix4.CreateScale(1) * Matrix4.CreateTranslation((i - 3) * 5, 0, -10)));
            geometry.Uniforms.Add(new Uniform("uObjectColor", new Vector3(1, 1, 1)));

            geometryPass.AddGeometry(geometry);
        }
    }
}