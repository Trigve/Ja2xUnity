using System.Collections.Generic;

using Cysharp.Threading.Tasks;

using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Audio;

using ZLinq;

namespace Ja2
{
	/// <summary>
	/// Sound manager.
	/// </summary>
	public sealed class SoundManager : MonoBehaviour
	{
#region Constants
		/// <summary>
		/// Music volume audio mixer parameter name.
		/// </summary>
		private const string ParameterMusicVolume = "MusicVolume";

		/// <summary>
		/// Speech volume audio mixer parameter name.
		/// </summary>
		private const string ParameterSpeechVolume = "SpeechVolume";

		/// <summary>
		/// Sfx volume audio mixer parameter name.
		/// </summary>
		private const string ParameterSfxVolume = "SfxVolume";
#endregion

#region Fields Component
		/// <summary>
		/// Game state.
		/// </summary>
		[SerializeField]
		private GameStateServiceProvider? m_GameState;

		/// <summary>
		/// Main audio mixer used.
		/// </summary>
		[SerializeField]
		private AudioMixer? m_AudioMixer;

		/// <summary>
		/// Music audio group in mixer.
		/// </summary>
		[SerializeField]
		private AudioMixerGroup? m_MusicAudioGroup;

		/// <summary>
		/// Speech audio group in mixer.
		/// </summary>
		[SerializeField]
		private AudioMixerGroup? m_SpeechAudioGroup;

		/// <summary>
		/// Sfx audio group in mixer.
		/// </summary>
		[SerializeField]
		private AudioMixerGroup? m_SfxAudioGroup;
#endregion

#region Fields
		/// <summary>
		/// Audio sources used for the music.
		/// </summary>
		private List<AudioSource>? m_MusicAudioSources;
#endregion

#region Methods Public Static
		/// <summary>
		/// Convert a value in a linear range to dB value.
		/// </summary>
		/// <param name="Value">Linear value to convert in &lt;0, 1> range.</param>
		/// <param name="Min">dB range minimum value.</param>
		/// <param name="Max">dB range maximum value.</param>
		/// <returns>dB value in the <paramref name="Min"/>/<paramref name="Max"/> range.</returns>
		public static float LinearRangeToDecibel(float Value, float Min, float Max)
		{
			// Be sure it is still in the range
			Value = Mathf.Clamp01(Value);

			return LinearToDecibel(
				Mathf.Lerp(DecibelToLinear(Min),
					DecibelToLinear(Max),
					Value
				)
			);
		}

		/// <summary>
		/// Convert a value in dB range to a linear value.
		/// </summary>
		/// <param name="Value">dB value to convert.</param>
		/// <param name="Min">dB range minimum value.</param>
		/// <param name="Max">dB range maximum value.</param>
		/// <returns>Linear value in &lt;0, 1> range</returns>
		public static float DecibelRangeToLinear(float Value, float Min, float Max)
		{
			return Mathf.Clamp01(
				Mathf.InverseLerp(
					DecibelToLinear(Min),
					DecibelToLinear(Max),
					DecibelToLinear(Value)
				)
			);
		}
#endregion

#region Methods Public
		/// <summary>
		/// Add and play a music audio source.
		/// </summary>
		/// <param name="Source">Music audio source.</param>
		/// <param name="RestartIfPlaying">If true, the music will be restarted from playing. Otherwise, no audio source would be added.</param>
		public void AddMusicSource(AudioSource Source, bool RestartIfPlaying = false)
		{
			// Find if the same audio source exists
			AudioSource? audio_source = m_MusicAudioSources!.AsValueEnumerable().FirstOrDefault(Value => Value.clip == Source.clip);

			// Exist
			if(audio_source != null)
			{
				// Delete the original GO as it isn't needed anymore
				Destroy(Source.gameObject);

				// Should restart playing
				if(RestartIfPlaying)
					audio_source.Play();
			}
			// Doesn't exist
			else
			{
				m_MusicAudioSources!.Add(Source);
				// Parent it
				Source.transform.SetParent(transform);

				// Play the clip now
				Source.Play();
			}
		}

		/// <summary>
		/// Stops all the music.
		/// </summary>
		/// <param name="FadeOutTime">Fade-out time. If 0, no fadeout is done. Used to avoid popping.</param>
		public void StopAllMusic(float FadeOutTime = 0f)
		{
			StopMusicAsync(FadeOutTime).Forget();
		}
#endregion

#region Methods Private Static
		/// <summary>
		/// Convert dB value to linear.
		/// </summary>
		/// <param name="Value">dB value.</param>
		/// <returns>Linear value.</returns>
		private static float DecibelToLinear(float Value)
		{
			return Mathf.Pow(10f,
				Value / 20
			);
		}

