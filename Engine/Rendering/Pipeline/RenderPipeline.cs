namespace Engine.Rendering.Pipeline
{
    public class RenderPipeline
    {
        private readonly List<RenderPass> passes = [];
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
            if (passes.Count == 0)
            {
                Console.WriteLine("[Rendering] Warning: No render passes are part of the renderpipeline. Nothing is being rendererd!\n" +
                    "Concider adding a camera, or UI elements, or a custom pass.");

                return;
            }

            foreach (var pass in passes)
            {
                pass.Render();
            }
        }
    }
}
