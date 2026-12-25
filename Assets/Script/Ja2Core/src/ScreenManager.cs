using System;
using System.Threading;

using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.SceneManagement;

using Cysharp.Threading.Tasks;

using ZLinq;

namespace Ja2
{
	/// <summary>
	/// Screen manager.
	/// </summary>
	[CreateAssetMenu(menuName = "JA2/Create Screen Manager")]
	public sealed class ScreenManager : ScriptableObjectManager<ScreenManager>
	{
#region Fields
		/// <summary>
		/// Set/get current screen.
		/// </summary>
		[HistoricName("guiCurrentScreen")]
		private GameScreenData? m_CurrentScreen;

		/// <summary>
		/// Previous screen, if any.
		/// </summary>
		[HistoricName("guiPreviousScreen")]
		private GameScreenData? m_PreviousScreen;

		/// <summary>
		/// Pending screen, if any.
		/// </summary>
		[HistoricName("guiPendingScreen")]
		private GameScreenData? m_PendingScreen;

		/// <summary>
		/// Current task for changing the screens.
		/// </summary>
		private UniTaskVoid? m_Task;

		/// <summary>
		/// Cancelation token.
		/// </summary>
		private CancellationToken m_CancellationToken;
#endregion

#region Properties
		/// <summary>
		/// Returns true, if there is scene loading in progress. Otherwise, false.
		/// </summary>
		public bool isSceneLoading { get; private set; }
#endregion

#region Events
		/// <summary>
		/// Event called after the screen has been loaded.
		/// </summary>
		public event Action? eventScreenLoaded;
#endregion

#region Methods Public Static
#if UNITY_EDITOR
		/// <summary>
		/// Find the game screen by scene name.
		/// </summary>
		/// <param name="SceneName">Scene name.</param>
		/// <returns>GameScreen instance if found. Otherwise, null.</returns>
		internal static GameScreen? FindScreenBySceneName(string SceneName)
		{
			// Get all GameScreen objects
			return UnityEditor.AssetDatabase.FindAssetGUIDs(
				string.Format("t:{0}",
					nameof(GameScreen)
				)
			)
			.AsValueEnumerable()
			.Select(Guid => UnityEditor.AssetDatabase.LoadAssetByGUID<GameScreen>(Guid))
			// Only find the one with the given name
			.FirstOrDefault(Asset => Asset != null && Asset.name == SceneName)
			;
		}
#endif
#endregion

#region Methods Private
		/// <summary>
		/// Set the new pending screen.
		/// </summary>
		/// <param name="Screen">New screen to set.</param>
		/// <param name="Options">Screen options.</param>
		internal void SetPendingScreen(GameScreen Screen, GameScreenOptions Options = new ())
		{
			m_PendingScreen = new GameScreenData(Screen,
				Options
			);
		}

		/// <summary>
		/// Set the previous screen as the next one.
		/// </summary>
		/// <param name="Options">Screen options.</param>
		internal void SetPreviousScreen(GameScreenOptions Options = new())
		{
			// No previous screen
			if(!m_PreviousScreen.HasValue)
			{
				Debug.LogError("No previous screen has been set yet.");

				return;
			}

			m_PendingScreen = new GameScreenData(m_PreviousScreen.Value.gameScreen,
				Options
			);
		}

		/// <summary>
		/// Update the screen manager.
		/// </summary>
		internal void UpdateManager()
		{
			// Task already in progress
			if(m_Task.HasValue)
				return;

			var old_screen = m_CurrentScreen;

			// Is there any pending screen.
			if(m_PendingScreen != null)
			{
				// Based on active screen, deinit!
				if(m_PendingScreen != m_CurrentScreen)
				{
				}

				// Screen is changing
				if(old_screen != m_PendingScreen)
				{
					// Set the fact that the screen has changed
					old_screen = m_PendingScreen;

					HandleNewScreenChange(m_PendingScreen.Value,
						m_CurrentScreen
					);
				}
				m_PreviousScreen = m_CurrentScreen;
				m_CurrentScreen = m_PendingScreen;
				m_PendingScreen = null;

				// Start task for changing the screen
				m_Task = ChangeScreenAsync(m_CurrentScreen.Value);
				m_Task.Value.Forget();
			}
		}
#endregion

#region Methods Private
		/// <summary>
		/// Handle the screen change.
		/// </summary>
		/// <param name="NewScreen">New screen to be shown.</param>
		/// <param name="OldScreen">Old screen.</param>
		private void HandleNewScreenChange(GameScreenData NewScreen, GameScreenData? OldScreen)
		{
		}

		/// <summary>
		/// Change the screen.
		/// </summary>
		/// <param name="NewScreen">New screen.</param>
		private async UniTaskVoid ChangeScreenAsync(GameScreenData NewScreen)
		{
			isSceneLoading = true;

			Scene current_scene = SceneManager.GetActiveScene();

			// Load the new scene
			await SceneManager.LoadSceneAsync(NewScreen.gameScreen.name,
				LoadSceneMode.Additive
			).WithCancellation(m_CancellationToken);

			// Activate the new scene
			SceneManager.SetActiveScene(
				SceneManager.GetSceneByName(NewScreen.gameScreen.name)
			);

			// \FIXME
			// This is necessary so the Start() method would be called on the new scene
			await UniTask.NextFrame(m_CancellationToken);

			// Need to destroy the old scene
			if(NewScreen.options.destroyActiveSceen)
				await SceneManager.UnloadSceneAsync(current_scene);

			// Screen loading is done
			eventScreenLoaded?.Invoke();

			m_Task = null;

			isSceneLoading = false;
		}
#endregion

#region Construction
		/// <inheritdoc />
		protected override void DoInitialize(params object[] Params)
		{
			Assert.IsTrue(Params.Length == 1);
			Assert.IsTrue(Params[0] is CancellationToken);

			m_CancellationToken = (CancellationToken)Params[0];

			m_CurrentScreen = m_PendingScreen = m_PreviousScreen = null;
		}

		/// <inheritdoc />
		protected override void DoDeinitialize()
		{
			eventScreenLoaded = null;
			m_Task = null;
		}
#endregion
	}
}
