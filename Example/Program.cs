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

        Shader shadowShader = new(
            File.ReadAllText("Resources/Shadow.vert"),
            File.ReadAllText("Resources/Shadow.frag")
            );


        Model model = ObjImporter.GetModel("Resources/World.obj");

        // Setting up a world
        World world = new World();

        gameCanvas.AddWorld(world);

        // ** Camera Object ** //
        Actor cameraActor = new Actor();
        LightingManagerBehaviour lighting = cameraActor.AddBehaviour<LightingManagerBehaviour>();
        CameraBehaviour camera = cameraActor.AddBehaviour<CameraBehaviour>();
        cameraActor.AddBehaviour<FlightBehaviour>();

        lighting.AttachCamera(camera);
        lighting.SetShader(lightingShader);

        // Register passes
        GeometryPass geometryPass = camera.GetGeometryPass();

        gameCanvas.RenderPipeline.AddPass(geometryPass);
        gameCanvas.RenderPipeline.AddPass(new ShadowPass(geometryPass, shadowShader, sunShadowProjection));
        gameCanvas.RenderPipeline.AddPass(lighting.GetLightPass());

        world.JoinActor(cameraActor);

        // ** Monkey Object ** //
        Actor objectActor = new Actor();
        objectActor.Transform.Position = new Vector3(0, -4, -5);


        GeometryRendererBehaviour geometryRenderer = objectActor.AddBehaviour<GeometryRendererBehaviour>();

        geometryRenderer.SetModel(model);
        geometryRenderer.SetShader(defaultShader);
        geometryRenderer.Geometry.Uniforms.Add(new Uniform("uObjectColor", new Vector3(1, 1, 1)));

        world.JoinActor(objectActor);



        return;
    }
}