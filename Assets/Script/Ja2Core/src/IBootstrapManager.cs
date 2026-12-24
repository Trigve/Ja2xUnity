using Cysharp.Threading.Tasks;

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

#region Methods Public
		/// <summary>
		/// Start the fade-out task.
		/// </summary>
		/// <param name="Duration">Fade-out duration.</param>
		/// <returns>Task instance.</returns>
		public UniTask FadeOut(float Duration);

		/// <summary>
		/// Disable the fade-out effect.
		/// </summary>
		public void DisableFadeOut();
#endregion
	}
}