		/// <summary>
		/// Convert linear value to dB.
		/// </summary>
		/// <param name="Value">Linear value.</param>
		/// <returns>db Value.</returns>
		private static float LinearToDecibel(float Value)
		{
			return 20f * Mathf.Log10(Value);
		}

		/// <summary>
		/// Set the audio group volume.
		/// </summary>
		/// <param name="AudioGroup">Audio mixer group used to set the volume.</param>
		/// <param name="OptionValue">Option value.</param>
		/// <param name="Parameter">Parameter name of the volume.</param>
		private static void SetAudioGroupVolume(AudioMixerGroup AudioGroup, GameSettingOptionValue OptionValue, string Parameter)
		{
			AudioGroup.audioMixer.SetFloat(Parameter,
				OptionValue.GetValue<float>()
			);
		}
#endregion

#region Methods Private
		/// <summary>
		/// Stop the music with fading out.
		/// </summary>
		/// <param name="FadeOutTime">Fade-out time.</param>
		private async UniTaskVoid StopMusicAsync(float FadeOutTime)
		{
			float cur_time = 0;

			// Store the old music volume, as it would be restored at the end
			m_MusicAudioGroup!.audioMixer.GetFloat(ParameterMusicVolume,
				out float old_music_volume_db
			);

			// Linear value
			float old_music_volume_lin = DecibelToLinear(old_music_volume_db);

			// Adjust the volume gradually
			while(cur_time < FadeOutTime)
			{
				m_MusicAudioGroup!.audioMixer.SetFloat(ParameterMusicVolume,
					LinearToDecibel(
						Mathf.Lerp(0,
							old_music_volume_lin,
							1 - (cur_time / FadeOutTime)
						)
					)
				);

				await UniTask.Yield();

				cur_time += Time.unscaledDeltaTime;
			}

			// Stop all audio sources
			foreach(AudioSource it in m_MusicAudioSources!)
				it.Stop();

			m_MusicAudioSources.Clear();

			// Restore the old volume
			m_MusicAudioGroup!.audioMixer.SetFloat(ParameterMusicVolume,
				old_music_volume_db
			);

		}
#endregion

#region Slots
		/// <summary>
		/// Handle volume settings changes.
		/// </summary>
		/// <param name="Sender">Sender object.</param>
		/// <param name="Event">Event.</param>
		private void OnSettingsChanged(object? Sender, GameSettingsEventArgs Event)
		{
			// Only volume settings
			if(Event.optionValue.optionData.m_OptionType == GameSettingOptionData.OptionType.OptionMusicVolume)
			{
				SetAudioGroupVolume(m_MusicAudioGroup!,
					Event.optionValue,
					ParameterMusicVolume
				);
			}
			else if(Event.optionValue.optionData.m_OptionType == GameSettingOptionData.OptionType.OptionSpeechVolume)
			{
				SetAudioGroupVolume(m_SpeechAudioGroup!,
					Event.optionValue,
					ParameterSpeechVolume
				);
			}
			else if(Event.optionValue.optionData.m_OptionType == GameSettingOptionData.OptionType.OptionSoundEffectsVolume)
			{
				SetAudioGroupVolume(m_SfxAudioGroup!,
					Event.optionValue,
					ParameterSfxVolume
				);
			}
		}
#endregion

#region Initialization
		/// <summary>
		/// Initialization.
		/// </summary>
		public void Initialize()
		{
			Ja2Logger.LogInfo("Initialising JA2 sound manager");

			Assert.IsNotNull(m_AudioMixer);

			m_MusicAudioSources = new List<AudioSource>();

			// Set the volumes for the audio groups
			{
				SetAudioGroupVolume(m_MusicAudioGroup!,
					m_GameState!.gameSettings[GameSettingOptionData.OptionType.OptionMusicVolume],
					ParameterMusicVolume
				);
				SetAudioGroupVolume(m_SpeechAudioGroup!,
					m_GameState!.gameSettings[GameSettingOptionData.OptionType.OptionSpeechVolume],
					ParameterSpeechVolume
				);
				SetAudioGroupVolume(m_SfxAudioGroup!,
					m_GameState!.gameSettings[GameSettingOptionData.OptionType.OptionSoundEffectsVolume],
					ParameterSfxVolume
				);
			}

			// Connect to settings events
			m_GameState.gameSettings.eventSettingsChanged += OnSettingsChanged;
		}
#endregion
	}
}
