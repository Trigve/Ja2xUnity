using UnityEngine;
using UnityEngine.UI;

namespace Ja2
{
	/// <summary>
	/// Component handling the screen fading.
	/// </summary>
	public sealed class ScreenFadeManager : MonoBehaviour
	{
#region Fields Component
		/// <summary>
		/// Image used for fading.
		/// </summary>
		[SerializeField]
		private Image m_ImageFade = null!;
#endregion

#region Methods Public
		/// <summary>
		/// Start the fade-out.
		/// </summary>
		public void FadeOutStart()
		{
			// Mark the image as input blocking, no interaction
			m_ImageFade.raycastTarget = true;
		}

		/// <summary>
		/// Update the alpha of the fade image.
		/// </summary>
		/// <param name="Normalized">Normalized value of the alpha. 0 - fully transparent. 1 - fully opaque.</param>
		public void UpdateAlpha(float Normalized)
		{
			Color color = m_ImageFade.color;
			color.a = Normalized;

			m_ImageFade.color = color;
		}

		/// <summary>
		/// Stop the fading out.
		/// </summary>
		public void FadeOutStop()
		{
			// Allow interaction
			m_ImageFade.raycastTarget = false;
		}

		/// <summary>
		/// Disable the fading effect.
		/// </summary>
		public void Disable()
		{
			Color color = m_ImageFade.color;
			color.a = 0;

			m_ImageFade.color = color;
		}
#endregion
	}
}
