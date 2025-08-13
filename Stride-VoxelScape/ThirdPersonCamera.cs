using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Input;

namespace Stride_VoxelScape
{
    public class ThirdPersonCamera : SyncScript
    {
        public Entity Target { get; set; }
        public Vector3 Offset { get; set; } = new Vector3(0, 2, 5);
        public float RotationSpeed { get; set; } = 1.0f;

        private float yaw;
        private float pitch;

        public override void Start()
        {
            var rotation = Matrix.RotationQuaternion(Entity.Transform.Rotation);
            yaw = MathF.Atan2(-rotation.M31, rotation.M11);
            pitch = MathF.Asin(rotation.M21);
        }

        public override void Update()
        {
            if (Input.IsMouseButtonDown(MouseButton.Right))
            {
                Input.LockMousePosition();
                Game.IsMouseVisible = false;

                yaw -= Input.MouseDelta.X * RotationSpeed;
                pitch -= Input.MouseDelta.Y * RotationSpeed;
                pitch = MathUtil.Clamp(pitch, -MathUtil.PiOverTwo * 0.8f, MathUtil.PiOverTwo * 0.8f);
            }
            else
            {
                Input.UnlockMousePosition();
                Game.IsMouseVisible = true;
            }

            if (Target != null)
            {
                var rotation = Quaternion.RotationYawPitchRoll(yaw, pitch, 0);
                var finalOffset = Vector3.Transform(Offset, rotation);

                Entity.Transform.Position = Target.Transform.Position + finalOffset;
                Entity.Transform.LookAt(Target.Transform.Position + new Vector3(0, 1, 0)); // Look slightly above the target's origin
            }
        }
    }
}
