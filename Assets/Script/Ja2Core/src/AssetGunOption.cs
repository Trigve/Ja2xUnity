using UnityEngine;

namespace Ja2
{
	/// <summary>
	/// Gun option asset.
	/// </summary>
	[CreateAssetMenu(menuName = "JA2/Create Gun Option Asset")]
	public sealed class AssetGunOption : AssetBase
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
