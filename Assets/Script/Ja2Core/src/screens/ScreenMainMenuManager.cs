using UnityEngine;

namespace Ja2
{
	/// <summary>
	/// Main menu screen manager.
	/// </summary>
	public sealed class ScreenMainMenuManager :  SceneManagerSingleton, IModelMainMenu
	{
#region Fields Component
		/// <summary>
		/// Main menu music component.
		/// </summary>
		[SerializeField]
		private AudioSource? m_Music;

		/// <summary>
		/// Main menu view.
		/// </summary>
		[SerializeField]
		private UI.View.ViewMainMenu? m_MainMenuView;

		/// <summary>
		/// Credits screen.
		/// </summary>
		[SerializeField]
		private GameScreen? m_CreditsScreen;

		/// <summary>
		/// Preferences screen.
		/// </summary>
		[SerializeField]
		private GameScreen? m_PreferencesScreen;

		/// <summary>
		/// New game screen.
		/// </summary>
		[SerializeField]
		private GameScreen? m_NewGameScreen;
#endregion

#region Messages
		public void Start()
		{
			m_GameState.cursorManager.ChangeCursor(CursorType.Generic);
			m_GameState.cursorManager.ShowCursor();

			// UI initalization
			m_MainMenuView?.Initialize(
				new UI.ViewModel.ViewModelMainMenu(this)
			);

			// Load all the assets
			m_GameState.bootstrapManager!.assetRefMockerManager!.StopBatchMode(true);

			// Start the main menu music, if not already started
			m_GameState.bootstrapManager!.soundManager.AddMusicSource(m_Music!);
		}

		public void Update()
		{
			// New game
			if(m_GameState.inputManager.IsKeyDown(KeyCode.N))
				StartNewGame();
			// Saved game
			else if(m_GameState.inputManager.IsKeyDown(KeyCode.C))
				ContinueSaveGame();
			// Preferences
			else if(m_GameState.inputManager.IsKeyDown(KeyCode.O))
				ShowPreferences();
			// Credits
			else if(m_GameState.inputManager.IsKeyDown(KeyCode.S))
				ShowCredits();
			// Quit game
			else if(m_GameState.inputManager.IsKeyDown(KeyCode.Q))
				Quit();
		}
#endregion

#region Methods Public
		/// <inheritdoc/>
		public void StartNewGame()
		{
			m_GameState.screenManager.SetPendingScreen(m_NewGameScreen!,
				new GameScreenOptions()
				{
					destroyActiveSceen = true
				}
			);
		}

		/// <inheritdoc/>
		public void ContinueSaveGame()
		{
		}

		/// <inheritdoc/>
		public void ShowPreferences()
		{
			m_GameState.screenManager.SetPendingScreen(m_PreferencesScreen!,
				new GameScreenOptions()
				{
					destroyActiveSceen = true
				}
			);
		}

		/// <inheritdoc/>
		public void ShowCredits()
		{
			// Start the credits screen
			m_GameState.screenManager.SetPendingScreen(m_CreditsScreen!,
				new GameScreenOptions()
				{
					destroyActiveSceen = true
				}
			);
		}

		/// <inheritdoc/>
		public void Quit()
		{
			Application.Quit();
		}
#endregion

#region Methods Private
		/// <inheritdoc/>
		protected override void DoAwake()
		{
			m_GameState.bootstrapManager!.assetRefMockerManager!.StartBatchMode();
		}

		/// <inheritdoc/>
		protected override void DoOnDestroy()
		{
			m_MainMenuView?.Deinitialize();
		}
#endregion
	}
}
