using System;

using UnityEngine;

using Aspid.MVVM;

using Cysharp.Threading.Tasks;

using NaughtyAttributes;

namespace Ja2
{
	/// <summary>
	/// Game init options manager.
	/// </summary>
	public sealed class ScreenGameInitOptionsManager : SceneManagerSingleton
	{
#region Fields Component
		/// <summary>
		/// Difficulty options.
		/// </summary>
		[Label("Game Difficulty Assets")]
		[SerializeField]
		private AssetGameDifficulty[] m_GameDifficultyAssets = Array.Empty<AssetGameDifficulty>();

		/// <summary>
		/// Extra difficulty options.
		/// </summary>
		[Label("Game Extra Difficulty Assets")]
		[SerializeField]
		private AssetGameDifficultyExtra[] m_GameDifficultyExtraAssets = Array.Empty<AssetGameDifficultyExtra>();

		/// <summary>
		/// Gun options.
		/// </summary>
		[SerializeField]
		private AssetGunOption[] m_GunOptionsAssets = Array.Empty<AssetGunOption>();

		/// <summary>
		/// Game style options.
		/// </summary>
		[SerializeField]
		private AssetGameStyle[] m_GameStyleOptionsAssets = Array.Empty<AssetGameStyle>();

		/// <summary>
		/// View used for this creen.
		/// </summary>
		[SerializeField]
		private UI.View.ViewGameInitOptionScreen? m_View;

		/// <summary>
		/// Fade-out duration.
		/// </summary>
		[SerializeField]
		private float m_FadeOutDuration = 0.5f;

		/// <summary>
		/// Next screen.
		/// </summary>
		[SerializeField]
		private GameScreen m_ScreenNext = null!;
#endregion

#region Fields
		/// <summary>
		/// Model used.
		/// </summary>
		private UI.Models.ModelGameInitOptionScreen m_Model = null!;
#endregion

#region Messages
		public void Start()
		{
			m_Model = new UI.Models.ModelGameInitOptionScreen(m_GameState,
				m_GameDifficultyAssets,
				m_GameDifficultyExtraAssets,
				m_GunOptionsAssets,
				m_GameStyleOptionsAssets
			);

			// UI initalization
			m_View!.Initialize(
				new UI.ViewModel.ViewModelGameInitOptionScreen(m_GameState,
					m_Model
				)
			);

			m_Model.eventNewGameStart += async (Sender, Event) => await OnNewGame(Sender, Event);
			m_Model.eventCancel += OnCancel;
		}
#endregion

#region Methods Private
		/// <inheritdoc/>
		protected override void DoOnDestroy()
		{
			m_View?.ViewModel?.DisposeViewModel();
			m_View?.Deinitialize();
		}
#endregion

#region Slots
		/// <summary>
		/// New game event handler.
		/// </summary>
		/// <param name="Sender">Sender object.</param>
		/// <param name="Event">Event.</param>
		private async UniTask OnNewGame(object? Sender, EventArgsNewGame Event)
		{
			Deferral deferral = Event.GetDeferral();

			try
			{
				// Wait till the fade-out is completed
				await m_GameState.bootstrapManager!.FadeOut(m_FadeOutDuration);

				// Stop all music
				m_GameState.bootstrapManager.soundManager.StopAllMusic(0.01f);

				// Go to the next screen
				m_GameState.screenManager.SetPendingScreen(m_ScreenNext,
					new GameScreenOptions()
					{
						destroyActiveSceen = true
					}
				);
			}
			finally
			{
				deferral.Complete();
			}
		}

		/// <summary>
		/// Cancel screen event handler.
		/// </summary>
		/// <param name="Sender">Sender object.</param>
		/// <param name="Event">Event.</param>
		private void OnCancel(object? Sender, EventArgs Event)
		{
			// Go to the previous screen (should be alway main menu)
			m_GameState.screenManager.SetPreviousScreen(
				new GameScreenOptions()
				{
					destroyActiveSceen = true
				}
			);
		}
#endregion
	}
}
