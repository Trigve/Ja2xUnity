using System;
using System.Threading;

using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ja2
{
	/// <summary>
	/// Global service provider for the game state.
	/// </summary>
	[CreateAssetMenu(menuName = "JA2/Create Game State")]
	public sealed class GameStateServiceProvider : ScriptableObjectSingleton<GameStateServiceProvider>
	{
#region Fields Component
		/// <summary>
		/// Game state implementation.
		/// </summary>
		[SerializeField]
		private GameState m_GameStateImpl = null!;
#endregion

#region Properties
		/// <summary>
		/// Mouse system manager.
		/// </summary>
		public MouseSystemManager mouseSystemManager => m_GameStateImpl.mouseSystemManager;

		/// <summary>
		/// VFS manager.
		/// </summary>
		public Vfs.VfsManager vfsManager => m_GameStateImpl.vfsManager;

		/// <summary>
		/// Input manager.
		/// </summary>
		public InputManager inputManager => m_GameStateImpl.inputManager;

		/// <summary>
		/// Screen manager.
		/// </summary>
		public ScreenManager screenManager => m_GameStateImpl.screenManager;

		/// <summary>
		/// Asset manager.
		/// </summary>
		public AssetManager assetManager => m_GameStateImpl.assetManager;

		/// <summary>
		/// Cursor manager.
		/// </summary>
		public CursorManager cursorManager => m_GameStateImpl.cursorManager;

		/// <summary>
		/// Get the new cancelation token.
		/// </summary>
		public CancellationToken cancellationToken => m_GameStateImpl.cancellationToken;

		/// <summary>
		/// Currently active camera.
		/// </summary>
		public Camera? activeCamera => m_GameStateImpl.activeCamera;

		/// <summary>
		/// Registered bootstrap manager.
		/// </summary>
		public IBootstrapManager? bootstrapManager { get; set; }

		/// <summary>
		/// Current game session in use.
		/// </summary>
		internal GameSession? gameSession
		{
			get => m_GameStateImpl.gameSession;
			set => m_GameStateImpl.gameSession = value;
		}

		/// <summary>
		/// Game settings.
		/// </summary>
		internal GameSettings gameSettings
		{
			get => m_GameStateImpl.gameSettings;
			set => m_GameStateImpl.gameSettings = value;
		}

#if UNITY_EDITOR
		/// <summary>
		/// Original scene, that was loaded when the playback was started.
		/// </summary>
		public GameScreen? originalScene
		{
			get;
			private set;
		}
#endif
#endregion

#region Events
		/// <summary>
		/// Event called during initialization.
		/// </summary>
		public event Action? eventStart;

		/// <summary>
		/// Event called during update on each frame.
		/// </summary>
		public event Action? eventUpdate;
#endregion

#region Messages Editor
#if UNITY_EDITOR
		private void OnValidate()
		{
			// Set the bootstrapping scene, if specified
			if(!string.IsNullOrEmpty(m_GameStateImpl.bootstrapScene))
				UnityEditor.SceneManagement.EditorSceneManager.playModeStartScene = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.SceneAsset>(m_GameStateImpl.bootstrapScene);
		}
#endif
#endregion

#region Methods Public
		/// <summary>
		/// Associate the given scene manager for the given scene.
		/// </summary>
		/// <param name="SceneActive">Scene, for which the scene manager is set.</param>
		/// <param name="Manager">Scene manager to set.</param>
		public void SetSceneManager(Scene SceneActive, SceneManagerSingleton Manager)
		{
			m_GameStateImpl.SetSceneManager(SceneActive,
				Manager
			);
		}

		/// <summary>
		/// Get the scene manager for the given scene.
		/// </summary>
		/// <param name="SceneActive">Scene for which the scene manager is gathered.</param>
		/// <returns><see cref="SceneManagerSingleton"/> for the given scene.</returns>
		public SceneManagerSingleton SceneManagerForScene(Scene SceneActive)
		{
			return m_GameStateImpl.SceneManagerForScene(SceneActive);
		}

		/// <summary>
		/// Remove the scene manager for the given scene.
		/// </summary>
		/// <param name="SceneActive">Scene, for which to remove scene manager.</param>
		public void RemoveSceneManager(Scene SceneActive)
		{
			m_GameStateImpl.RemoveSceneManager(SceneActive);
		}
#endregion

#region Methods Private
		/// <inheritdoc />
		protected override void DoInitialize()
		{
			Ja2Logger.LogInfo("Initializing game state ...");

			m_GameStateImpl.Initialize();

			eventStart?.Invoke();
		}

		/// <inheritdoc />
		protected override void DoOnSceneLoaded()
		{
			Ja2Logger.LogInfo("Initializing game state scene objects");

			m_GameStateImpl.HandleSceneLoad();
		}

		/// <summary>
		/// Update the game state.
		/// </summary>
		protected override void DoUpdate()
		{
			m_GameStateImpl.HandleUpdate();

			eventUpdate?.Invoke();
		}

		/// <inheritdoc />
		protected override void DoDeinitialize()
		{
			m_GameStateImpl.Deinitialize();
			bootstrapManager = null;

			eventStart = null;
			eventUpdate = null;
			gameSession = null;
		}
#endregion

#region Methods Private Editor
#if UNITY_EDITOR
		/// <inheritdoc />
		protected override void DoExitEditorMode()
		{
			// Find the game screen by the scene name
			originalScene = ScreenManager.FindScreenBySceneName(
				UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene().name
			);
		}

		/// <inheritdoc />
		protected override void DoDeinitializeEditor()
		{
			m_GameStateImpl.DeinitializeEditor();
		}
#endif
#endregion
	}

}
