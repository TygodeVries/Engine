namespace Engine.Rendering.Pipeline
{
    public abstract class RenderPass
    {
        public RenderPipeline Pipeline { get; private set; } = null!;

        internal void Initialize(RenderPipeline pipeline)
        {
            Pipeline = pipeline;
            Setup();
        }

        public virtual void Setup() { }
        public abstract void Render();
    }
}
