using OpenTK.Graphics.OpenGL;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
namespace Engine.Rendering.Geo
{
    public class Texture
    {

        public int Width { get; private set; }
        public int Height { get; private set; }
        public byte[] Pixels { get; private set; }
        public int Id = -1;

        public Texture(int width, int height, byte[] pixels)
        {
            this.Width = width;
            this.Height = height;
            this.Pixels = pixels;
        }

        public void Upload()
        {
            Id = GL.GenTexture();

            GL.BindBuffer(BufferTarget.PixelUnpackBuffer, 0);
            GL.BindTexture(TextureTarget.Texture2D, Id);
            GL.TexParameterf(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest);
            GL.TexParameterf(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);
            GL.TexParameterf(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
            GL.TexImage2D(TextureTarget.Texture2D, 0, InternalFormat.Rgba, Width, Height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, Pixels);

            if (GL.GetError() != ErrorCode.NoError)
                throw new Exception($"OpenGL has an error: {GL.GetError()}");

        }

        public static Texture LoadFromPng(string path, bool upload = true, bool useCache = true)
        {
            Image<Rgba32> image = Image.Load<Rgba32>(path);

            int width = image.Width;
            int height = image.Height;

            byte[] pixels = new byte[4 * image.Width * image.Height];
            image.CopyPixelDataTo(pixels);
            image.Dispose();

            Texture texture = new Texture(width, height, pixels);
            if (upload) texture.Upload();

            return texture;
        }
    }
}
