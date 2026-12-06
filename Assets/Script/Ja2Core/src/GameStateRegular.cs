using System.Collections.Generic;
using System.IO;
using System.Threading;

using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.SceneManagement;

namespace Ja2
{
	/// <summary>
	/// Regular game state used for the editor and player.
	/// </summary>
	[CreateAssetMenu(menuName = "JA2/Create Game State Regular")]
	public sealed class GameStateRegular : GameState
	{
#region Fields Component
		/// <summary>
		/// Mouse system manager.
		/// </summary>
		[SerializeField]
		private MouseSystemManager? m_MouseSystemManager;

		/// <summary>
		/// Random manager.
		/// </summary>
		[SerializeField ]
		private RandomManager? m_RandomManager;

		/// <summary>
		/// Virtual file system manager.
		/// </summary>
		[SerializeField]
		private Vfs.VfsManager? m_VfsManager;

		/// <summary>
		/// Input manager.
		/// </summary>
		[SerializeField]
		private InputManager? m_InputManager;

		/// <summary>
		/// Screen manager.
		/// </summary>
		[SerializeField]
		private ScreenManager? m_ScreenManager;

		/// See <see cref="assetManager"/>.
		[SerializeField]
		private AssetManager? m_AssetManager;

		/// <summary>
		/// See <see cref="cursorManager"/>.
		/// </summary>
		[SerializeField]
		private CursorManager? m_CursorManager;

		/// <summary>
		/// Game setting data.
		/// </summary>
		[SerializeField]
		private AssetGameSettingsData? m_GameSettingsData;

		/// <summary>
		/// Camera prefab.
		/// </summary>
		[SerializeField]
		private GameObject? m_CameraPrefab;

		/// <summary>
		/// Bootstrapping scene.
		/// </summary>
		[SerializeField]
		private string m_BootstrapScene = string.Empty;
#endregion

#region Fields
		/// <summary>
		/// Global cancellation token.
		/// </summary>
		private CancellationTokenSource? m_CancellationTokenSource;

		/// <summary>
		/// Active camera backing field.
		/// </summary>
		private Camera? m_ActiveCamera;

		/// <summary>
		/// Scene managers associated for the given scens.
		/// </summary>
		private Dictionary<Scene, SceneManagerSingleton>? m_SceneManagers;

		/// <summary>
		/// See <see cref="gameSettings"/>;
		/// </summary>
		private GameSettings? m_GameSettings;
#endregion

#region Properties
		/// <inheritdoc/>
		public override MouseSystemManager mouseSystemManager => m_MouseSystemManager!;

		/// <inheritdoc/>
		public override Vfs.VfsManager vfsManager => m_VfsManager!;

		/// <inheritdoc/>
		public override InputManager inputManager => m_InputManager!;

		/// <inheritdoc/>
		public override ScreenManager screenManager => m_ScreenManager!;

		/// <inheritdoc/>
		public override AssetManager assetManager => m_AssetManager!;

		/// <inheritdoc/>
		public override CursorManager cursorManager => m_CursorManager!;

		/// <inheritdoc/>
		public override CancellationToken cancellationToken => m_CancellationTokenSource?.Token ?? CancellationToken.None;

		/// <inheritdoc/>
		public override Camera? activeCamera => m_ActiveCamera;

		/// <inheritdoc/>
		public override string bootstrapScene => m_BootstrapScene;

		/// <summary>
		/// Current game session in use.
		/// </summary>
		internal override GameSession? gameSession { get; set; }

		/// <inheritdoc/>
		internal override GameSettings gameSettings
		{
			get => m_GameSettings!;
			set => m_GameSettings = value;
		}
#endregion

#region Methods Public
		/// <inheritdoc/>
		public override void Initialize()
		{
			Assert.IsNotNull(m_MouseSystemManager);
			Assert.IsNotNull(m_RandomManager);
			Assert.IsNotNull(m_VfsManager);
			Assert.IsNotNull(m_InputManager);
			Assert.IsNotNull(m_ScreenManager);
			Assert.IsNotNull(m_AssetManager);
			Assert.IsNotNull(m_CursorManager);

			m_SceneManagers = new Dictionary<Scene, SceneManagerSingleton>();
			m_CancellationTokenSource = new CancellationTokenSource();

			// Settings file exist
			if(File.Exists(Ja2Settings.settingsPath))
			{
				// Reader for the settings file
				using var file_reader = new StreamReader(
					new FileStream(Ja2Settings.settingsPath,
						FileMode.Open
					)
				);

				m_GameSettings = new GameSettings(m_GameSettingsData!,
					new IniFile(file_reader)
				);
			}
			// Defaults settings
			else
				m_GameSettings = new GameSettings(m_GameSettingsData!);

			m_MouseSystemManager!.Initialize();
			m_RandomManager!.Initialize();
			m_VfsManager!.Initialize();
			m_InputManager!.Initialize();
			m_AssetManager!.Initialize();
			m_ScreenManager!.Initialize(cancellationToken);
			m_CursorManager!.Initialize();
		}

		/// <inheritdoc/>
		public override void HandleSceneLoad()
		{
			// Create the objects that needs the scene be present already.
			Assert.IsNotNull(m_CameraPrefab);
			m_ActiveCamera = Instantiate(m_CameraPrefab!).GetComponent<Camera>();
		}

		/// <inheritdoc/>
		public override void HandleUpdate()
		{
			m_InputManager!.Update();
			m_ScreenManager!.UpdateManager();
		}

		/// <inheritdoc/>
		public override void Deinitialize()
		{
			m_CancellationTokenSource?.Cancel();

			m_GameSettings = null;
			m_CursorManager!.Deinitialize();
			m_MouseSystemManager!.Deinitialize();
			m_RandomManager!.Deinitialize();
			m_VfsManager!.Deinitialize();
			m_InputManager!.Deinitialize();
			m_ScreenManager!.Deinitialize();
			m_AssetManager!.Deinitialize();

			m_CancellationTokenSource?.Dispose();
			m_CancellationTokenSource = null;
			m_ActiveCamera = null;
		}

#if UNITY_EDITOR
		/// <inheritdoc/>
		public override void DeinitializeEditor()
		{
			m_SceneManagers = null;
		}
#endif

		/// <inheritdoc/>
		public override void SetSceneManager(Scene SceneActive, SceneManagerSingleton Manager)
		{
			m_SceneManagers![SceneActive] = Manager;
		}

		/// <inheritdoc/>
		public override SceneManagerSingleton SceneManagerForScene(Scene SceneActive)
		{
			return m_SceneManagers![SceneActive];
		}

		/// <inheritdoc/>
		public override void RemoveSceneManager(Scene SceneActive)
		{
			m_SceneManagers!.Remove(SceneActive);
		}
#endregion
	}
}
