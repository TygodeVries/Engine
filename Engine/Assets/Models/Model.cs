using Engine.Mathematics;
using OpenTK.Graphics.OpenGL;

namespace Engine.Assets.Models
{
    public class Model
    {
        public Vector3[] Position { get; private set; }
        public Vector3[] Normal { get; private set; }
        public Vector2[] TexCoord { get; private set; }
        public Vector2[] LightmapUV { get; private set; }
        public uint[] Index { get; private set; }
        private const int POSITION_ATTRIBUTE = 0;
        private const int NORMAL_ATTRIBUTE = 1;
        private const int TEXCOORD_ATTRIBUTE = 2;
        private const int LIGHTMAP_ATTRIBUTE = 3;

        public Model(Vector3[] positions, uint[] indices, Vector3[]? normals = null, Vector2[]? texCoords = null)
        {
            this.Position = positions;
            this.Index = indices;
            this.Normal = normals ?? Array.Empty<Vector3>();
            this.TexCoord = texCoords ?? Array.Empty<Vector2>();
            this.LightmapUV = Array.Empty<Vector2>();
        }

        public int Id { get; private set; } = -1;
        public bool Uploaded { get; private set; }
        public void Upload()
        {
            if (Uploaded)
                return;

            Uploaded = true;

            Id = GL.GenVertexArray();
            Update();
        }

        private readonly List<int> VBOs = new();

        private void Update()
        {
            Validate();

            foreach (int i in VBOs)
                GL.DeleteBuffer(i);

            VBOs.Clear();

            GL.BindVertexArray(Id);

            // Vertex
            int vbo = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);

            float[] flatten = Vector3.ToSimple(Position); // GL does not understand vector3 so we turn it into float[]
            GL.BufferData(BufferTarget.ArrayBuffer, flatten.Length * sizeof(float), flatten, BufferUsage.StaticDraw);

            // Index
            int ebo = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, ebo);
            GL.BufferData(BufferTarget.ElementArrayBuffer, Index.Length * sizeof(uint), Index, BufferUsage.StaticDraw);
            VBOs.Add(ebo);

            // Attributes
            AddAttribute(Vector3.ToSimple(Position), POSITION_ATTRIBUTE, 3);

            if (Normal.Length > 0)
                AddAttribute(Vector3.ToSimple(Normal), NORMAL_ATTRIBUTE, 3);

            if (TexCoord.Length > 0)
                AddAttribute(Vector2.ToSimple(TexCoord), TEXCOORD_ATTRIBUTE, 2);

            if (LightmapUV.Length > 0)
                AddAttribute(Vector2.ToSimple(LightmapUV), LIGHTMAP_ATTRIBUTE, 2);


            // Clean up!
            GL.BindVertexArray(0);
        }

        private void Validate()
        {
            if (Position.Length == 0)
                throw new Exception("Model has no vertices!");

            if (Normal.Length > 0 && Normal.Length != Position.Length)
                throw new Exception("Normal count does not match vertex count!");

            if (TexCoord.Length > 0 && TexCoord.Length != Position.Length)
                throw new Exception("UV count does not match vertex count!");

            if (LightmapUV.Length > 0 && LightmapUV.Length != Position.Length)
                throw new Exception("Lightmap UV count does not match vertex count!");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="values"></param>
        /// <param name="position"></param>
        /// <param name="valueSize">The amount of floats per attribute, so 2 for Vector2, 3 for Vector3</param>
        private void AddAttribute(float[] values, uint position, int valueSize)
        {
            int id = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, id);
            GL.BufferData(BufferTarget.ArrayBuffer, values.Length * sizeof(float), values, BufferUsage.StaticDraw);
            GL.VertexAttribPointer(position, valueSize, VertexAttribPointerType.Float, false, valueSize * sizeof(float), 0);
            GL.EnableVertexAttribArray(position);

            VBOs.Add(id);
        }

        /// <summary>
        /// Generates a lightmap UV for the model.
        /// This also re-orders the indexes to better fit agains UV seams.
        /// </summary>
        /// <param name="resolution"></param>
        /// <param name="padding"></param>
        public void GenerateLightmap(uint resolution = 512, uint padding = 2)
        {
            LightmapResult result = LightmapGenerator.GenerateLightmap(this, resolution, padding);

            this.Position = Reorder(this.Position, result.OriginalVertexIndices);
            this.Normal = Reorder(this.Normal, result.OriginalVertexIndices);
            this.TexCoord = Reorder(this.TexCoord, result.OriginalVertexIndices);

            this.LightmapUV = result.LightmapUVs;
            this.Index = result.Indices;
        }


        public static T[] Reorder<T>(T[] source, uint[] xrefMap)
        {
            if (source == null || source.Length == 0)
            {
                return Array.Empty<T>();
            }

            T[] reordered = new T[xrefMap.Length];
            for (int i = 0; i < xrefMap.Length; i++)
            {
                reordered[i] = source[xrefMap[i]];
            }

            return reordered;
        }
    }
}
