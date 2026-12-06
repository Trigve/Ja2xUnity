using UnityEngine;

using NaughtyAttributes;

namespace Ja2
{
	/// <summary>
	/// Extra game difficulty asset.
	/// </summary>
	[CreateAssetMenu(menuName = "JA2/Create Extra Game Difficulty Asset")]
	public sealed class AssetGameDifficultyExtra : AssetBase
	{
#region Fields Component
		/// <summary>
		/// See <see cref="label"/>.
		/// </summary>
		[SerializeField]
		private string m_Label = string.Empty;

		/// <summary>
		/// See <see cref="confirmationMessage"/>.
		/// </summary>
		[Label("Message")]
		[TextArea]
		[SerializeField]
		private string m_ConfirmationMessage = string.Empty;
#endregion

#region Properties
		/// <summary>
		/// Option label.
		/// </summary>
		public string label => m_Label;

		/// <summary>
		/// Confirmation message that should be displayed, if this difficulty is selected in game init options screen.
		/// </summary>
		public string confirmationMessage => m_ConfirmationMessage;
#endregion
	}
}
