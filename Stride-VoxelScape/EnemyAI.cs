using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Physics;

namespace Stride_VoxelScape
{
    public class EnemyAI : SyncScript
    {
        public float Speed { get; set; } = 2.0f;
        public Vector3 StartPoint { get; set; }
        public Vector3 EndPoint { get; set; }

        private Vector3 target;
        private RigidbodyComponent rigidBody;

        public override void Start()
        {
            rigidBody = Entity.Get<RigidbodyComponent>();
            if (rigidBody == null)
            {
                Enabled = false;
                return;
            }

            Entity.Transform.Position = StartPoint;
            target = EndPoint;
        }

        public void TakeDamage()
        {
            // For now, just destroy the enemy
            SceneSystem.SceneInstance.RootScene.Entities.Remove(Entity);
        }

        public override void Update()
        {
            if (Vector3.Distance(Entity.Transform.Position, target) < 1.0f)
            {
                target = (target == StartPoint) ? EndPoint : StartPoint;
            }

            var direction = target - Entity.Transform.Position;
            direction.Normalize();

            var velocity = rigidBody.LinearVelocity;
            velocity.X = direction.X * Speed;
            velocity.Z = direction.Z * Speed;
            // Preserve Y velocity for gravity
            rigidBody.LinearVelocity = velocity;
        }
    }
}
