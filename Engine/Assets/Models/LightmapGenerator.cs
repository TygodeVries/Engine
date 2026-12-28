using Engine.Mathematics;
using Evergine.Bindings.XAtlas;
using System.Runtime.InteropServices;

namespace Engine.Assets.Models
{
    // This class is still a placeholder.
    // It is unsure if we end up keeping this lightmap system.
    public unsafe class LightmapGenerator
    {
        public static LightmapResult GenerateLightmap(Model model, uint resolution = 512, uint padding = 2)
        {
            Vector3[] positions = model.Position;
            Vector3[]? normals = model.Normal;
            Vector2[]? uvs = model.TexCoord;
            uint[] indices = model.Index;

            bool hasNormals = normals != null && normals.Length == positions.Length;
            bool hasUvs = uvs != null && uvs.Length == positions.Length;

            Atlas* atlas = XAtlas.Create();

            GCHandle posHandle = GCHandle.Alloc(positions, GCHandleType.Pinned);
            GCHandle idxHandle = GCHandle.Alloc(indices, GCHandleType.Pinned);
            GCHandle normHandle = hasNormals ? GCHandle.Alloc(normals, GCHandleType.Pinned) : default;
            GCHandle uvHandle = hasUvs ? GCHandle.Alloc(uvs, GCHandleType.Pinned) : default;

            try
            {
                MeshDecl meshDecl = new MeshDecl
                {
                    VertexCount = (uint)positions.Length,
                    VertexPositionData = (void*)posHandle.AddrOfPinnedObject(),
                    VertexPositionStride = (uint)sizeof(Vector3),

                    VertexNormalData = hasNormals ? (void*)normHandle.AddrOfPinnedObject() : null,
                    VertexNormalStride = hasNormals ? (uint)sizeof(Vector3) : 0,

                    VertexUvData = hasUvs ? (void*)uvHandle.AddrOfPinnedObject() : null,
                    VertexUvStride = hasUvs ? (uint)sizeof(Vector2) : 0,

                    IndexCount = (uint)indices.Length,
                    IndexData = (void*)idxHandle.AddrOfPinnedObject(),
                    IndexFormat = IndexFormat.Uint32
                };

                AddMeshError error = XAtlas.AddMesh(atlas, &meshDecl, 1);
                if (error != AddMeshError.Success)
                {
                    throw new InvalidOperationException($"XAtlas failed to add mesh: {error}");
                }

                ChartOptions chartOptions = new ChartOptions
                {
                    MaxIterations = 1,
                    StraightnessWeight = 6.0f,
                    NormalSeamWeight = 4.0f,
                    TextureSeamWeight = 0.5f,
                    MaxCost = 2.0f,
                    RoundnessWeight = 0.01f,
                    NormalDeviationWeight = 2.0f
                };

                PackOptions packOptions = new PackOptions
                {
                    Padding = padding,
                    Bilinear = 1,
                    Resolution = resolution,
                    BlockAlign = 0,
                    BruteForce = 0
                };

                XAtlas.Generate(atlas, &chartOptions, &packOptions);

                if (atlas->MeshCount == 0)
                {
                    throw new InvalidOperationException("XAtlas did not generate any output meshes.");
                }

                Mesh outputMesh = atlas->Meshes[0];

                int newVertexCount = (int)outputMesh.VertexCount;
                int newIndexCount = (int)outputMesh.IndexCount;

                Vector3[] newPositions = new Vector3[newVertexCount];
                Vector2[] lightmapUVs = new Vector2[newVertexCount];
                uint[] originalVertexMap = new uint[newVertexCount];
                uint[] newIndices = new uint[newIndexCount];

                float invWidth = atlas->Width > 0 ? 1.0f / atlas->Width : 0f;
                float invHeight = atlas->Height > 0 ? 1.0f / atlas->Height : 0f;

                for (int i = 0; i < newVertexCount; i++)
                {
                    Vertex v = outputMesh.VertexArray[i];

                    uint originalIdx = v.Xref;
                    originalVertexMap[i] = originalIdx;
                    newPositions[i] = positions[originalIdx];

                    lightmapUVs[i] = new Vector2(
                        v.Uv[0] * invWidth,
                        v.Uv[1] * invHeight
                    );
                }

                for (int i = 0; i < newIndexCount; i++)
                {
                    newIndices[i] = outputMesh.IndexArray[i];
                }

                return new LightmapResult
                {
                    Positions = newPositions,
                    LightmapUVs = lightmapUVs,
                    Indices = newIndices,
                    OriginalVertexIndices = originalVertexMap,
                    AtlasWidth = atlas->Width,
                    AtlasHeight = atlas->Height
                };
            }
            finally
            {
                if (posHandle.IsAllocated) posHandle.Free();
                if (idxHandle.IsAllocated) idxHandle.Free();
                if (normHandle.IsAllocated) normHandle.Free();
                if (uvHandle.IsAllocated) uvHandle.Free();
                if (atlas != null) XAtlas.Destroy(atlas);
            }
        }
    }

    public class LightmapResult
    {
        public Vector3[] Positions { get; set; } = Array.Empty<Vector3>();
        public Vector2[] LightmapUVs { get; set; } = Array.Empty<Vector2>();
        public uint[] Indices { get; set; } = Array.Empty<uint>();
        public uint[] OriginalVertexIndices { get; set; } = Array.Empty<uint>();

        public uint AtlasWidth { get; set; }
        public uint AtlasHeight { get; set; }
    }
}