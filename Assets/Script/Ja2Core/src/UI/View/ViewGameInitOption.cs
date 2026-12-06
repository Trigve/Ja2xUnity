using UnityEngine;

using Aspid.MVVM;

namespace Ja2.UI.View
{
	/// <summary>
	/// View for the one game init option.
	/// </summary>
	[View]
	public sealed partial class ViewGameInitOption : MonoView
	{
#region Fields Component
		/// <summary>
		/// Label.
		/// </summary>
		[RequireBinder(typeof(string))]
		[SerializeField]
		private MonoBinder[]? m_Label;

		/// <summary>
		/// Is the toggle checked?
		/// </summary>
		[RequireBinder(typeof(bool))]
		[SerializeField]
		private MonoBinder[]? m_IsToggled;
#endregion
	}
}
