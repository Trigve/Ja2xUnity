using System.Threading;

using Aspid.Collections.Observable;
using Aspid.MVVM;

using Cysharp.Threading.Tasks;

using ZLinq;

namespace Ja2.UI.ViewModel
{
	/// <summary>
	/// ViewModel providing the items to the view.
	/// </summary>
	[ViewModel]
	public sealed partial class ViewModelPreferencesAllItems
	{
#region Fields View
		/// <summary>
		/// All the items.
		/// </summary>
		[OneTimeBind]
		private readonly ObservableList<ViewModelPreferencesItem>? m_Items;
#endregion

#region Fields
		/// <summary>
		/// Game state.
		/// </summary>
		private readonly GameStateServiceProvider m_GameState;

		/// <summary>
		/// Game settings used.
		/// </summary>
		private readonly GameSettings m_GameSettings;
#endregion

#region Slots
		/// <summary>
		/// Handle the option change.
		/// </summary>
		/// <param name="Sender">Sender object.</param>
		/// <param name="Event">Event.</param>
		private async UniTask OnOptionChanged(object? Sender, EvenArgsGameOption Event)
		{
			// Only on disabled values
			if(!Event.value)
			{
				// Find if the option could be disabled
				GameSettingOptionGroup? options_problem = m_GameSettings.CheckOptionValue(Event.optionData.m_OptionType);
				if(options_problem is not null)
				{
					// Show the dialog
					DialogHandle dialog = m_GameState.bootstrapManager!.dialogManager.CreateMessageDialog();

					// Generate the text from options that need to be set
					dialog.m_Dialog.text = string.Format("At least one of the {0} option must be set.",
							options_problem.m_OptionsNeeded.AsValueEnumerable().Select(Option => '"' + m_GameSettings[Option].optionData.m_Text + '"').JoinToString(", ")
					);

					await dialog.m_Dialog.ShowAsync(MessageDialogComponent.ButtonType.ButtonOk,
						CancellationToken.None
					);

					// Set the value back to true
					((ViewModelPreferencesItem)Sender!).ForceValue(true);
				}
			}
		}
#endregion

#region Construction
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="GameState">Game state.</param>
		/// <param name="Settings">Game settings.</param>
		internal ViewModelPreferencesAllItems(GameStateServiceProvider GameState, GameSettings Settings)
		{
			m_GameState = GameState;
			m_Items = new ObservableList<ViewModelPreferencesItem>();
			m_GameSettings = Settings;

			// Only items, which should be shown and are supported (bool values for now)
			foreach(ViewModelPreferencesItem it in Settings.options.AsValueEnumerable().Where(Item => (Item.optionData.m_Flags & GameSettingOptionData.OptionFlag.ShowInSettings) != 0 && Item.optionData.m_ValueType == GameSettingOptionData.ValueType.Boolean).Select(Item => new ViewModelPreferencesItem(Settings, Item)))
			{
				it.eventOptionChanged += async (Sender, Event) => await OnOptionChanged(Sender, Event);

				m_Items.Add(it);
			}
		}
#endregion
	}
}
