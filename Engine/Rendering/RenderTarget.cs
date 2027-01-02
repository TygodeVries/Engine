using OpenTK.Graphics.OpenGL;

namespace Engine.Rendering
{
    public class RenderTarget
    {
        public RenderTarget(params InternalFormat[] formats)
        {
            this.formats = formats;
            Color = new int[formats.Length];
        }

        private readonly InternalFormat[] formats;

        private int fbo; // Frame buffer object
        private int width;
        private int height;


        public int[] Color { get; }
        public int Depth { get; private set; }

        public void Bind(int width, int height)
        {
            width = Math.Max(width, 1);
            height = Math.Max(height, 1);

            if (width != this.width || height != this.height)
                Resize(width, height);

            GL.BindFramebuffer(FramebufferTarget.Framebuffer, fbo);
        }

        private void Resize(int width, int height)
        {
            Dispose();

            if (formats.Length == 0)
                GL.ReadBuffer(ReadBufferMode.None);

            this.width = width;
            this.height = height;

            fbo = GL.GenFramebuffer();
            GL.BindFramebuffer(FramebufferTarget.Framebuffer, fbo);

            var drawBuffers = new DrawBufferMode[formats.Length];

            for (int i = 0; i < formats.Length; i++)
            {
                Color[i] = CreateTexture(formats[i], PixelFormat.Rgba);

                GL.FramebufferTexture2D(FramebufferTarget.Framebuffer,
                    FramebufferAttachment.ColorAttachment0 + (uint)i,
                    TextureTarget.Texture2D, Color[i],
                    0);

                drawBuffers[i] = DrawBufferMode.ColorAttachment0 + (uint)i;
            }

            Depth = CreateTexture(InternalFormat.DepthComponent24, PixelFormat.DepthComponent);

            GL.FramebufferTexture2D(FramebufferTarget.Framebuffer,
                FramebufferAttachment.DepthAttachment,
                TextureTarget.Texture2D,
                Depth,
                0);

            GL.DrawBuffers(drawBuffers.Length, drawBuffers);

            // Error check
            var status = GL.CheckFramebufferStatus(FramebufferTarget.Framebuffer);
            if (status != FramebufferStatus.FramebufferComplete)
                throw new Exception($"Render target is incomplete: {status}");
        }

        private int CreateTexture(InternalFormat internalFormat, PixelFormat format)
        {
            int texture = GL.GenTexture();
            GL.BindTexture(TextureTarget.Texture2D, texture);

            // Reserve space
            GL.TexImage2D(TextureTarget.Texture2D, 0, internalFormat, width, height, 0, format, PixelType.Float, IntPtr.Zero);

            GL.TexParameteri(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest);
            GL.TexParameteri(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMinFilter.Nearest);

            return texture;
        }

        public void Dispose()
        {
            if (fbo == 0)
                return;

            GL.DeleteFramebuffer(fbo);

            foreach (int texture in Color)
                GL.DeleteTexture(texture);

            GL.DeleteTexture(Depth);

            fbo = 0;
            width = 0;
            height = 0;
        }
    }
}
