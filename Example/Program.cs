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
        Matrix4 m = Matrix4.LookAt(new Vector3(10, 16.5f, 5), new Vector3(0, -3.5f, -5), new Vector3(0, 1, 0))
          * Matrix4.CreateOrthographic(50, 50, 0.1f, 70f);
        Uniform sunShadowProjection = new("u_LightViewProj", m);

        // Loading resources
        Shader lightingShader = new Shader(
            File.ReadAllText("Resources/Lighting.vert"),
            File.ReadAllText("Resources/Lighting.frag"));

        // For normal objects, to write to the GBuffer.
        Shader defaultShader = new(
            File.ReadAllText("Resources/Default.vert"),
            File.ReadAllText("Resources/Default.frag")
            );

        Material defaultMaterial = new Material(defaultShader);
        defaultMaterial.SetTexture("uColor", Texture.LoadFromPng("resources/external/leave.png"));

        Shader shadowShader = new(
            File.ReadAllText("Resources/Shadow.vert"),
            File.ReadAllText("Resources/Shadow.frag")
            );


        Model model = ObjImporter.GetModel("Resources/World.obj");
        Model monkey = ObjImporter.GetModel("Resources/External/BigTree.obj");

        // Setting up a world
        World world = new World();

        gameCanvas.AddWorld(world);

        // ** Camera Object ** //
        Actor cameraActor = new Actor();
        LightingManagerBehaviour lighting = cameraActor.AddBehaviour<LightingManagerBehaviour>();
        CameraBehaviour camera = cameraActor.AddBehaviour<CameraBehaviour>();
        cameraActor.AddBehaviour<FlightBehaviour>();

        GeometryPass geometryPass = camera.GetGeometryPass();
        ShadowPass shadowPass = new(geometryPass, shadowShader, sunShadowProjection);
        gameCanvas.RenderPipeline.AddPass(shadowPass);

        lighting.AttachCamera(camera);
        lighting.SetShader(lightingShader);

        // Must be ran after camera and shader
        lighting.SetShadow(shadowPass);

        // Register passes
        gameCanvas.RenderPipeline.AddPass(geometryPass);
        gameCanvas.RenderPipeline.AddPass(shadowPass);
        gameCanvas.RenderPipeline.AddPass(lighting.GetLightPass());

        world.JoinActor(cameraActor);

        // ** World Object ** //
        Actor worldObjectActor = new Actor();
        worldObjectActor.Transform.Position = new Vector3(0, -4, -5);

        GeometryRendererBehaviour geometryRenderer = worldObjectActor.AddBehaviour<GeometryRendererBehaviour>();

        geometryRenderer.SetModel(model);
        geometryRenderer.SetMaterial(defaultMaterial);
        geometryRenderer.Geometry.Uniforms.Add(new Uniform("uObjectColor", new Vector3(1, 1, 1)));

        world.JoinActor(worldObjectActor);

        // Monkey
        Actor monkeyObjectActor = new Actor();
        worldObjectActor.Transform.Position = new Vector3(0, 0, 0);

        GeometryRendererBehaviour g = monkeyObjectActor.AddBehaviour<GeometryRendererBehaviour>();

        g.SetModel(monkey);
        g.SetMaterial(defaultMaterial);

        //monkeyObjectActor.AddBehaviour<WaveBehaviour>();

        world.JoinActor(monkeyObjectActor);



        return;
    }
}