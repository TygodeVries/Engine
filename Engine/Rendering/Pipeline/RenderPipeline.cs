namespace Engine.Rendering.Pipeline
{
    public class RenderPipeline
    {
        private List<RenderPass> passes = new();
        public RenderContext Context { get; private set; }
        public RenderPipeline()
        {
            Context = new RenderContext();
        }

        public void AddPass(RenderPass pass)
        {
            pass.Initialize(this);
            pass.Setup();
            passes.Add(pass);
        }

        public void Render()
        {
            foreach (var pass in passes)
            {
                pass.Render();
            }
        }
    }
}
