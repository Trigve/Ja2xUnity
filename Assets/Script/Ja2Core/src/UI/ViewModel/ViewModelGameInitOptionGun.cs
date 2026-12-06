using Aspid.MVVM;

namespace Ja2.UI.ViewModel
{
	/// <summary>
	/// ViewModel for the gun game init option.
	/// </summary>
	[ViewModel]
	internal sealed partial class ViewModelGameInitOptionGun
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
		public AssetGunOption model { get; }

		/// <summary>
		/// Is the option toggled?
		/// </summary>
		public bool isToggled => IsToggled;
#endregion

#region Construction
		/// <summary>
		/// Construcotr.
		/// </summary>
		/// <param name="Model">Gun option asset.</param>
		/// <param name="IsToggled">Should be toggled.</param>
		public ViewModelGameInitOptionGun(AssetGunOption Model, bool IsToggled)
		{
			model = Model;

			m_Label = model.label;
			m_IsToggled = IsToggled;
		}
#endregion
	}
}
