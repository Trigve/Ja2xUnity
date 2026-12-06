using UnityEngine;

using Aspid.MVVM;
using Aspid.MVVM.StarterKit;

namespace Ja2.UI.View
{
	/// <summary>
	/// View for the game init option screen.
	/// </summary>
	[View]
	public sealed partial class ViewGameInitOptionScreen : MonoView
	{
#region Fields Component
		/// <summary>
		/// Difficulty options.
		/// </summary>
		[SerializeField]
		private ViewModelCollectionMonoBinder? m_DifficultyOptions;

		/// <summary>
		/// Extra difficulty options.
		/// </summary>
		[SerializeField]
		private ViewModelCollectionMonoBinder? m_DifficultyExtraOptions;

		/// <summary>
		/// Gun options.
		/// </summary>
		[SerializeField]
		private ViewModelCollectionMonoBinder? m_GunOptions;

		/// <summary>
		/// Game style options.
		/// </summary>
		[SerializeField]
		private ViewModelCollectionMonoBinder? m_GameStyleOptions;

		/// <summary>
		/// Ok command.
		/// </summary>
		[RequireBinder(typeof(IRelayCommand))]
		[SerializeField]
		private MonoBinder[]? m_CommandOk;

		/// <summary>
		/// Cancel command.
		/// </summary>
		[RequireBinder(typeof(IRelayCommand))]
		[SerializeField]
		private MonoBinder[]? m_CommandCancel;
#endregion
	}
}
