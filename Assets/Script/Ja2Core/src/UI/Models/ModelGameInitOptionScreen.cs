using System;

using UnityEngine.Assertions;

using Cysharp.Threading.Tasks;

namespace Ja2.UI.Models
{
	/// <summary>
	/// Model for the game init options.
	/// </summary>
	internal sealed class ModelGameInitOptionScreen
	{
#region Fields
		/// <summary>
		/// Game state.
		/// </summary>
		private readonly GameStateServiceProvider m_GameState;
#endregion

#region Properties
		/// <summary>
		/// All the game difficulties.
		/// </summary>
		public AssetGameDifficulty[] gameDifficultyAll { get; }

		/// <summary>
		/// All the extra game difficulties.
		/// </summary>
		public AssetGameDifficultyExtra[] gameDifficultyExtraAll { get; }

		/// <summary>
		/// All the gun options.
		/// </summary>
		public AssetGunOption[] gunOptionsAll { get; }

		/// <summary>
		/// All the game style options.
		/// </summary>
		public AssetGameStyle[] gameStyleOptionsAll { get; }
#endregion

#region Events
		/// <summary>
		/// Event raise when the new game shoudl start.
		/// </summary>
		public event EventHandler<EventArgsNewGame>? eventNewGameStart;

		/// <summary>
		/// Event raise when the game init option screen should be canceled.
		/// </summary>
		public event EventHandler? eventCancel;
#endregion

#region Methods Public
		/// <summary>
		/// Confirmation fo the selected options.
		/// </summary>
		/// <param name="Difficulty"></param>
		/// <param name="DifficultyExtra"></param>
		/// <param name="GunOption"></param>
		/// <param name="GameStyle"></param>
		public async UniTask Confirm(AssetGameDifficulty Difficulty, AssetGameDifficultyExtra DifficultyExtra, AssetGunOption GunOption, AssetGameStyle GameStyle)
		{
			Assert.IsNull(m_GameState.gameSession);

			// Create new game session
			m_GameState.gameSession = new GameSession(Difficulty,
				DifficultyExtra,
				GunOption,
				GameStyle
			);

			// Wait for the event processing to end
			var event_args = new EventArgsNewGame();

			// Raise the event, that new game should start
			eventNewGameStart?.Invoke(this,
				event_args
			);

			await event_args.WaitForDeferralsAsync();
		}

		/// <summary>
		/// Cancel the game init option screen.
		/// </summary>
		public void Cancel()
		{
			eventCancel?.Invoke(this,
				EventArgs.Empty
			);
		}
#endregion

#region Construction
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="GameState">Game state.</param>
		/// <param name="GameDifficulties">All the game difficulties.</param>
		/// <param name="GameDifficultiesExtra">All the game extra difficulties.</param>
		/// <param name="GunOptions">All the gun options.</param>
		/// <param name="GameStyleOptions">All the game style options.</param>
		public ModelGameInitOptionScreen(GameStateServiceProvider GameState, AssetGameDifficulty[] GameDifficulties, AssetGameDifficultyExtra[] GameDifficultiesExtra, AssetGunOption[] GunOptions, AssetGameStyle[] GameStyleOptions)
		{
			m_GameState = GameState;

			gameDifficultyAll = GameDifficulties;
			gameDifficultyExtraAll = GameDifficultiesExtra;
			gunOptionsAll = GunOptions;
			gameStyleOptionsAll = GameStyleOptions;
		}
#endregion
	}
}
