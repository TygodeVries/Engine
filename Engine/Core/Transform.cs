using Engine.Mathematics;

namespace Engine.Core
{
    public class Transform
    {
        public Vector3 Position = Vector3.Zero;
        public Vector3 Rotation = Vector3.Zero;    // radians
        public Vector3 Scale = new(1, 1, 1);

        public Matrix4 Matrix =>
            Matrix4.CreateScale(Scale) *
            Matrix4.CreateRotationXYZ(Rotation) *
            Matrix4.CreateTranslation(Position);

    }
}
