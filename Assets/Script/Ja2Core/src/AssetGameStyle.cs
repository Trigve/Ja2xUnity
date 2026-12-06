using UnityEngine;

namespace Ja2
{
	/// <summary>
	/// Game style asset.
	/// </summary>
	[CreateAssetMenu(menuName = "JA2/Create Game Style Asset")]
	public sealed class AssetGameStyle : AssetBase
	{
#region Fields Component
		/// <summary>
		/// See <see cref="label"/>.
		/// </summary>
		[SerializeField]
		private string m_Label = string.Empty;
#endregion

#region Properties
		/// <summary>
		/// Option label.
		/// </summary>
		public string label => m_Label;
#endregion
	}
}
