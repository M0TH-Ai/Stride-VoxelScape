using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Input;
using Stride.Physics;
using System.Linq;

namespace Stride_VoxelScape
{
    public class PlayerController : SyncScript
    {
        public float MoveSpeed { get; set; } = 5.0f;
        public float JumpSpeed { get; set; } = 5.0f;

        public CameraComponent Camera { get; set; }

        private CharacterComponent character;
        private Vector3 moveDirection;

        public override void Start()
        {
            character = Entity.Get<CharacterComponent>();
            if (character == null)
            {
                Enabled = false;
                return;
            }

            // Find the camera in the scene if it's not set
            if (Camera == null)
            {
                Camera = SceneSystem.SceneInstance.RootScene.Entities.Select(e => e.Get<CameraComponent>()).FirstOrDefault(c => c != null);
            }
        }

        public int RubixCount { get; private set; } = 0;
        public Stride.UI.Controls.TextBlock RubixCounterText { get; set; }

        public void CollectRubix()
        {
            RubixCount++;
            if (RubixCounterText != null)
            {
                RubixCounterText.Text = $"Rubix: {RubixCount}";
            }
        }

        public override void Update()
        {
            moveDirection = Vector3.Zero;

            // Input
            if (Input.IsKeyDown(Keys.W) || Input.IsKeyDown(Keys.Up))
                moveDirection.Z = -1;
            if (Input.IsKeyDown(Keys.S) || Input.IsKeyDown(Keys.Down))
                moveDirection.Z = 1;
            if (Input.IsKeyDown(Keys.A) || Input.IsKeyDown(Keys.Left))
                moveDirection.X = -1;
            if (Input.IsKeyDown(Keys.D) || Input.IsKeyDown(Keys.Right))
                moveDirection.X = 1;

            // Movement
            if (Camera != null)
            {
                var forward = Vector3.Cross(Vector3.UnitY, Camera.Entity.Transform.Rotation.GetRight());
                var right = Vector3.Cross(Camera.Entity.Transform.Rotation.GetForward(), Vector3.UnitY);

                var worldMove = forward * moveDirection.Z + right * moveDirection.X;
                worldMove.Normalize();

                var velocity = character.Velocity;
                velocity.X = worldMove.X * MoveSpeed;
                velocity.Z = worldMove.Z * MoveSpeed;

                character.SetVelocity(velocity);
            }

            // Jumping
            if (Input.IsKeyPressed(Keys.Space))
            {
                if (character.IsGrounded)
                {
                    character.Jump(new Vector3(0, JumpSpeed, 0));
                }
            }

            if (Input.IsKeyPressed(Keys.F))
            {
                Attack();
            }
        }

        private void Attack()
        {
            var physics = this.GetSimulation();
            if (Camera == null) return;

            var raycastStart = Camera.Entity.Transform.Position;
            var forward = Camera.Entity.Transform.Rotation.GetForward();
            var raycastEnd = raycastStart + forward * 10; // 10 units range

            var result = physics.Raycast(raycastStart, raycastEnd);

            if (result.Succeeded && result.Collider.Entity != null)
            {
                var enemyAI = result.Collider.Entity.Get<EnemyAI>();
                if (enemyAI != null)
                {
                    enemyAI.TakeDamage();
                }
            }
        }
    }
}
