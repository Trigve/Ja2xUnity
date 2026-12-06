using System.Threading;

using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ja2
{
	/// <summary>
	/// Abstract base class for game state implementations.
	/// </summary>
	public abstract class GameState : ScriptableObject
	{
#region Properties
		/// <summary>
		/// Mouse system manager.
		/// </summary>
		public abstract MouseSystemManager mouseSystemManager { get; }

		/// <summary>
		/// VFS manager.
		/// </summary>
		public abstract Vfs.VfsManager vfsManager { get; }

		/// <summary>
		/// Input manager.
		/// </summary>
		public abstract InputManager inputManager { get; }

		/// <summary>
		/// Screen manager.
		/// </summary>
		public abstract ScreenManager screenManager { get; }

		/// <summary>
		/// Asset manager.
		/// </summary>
		public abstract AssetManager assetManager { get; }

		/// <summary>
		/// Cursor manager.
		/// </summary>
		public abstract CursorManager cursorManager { get; }

		/// <summary>
		/// Get the new cancelation token.
		/// </summary>
		public abstract CancellationToken cancellationToken { get; }

		/// <summary>
		/// Currently active camera.
		/// </summary>
		public abstract Camera? activeCamera { get; }

		/// <summary>
		/// Bootstrap scene that needs to be load as the first scene during playback.
		/// </summary>
		public abstract string bootstrapScene { get; }

		/// <summary>
		/// Current game session in use.
		/// </summary>
		internal abstract GameSession? gameSession { get; set; }

		/// <summary>
		/// Game settings.
		/// </summary>
		internal abstract GameSettings gameSettings { get; set; }
#endregion

#region Methods Public
		/// <summary>
		/// Initialize the game state.
		/// </summary>
		public abstract void Initialize();

		/// <summary>
		/// Called when scene is loaded. Operations that needs the scene present should be done here.
		/// </summary>
		public abstract void HandleSceneLoad();

		/// <summary>
		/// Update tick.
		/// </summary>
		public abstract void HandleUpdate();

		/// <summary>
		/// Deinitialization.
		/// </summary>
		public abstract void Deinitialize();

#if UNITY_EDITOR
		/// <summary>
		/// Deinitialization method called in editor only.
		/// </summary>
		public abstract void DeinitializeEditor();
#endif

		/// <summary>
		/// Associate the given scene manager for the given scene.
		/// </summary>
		/// <param name="SceneActive">Scene, for which the scene manager is set.</param>
		/// <param name="Manager">Scene manager to set.</param>
		public abstract void SetSceneManager(Scene SceneActive, SceneManagerSingleton Manager);

		/// <summary>
		/// Get the scene manager for the given scene.
		/// </summary>
		/// <param name="SceneActive">Scene for which the scene manager is gathered.</param>
		/// <returns><see cref="SceneManagerSingleton"/> for the given scene.</returns>
		public abstract SceneManagerSingleton SceneManagerForScene(Scene SceneActive);

		/// <summary>
		/// Remove the scene manager for the given scene.
		/// </summary>
		/// <param name="SceneActive">Scene, for which to remove scene manager.</param>
		public abstract void RemoveSceneManager(Scene SceneActive);
#endregion
	}
}
