namespace Engine.Mathematics
{
    public struct Matrix4
    {
        private OpenTK.Mathematics.Matrix4 _value;

        public readonly OpenTK.Mathematics.Matrix4 ToOpenTk() { return _value; }

        public Matrix4(OpenTK.Mathematics.Matrix4 value)
        {
            _value = value;
        }

        public static Matrix4 Identity =>
            new(OpenTK.Mathematics.Matrix4.Identity);

        // Translation

        public static Matrix4 CreateTranslation(float x, float y, float z)
        {
            return new Matrix4(
                OpenTK.Mathematics.Matrix4.CreateTranslation(x, y, z));
        }

        public static Matrix4 CreateTranslation(Vector3 position)
        {
            return CreateTranslation(position.x, position.y, position.z);
        }

        // Scale

        public static Matrix4 CreateScale(float x, float y, float z)
        {
            return new Matrix4(
                OpenTK.Mathematics.Matrix4.CreateScale(x, y, z));
        }

        public static Matrix4 CreateScale(float scale)
        {
            return CreateScale(scale, scale, scale);
        }

        public static Matrix4 CreateScale(Vector3 scale)
        {
            return CreateScale(scale.x, scale.y, scale.z);
        }

        // Rotation

        public static Matrix4 CreateRotationX(float angle)
        {
            return new Matrix4(
                OpenTK.Mathematics.Matrix4.CreateRotationX(angle));
        }

        public static Matrix4 CreateRotationY(float angle)
        {
            return new Matrix4(
                OpenTK.Mathematics.Matrix4.CreateRotationY(angle));
        }

        public static Matrix4 CreateRotationZ(float angle)
        {
            return new Matrix4(
                OpenTK.Mathematics.Matrix4.CreateRotationZ(angle));
        }

        public static Matrix4 CreateRotationXYZ(Vector3 rotation)
        {
            return new Matrix4(
                OpenTK.Mathematics.Matrix4.CreateRotationX(rotation.x) *
                OpenTK.Mathematics.Matrix4.CreateRotationY(rotation.y) *
                OpenTK.Mathematics.Matrix4.CreateRotationZ(rotation.z));
        }

        // Camera

        public static Matrix4 LookAt(
            Vector3 eye,
            Vector3 target,
            Vector3 up)
        {
            return new Matrix4(
                OpenTK.Mathematics.Matrix4.LookAt(eye.ToOpenTK(), target.ToOpenTK(), up.ToOpenTK()));
        }

        // Projection

        public static Matrix4 CreatePerspectiveFieldOfView(
            float fov,
            float aspectRatio,
            float nearPlane,
            float farPlane)
        {
            return new Matrix4(
                OpenTK.Mathematics.Matrix4.CreatePerspectiveFieldOfView(
                    fov * EngineMath.DegToRad,
                    aspectRatio,
                    nearPlane,
                    farPlane));
        }

        public static Matrix4 CreateOrthographic(
            float width,
            float height,
            float nearPlane,
            float farPlane)
        {
            return new Matrix4(
                OpenTK.Mathematics.Matrix4.CreateOrthographic(
                    width,
                    height,
                    nearPlane,
                    farPlane));
        }

        // Multiplication

        public static Matrix4 operator *(Matrix4 a, Matrix4 b)
        {
            return new Matrix4(a._value * b._value);
        }

        // Conversion
        public static implicit operator OpenTK.Mathematics.Matrix4(Matrix4 value)
            => value._value;

        public static implicit operator Matrix4(
            OpenTK.Mathematics.Matrix4 value)
            => new(value);

        public readonly Matrix4 Inverted()
        {
            return new Matrix4(_value.Inverted());
        }

        public void Invert()
        {
            _value = _value.Inverted();
        }
    }
}
