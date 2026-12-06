using System.Threading;

using Aspid.MVVM;

using Cysharp.Threading.Tasks;

using ZLinq;

namespace Ja2.UI.ViewModel
{
	/// <summary>
	/// ViewModel for the <see cref="View.ViewGameInitOptionScreen"/>.
	/// </summary>
	[ViewModel]
	internal sealed partial class ViewModelGameInitOptionScreen
	{
#region Fields View
		/// <summary>
		/// Difficulty options.
		/// </summary>
		[OneTimeBind]
		private readonly ViewModelGameInitOptionDifficulty[] m_DifficultyOptions;

		/// <summary>
		/// Extra difficulty options.
		/// </summary>
		[OneTimeBind]
		private readonly ViewModelGameInitOptionDifficultyExtra[] m_DifficultyExtraOptions;

		/// <summary>
		/// Gun options.
		/// </summary>
		[OneTimeBind]
		private readonly ViewModelGameInitOptionGun[] m_GunOptions;

		/// <summary>
		/// Game style options.
		/// </summary>
		[OneTimeBind]
		private readonly ViewModelGameInitOptionGameStyle[] m_GameStyleOptions;

		/// <summary>
		/// OK command.
		/// </summary>
		[Bind]
		private IRelayCommand m_CommandOk;

		/// <summary>
		/// Cancel command.
		/// </summary>
		/// <returns></returns>
		[Bind]
		private IRelayCommand m_CommandCancel;
#endregion

#region Fields
		/// <summary>
		/// Model.
		/// </summary>
		private readonly Models.ModelGameInitOptionScreen m_Model;

		/// <summary>
		/// Currently selected extra game difficulty.
		/// </summary>
		private int m_GameDifficultyExtraIndex;
#endregion

#region Slots
		/// <summary>
		/// OK button handler.
		/// </summary>
		private async UniTask OnCommandOk(CancellationToken Token)
		{
			// Selected extra difficulty
			ViewModelGameInitOptionDifficultyExtra difficulty_extra_sel = DifficultyExtraOptions.AsValueEnumerable().First(Option => Option.isToggled);

			// Confirmation of the extra difficulty option
			if(await difficulty_extra_sel.ConfirmSelection(Token))
			{
				// Selected difficulty
				ViewModelGameInitOptionDifficulty difficulty = DifficultyOptions.AsValueEnumerable().First(Option => Option.isToggled);

				// Confirmation
				if(await difficulty.ConfirmSelection(Token))
				{
					// \TODO need to show save/load screen if "dead is dead" option is selected

					ViewModelGameInitOptionGun gun_sel = GunOptions.AsValueEnumerable().First(Option => Option.isToggled);
					ViewModelGameInitOptionGameStyle game_style_sel = GameStyleOptions.AsValueEnumerable().First(Option => Option.isToggled);

					m_Model.Confirm(difficulty.model,
						difficulty_extra_sel.model,
						gun_sel.model,
						game_style_sel.model
					);
				}
			}
			else
			{
				// Select save anywhere
				DifficultyExtraOptions[0].isToggled = true;
			}
		}

		/// <summary>
		/// Cancel button handler.
		/// </summary>
		private void OnCommandCancel()
		{
			m_Model.Cancel();
		}
#endregion

#region Construction
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="GameState">Game state.</param>
		/// <param name="Model">Model used.</param>
		public ViewModelGameInitOptionScreen(GameStateServiceProvider GameState, Models.ModelGameInitOptionScreen Model)
		{
			m_Model = Model;

			// All the difficulties
			m_DifficultyOptions = m_Model.gameDifficultyAll
					.AsValueEnumerable()
					.Select((Option, Index) => new ViewModelGameInitOptionDifficulty(GameState, Option, Index == 0)
					).ToArray()
				;

			// All the extra difficulties
			m_DifficultyExtraOptions = m_Model.gameDifficultyExtraAll
					.AsValueEnumerable()
					.Select((Option, Index) => new ViewModelGameInitOptionDifficultyExtra(GameState, Option, Index == 0))
					.ToArray()
				;

			// All the gun option
			m_GunOptions = m_Model.gunOptionsAll
					.AsValueEnumerable()
					.Select((Option, Index) => new ViewModelGameInitOptionGun(Option, Index == 0))
					.ToArray()
				;

			// All the game styles
			m_GameStyleOptions = m_Model.gameStyleOptionsAll
					.AsValueEnumerable()
					.Select((Option, Index) => new ViewModelGameInitOptionGameStyle(Option, Index == 0))
					.ToArray()
				;

			m_CommandOk = new RelayCommandAsync(OnCommandOk);
			m_CommandCancel = new RelayCommand(OnCommandCancel);
		}
#endregion
	}
}
