using Stride.Engine;
using Stride.Games;
using Voxelscape.Stride.Game.Scenes.Streaming;

namespace Voxelscape.Stride.Game
{
	/// <summary>
	///
	/// </summary>
	public class VoxelscapeGame : global::Stride.Engine.Game
	{
		private bool updatedOnce = false;

		/// <inheritdoc />
		protected override void BeginRun()
		{
			base.BeginRun();
		}

		protected override void Update(GameTime gameTime)
		{
			base.Update(gameTime);
			if (!updatedOnce)
			{
				var sceneController = new Entity(nameof(StreamingSceneController));
				sceneController.Add(new StreamingSceneController(this));
				SceneSystem.SceneInstance.RootScene.Entities.Add(sceneController);

				// Player setup
				var player = new Entity("Player");
				player.Transform.Position = new global::Stride.Core.Mathematics.Vector3(0, 40, 0);

				var playerModel = new Stride.Rendering.ModelComponent(
					Stride.Graphics.GeometricPrimitive.Sphere.New(GraphicsDevice).ToMeshDraw()
				);
				player.Add(playerModel);

				var characterComponent = new Stride.Physics.CharacterComponent();
				player.Add(characterComponent);

				var playerController = new Stride_VoxelScape.PlayerController();
				player.Add(playerController);

				SceneSystem.SceneInstance.RootScene.Entities.Add(player);

				// Camera setup
				var cameraEntity = SceneSystem.SceneInstance.RootScene.Entities.FirstOrDefault(e => e.Get<CameraComponent>() != null);
				if (cameraEntity != null)
				{
					// We don't need the basic controller anymore
					var basicController = cameraEntity.Get<Stride_VoxelScape.BasicCameraController>();
					if (basicController != null)
					{
						cameraEntity.Remove(basicController);
					}

					var thirdPersonCamera = new Stride_VoxelScape.ThirdPersonCamera
					{
						Target = player,
						Offset = new global::Stride.Core.Mathematics.Vector3(0, 3, 10)
					};
					cameraEntity.Add(thirdPersonCamera);

					playerController.Camera = cameraEntity.Get<CameraComponent>();
				}

				// UI Setup
				var uiEntity = new Entity("UI");
				var uiComponent = new Stride.UI.UIComponent
				{
					Page = new Stride.UI.UIPage { RootElement = new Stride.UI.Controls.StackPanel() }
				};
				uiEntity.Add(uiComponent);
				SceneSystem.SceneInstance.RootScene.Entities.Add(uiEntity);

				var rubixText = new Stride.UI.Controls.TextBlock
				{
					Text = "Rubix: 0",
					TextColor = Stride.Core.Mathematics.Color.White,
					HorizontalAlignment = Stride.UI.HorizontalAlignment.Left,
					VerticalAlignment = Stride.UI.VerticalAlignment.Top,
					Margin = new Stride.UI.Thickness(15, 15, 0, 0)
				};
				((Stride.UI.Controls.StackPanel)uiComponent.Page.RootElement).Children.Add(rubixText);
				playerController.RubixCounterText = rubixText;


				// Spawn some Rubix
				for (int i = 0; i < 10; i++)
				{
					var rubixEntity = new Entity($"Rubix_{i}");
					rubixEntity.Transform.Position = new global::Stride.Core.Mathematics.Vector3(i * 2, 35, 5);

					var rubixModel = new Stride.Rendering.ModelComponent(
						Stride.Graphics.GeometricPrimitive.Cube.New(GraphicsDevice).ToMeshDraw()
					);
					rubixEntity.Add(rubixModel);

					var rubixRigidbody = new Stride.Physics.RigidbodyComponent
					{
						IsTrigger = true,
						ColliderShape = new Stride.Physics.BoxColliderShape(true, global::Stride.Core.Mathematics.Vector3.One)
					};
					rubixEntity.Add(rubixRigidbody);

					rubixEntity.Add(new Stride_VoxelScape.Rubix());

					SceneSystem.SceneInstance.RootScene.Entities.Add(rubixEntity);
				}

				// Spawn an Enemy
				var enemyEntity = new Entity("Enemy");

				var enemyModel = new Stride.Rendering.ModelComponent(
					Stride.Graphics.GeometricPrimitive.Cylinder.New(GraphicsDevice).ToMeshDraw()
				);
				enemyEntity.Add(enemyModel);

				var enemyRigidbody = new Stride.Physics.RigidbodyComponent();
				enemyEntity.Add(enemyRigidbody);

				var enemyAI = new Stride_VoxelScape.EnemyAI
				{
					StartPoint = new global::Stride.Core.Mathematics.Vector3(10, 35, 10),
					EndPoint = new global::Stride.Core.Mathematics.Vector3(20, 35, 10)
				};
				enemyEntity.Add(enemyAI);

				SceneSystem.SceneInstance.RootScene.Entities.Add(enemyEntity);
			}
			updatedOnce = true;
		}
	}
}
