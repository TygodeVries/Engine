using Engine.Core;
using Engine.Mathematics;
using Engine.Rendering.Pipeline;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using Runtime.Input;

namespace Engine.Rendering
{
    public class GameCanvas : GameWindow
    {
        public static void Create(Action<GameCanvas> onLoad = null)
        {
            GameWindowSettings gameWindowSettings = GameWindowSettings.Default;
            NativeWindowSettings nativeWindowSettings = NativeWindowSettings.Default;

            nativeWindowSettings.Title = "Untitled Game";

            GameCanvas gameCanvas = new(gameWindowSettings, nativeWindowSettings);
            gameCanvas.loadCallback = onLoad;
            gameCanvas.Run();
        }

        public RenderPipeline RenderPipeline { get; private set; }
        public GameCanvas(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings) : base(gameWindowSettings, nativeWindowSettings)
        {
            RenderPipeline = new RenderPipeline();
        }

        private Action<GameCanvas>? loadCallback;

        protected override void OnLoad()
        {
            GL.ClearColor(Color4.Red);

            // Call load, as OpenGL is now initialized, and we are on the correct thread.
            loadCallback?.Invoke(this);


            int[] data = { 0 };
            GL.GetInteger(GetPName.MaxFragmentUniformComponents, data);
            Console.WriteLine("Maximum fragment shader uniforms: " + data[0]);
        }


        private float fpsTime = 0;
        private int fpsCount = 0;
        private DateTime lastFrameTime = DateTime.Now;
        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);
            GL.Clear(ClearBufferMask.DepthBufferBit | ClearBufferMask.ColorBufferBit);
            RenderPipeline.Render(); // Let the render engine figure it out!
            SwapBuffers();
        }

        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);
            // * Time Stuff
            Time.DeltaTime = (float)DateTime.Now.Subtract(lastFrameTime).TotalSeconds;
            Time.TotalTime += Time.DeltaTime;

            lastFrameTime = DateTime.Now;

            // * FPS Counter *
            fpsTime += Time.DeltaTime;

            if (fpsTime > 1)
            {
                Console.Title = $"FPS: {fpsCount}";
                fpsTime = 0;
                fpsCount = 0;
            }

            fpsCount++;

            // Might be replaced with a more generic update system
            foreach (World world in worlds)
            {
                world.Update();
            }
        }

        protected override void OnResize(ResizeEventArgs e)
        {
            base.OnResize(e);
            GL.Viewport(0, 0, e.Width, e.Height);

            RenderPipeline.Context.Height = e.Height;
            RenderPipeline.Context.Width = e.Width;
        }

        /// <summary>
        /// Might be replaced with a more generic update system
        /// </summary>
        private List<World> worlds = new();

        /// <summary>
        /// Might be replaced with a more generic update system
        /// </summary>
        public void AddWorld(World world)
        {
            worlds.Add(world);
        }

        protected override void OnKeyDown(KeyboardKeyEventArgs e)
        {
            Keyboard.Current.SetKeyState((Key)e.Key, true);
            base.OnKeyDown(e);
        }

        protected override void OnKeyUp(KeyboardKeyEventArgs e)
        {
            Keyboard.Current.SetKeyState((Key)e.Key, false);
            base.OnKeyUp(e);
        }
    }
}
