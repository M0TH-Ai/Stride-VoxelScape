using Stride.Engine;
using Stride.Physics;
using Stride_VoxelScape;

namespace Stride_VoxelScape
{
    public class Rubix : SyncScript
    {
        public override async void Start()
        {
            var rigidBody = Entity.Get<RigidbodyComponent>();
            if (rigidBody == null) return;

            // An infinite loop to handle multiple collisions in case the first one isn't the player
            while (true)
            {
                var collision = await rigidBody.NewCollision();

                var otherEntity = rigidBody == collision.ColliderA.Entity ? collision.ColliderB.Entity : collision.ColliderA.Entity;

                var playerController = otherEntity.Get<PlayerController>();
                if (playerController != null)
                {
                    playerController.CollectRubix();
                    // Destroy the rubix
                    SceneSystem.SceneInstance.RootScene.Entities.Remove(Entity);
                    // Exit the loop and script since the entity is destroyed
                    return;
                }
            }
        }
    }
}
