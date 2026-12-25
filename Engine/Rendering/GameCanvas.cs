using Engine.Core;
using Engine.Mathematics;
using Engine.Rendering.Pipeline;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;

namespace Engine.Rendering
{
    public class GameCanvas : GameWindow
    {
        public RenderPipeline RenderPipeline { get; private set; }
        public GameCanvas(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings) : base(gameWindowSettings, nativeWindowSettings)
        {
            World world = new World();
            RenderPipeline = new RenderPipeline();
        }

        protected override void OnLoad()
        {
            GL.ClearColor(Color4.Red);

            Program.Setup(this);
        }


        private float fpsTime = 0;
        private int fpsCount = 0;
        private DateTime lastFrameTime = DateTime.Now;
        protected override void OnRenderFrame(FrameEventArgs args)
        {
            // * Time Stuff
            Time.DeltaTime = (float)DateTime.Now.Subtract(lastFrameTime).TotalSeconds;
            Time.Total += Time.DeltaTime;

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

            base.OnRenderFrame(args);
            GL.Clear(ClearBufferMask.DepthBufferBit | ClearBufferMask.ColorBufferBit);
            RenderPipeline.Render(); // Let the render engine figure it out!
            SwapBuffers();
        }

        protected override void OnResize(ResizeEventArgs e)
        {
            base.OnResize(e);
            GL.Viewport(0, 0, e.Width, e.Height);

            RenderPipeline.Context.Height = e.Height;
            RenderPipeline.Context.Width = e.Width;
        }
    }
}
