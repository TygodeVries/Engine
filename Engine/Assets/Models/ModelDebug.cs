using Engine.Mathematics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
namespace Engine.Assets.Models
{
    // Stop complaining, I am checking.
#pragma warning disable CA1416 // Validate platform compatibility
    public class ModelDebug
    {
        public static void ExportLightmap(Model model, string path, int resolution = 512)
        {
            if (!OperatingSystem.IsWindows())
            {
                throw new Exception("This function is only available on Windows.");
                return;
            }

            if (model.LightmapUV == null || model.LightmapUV.Length == 0)
            {
                throw new InvalidOperationException("VertexArrayId does not have generated LightmapUVs.");
            }
            using Bitmap bitmap = new(resolution, resolution, PixelFormat.Format32bppArgb);

            using Graphics graphics = Graphics.FromImage(bitmap);

            graphics.Clear(Color.Black);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using Brush fillBrush = new SolidBrush(Color.FromArgb(40, 255, 0, 0));
            using Pen pen = new Pen(Color.Red, 1.0f);

            float scale = resolution - 1;

            for (int i = 0; i < model.Index.Length; i += 3)
            {
                Vector2 uv0 = model.LightmapUV[model.Index[i]];
                Vector2 uv1 = model.LightmapUV[model.Index[i + 1]];
                Vector2 uv2 = model.LightmapUV[model.Index[i + 2]];

                PointF[] triangle = new PointF[]
                {
                    new PointF(uv0.x * scale, uv0.y * scale),
                    new PointF(uv1.x * scale, uv1.y * scale),
                    new PointF(uv2.x * scale, uv2.y * scale)
                };

                graphics.FillPolygon(fillBrush, triangle);
                graphics.DrawPolygon(pen, triangle);
            }

            bitmap.Save(path, ImageFormat.Png);
        }

    }
}