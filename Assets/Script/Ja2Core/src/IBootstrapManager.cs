namespace Ja2
{
	/// <summary>
	/// Interface for bootstrap manager implementations.
	/// </summary>
	public interface IBootstrapManager
	{
#region Properties
		/// <summary>
		/// Sound manager.
		/// </summary>
		public SoundManager soundManager { get; }

		/// <summary>
		/// Asset ref mocker registry.
		/// </summary>
		public IAssetRefMockRegistry? assetRefMockerManager { get; }

		/// <summary>
		/// Fast help text manager.
		/// </summary>
		public UI.FastHelpTextManager? fastHelpTextManager { get; }

		/// <summary>
		/// Dialog manager.
		/// </summary>
		public UI.DialogManager dialogManager  { get; }
#endregion
	}
}
