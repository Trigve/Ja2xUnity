using System.Threading;

using Aspid.MVVM;

using Cysharp.Threading.Tasks;

namespace Ja2.UI.ViewModel
{
	/// <summary>
	/// View model for the <see cref="AssetGameDifficultyExtra"/> option.
	/// </summary>
	[ViewModel]
	internal sealed partial class ViewModelGameInitOptionDifficultyExtra
	{
#region Fields View
		/// <summary>
		/// Label.
		/// </summary>
		[OneTimeBind]
		private readonly string m_Label;

		/// <summary>
		/// Is toggled.
		/// </summary>
		[Bind]
		private bool m_IsToggled;
#endregion

#region Fields
		/// <summary>
		/// Game state.
		/// </summary>
		private readonly GameStateServiceProvider m_GameState;
#endregion

#region Properties
		/// <summary>
		/// Model.
		/// </summary>
		public AssetGameDifficultyExtra model { get; }

		/// <summary>
		/// Is the option toggled?
		/// </summary>
		public bool isToggled
		{
			get => IsToggled;
			set => IsToggled = value;
		}
#endregion

#region Methods Public
		/// <summary>
		/// "Confirm" the option selection.
		/// </summary>
		/// <returns><c>true</c>, if there was confirmation or options doesn't have confirmation set. Otherwise, <c>false</c>.</returns>
		public async UniTask<bool> ConfirmSelection(CancellationToken Token)
		{
			// If there is no confirmation, treat it as confirmed.
			var ret = true;

			// Does have confirmation
			if(!string.IsNullOrEmpty(model.confirmationMessage))
			{
				DialogManager dialog_manager = m_GameState.bootstrapManager!.dialogManager;

				// Create the dialog
				DialogHandle dialog = dialog_manager.CreateMessageDialog();
				dialog.m_Dialog.text = model.confirmationMessage;

				// Show the dialog
				MessageDialogComponent.ButtonType ret_dlg = await dialog.m_Dialog.ShowAsync(MessageDialogComponent.ButtonType.ButtonYes | MessageDialogComponent.ButtonType.ButtonNo,
					Token
				);

				ret = (ret_dlg == MessageDialogComponent.ButtonType.ButtonYes);
			}

			return ret;
		}
#endregion

#region Construction
		/// <summary>
		/// Construcotr.
		/// </summary>
		/// <param name="GameState">Game state.</param>
		/// <param name="Model">Extra difficulty option asset.</param>
		/// <param name="IsToggled">Should be toggled.</param>
		public ViewModelGameInitOptionDifficultyExtra(GameStateServiceProvider GameState, AssetGameDifficultyExtra Model, bool IsToggled)
		{
			m_GameState = GameState;
			model = Model;

			m_Label = model.label;
			m_IsToggled = IsToggled;
		}
#endregion
	}
}
