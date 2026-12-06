using Aspid.MVVM;

namespace Ja2.UI.ViewModel
{
	/// <summary>
	/// ViewModel for the game style init option.
	/// </summary>
	[ViewModel]
	internal sealed partial class ViewModelGameInitOptionGameStyle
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

#region Properties
		/// <summary>
		/// Model.
		/// </summary>
		public AssetGameStyle model { get; }

		/// <summary>
		/// Is the option toggled?
		/// </summary>
		public bool isToggled => IsToggled;
#endregion

#region Construction
		/// <summary>
		/// Construcotr.
		/// </summary>
		/// <param name="Model">Game style ption asset.</param>
		/// <param name="IsToggled">Should be toggled.</param>
		public ViewModelGameInitOptionGameStyle(AssetGameStyle Model, bool IsToggled)
		{
			model = Model;

			m_Label = model.label;
			m_IsToggled = IsToggled;
		}
#endregion
	}
}
