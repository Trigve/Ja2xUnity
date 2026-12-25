using System;
using System.Threading;

using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Video;

using Cysharp.Threading.Tasks;

using NaughtyAttributes;

using Ja2.Extensions.UnityComponentAsync;

namespace Ja2
{
	/// <summary>
	/// Intro screen game manager.
	/// </summary>
	public sealed class ScreenIntroManager : SceneManagerSingleton
	{
#region Fields Component
		/// <summary>
		/// Video player component.
		/// </summary>
		[SerializeField]
		private VideoPlayer m_VideoPlayer = null!;

		/// <summary>
		/// See <see cref="videoClips"/>.
		/// </summary>
		[SerializeField]
		private VideoClip?[] m_VideoClips = Array.Empty<VideoClip>();

		/// <summary>
		/// Audio source for the video playback.
		/// </summary>
		[Label("Audio source for the video player")]
		[SerializeField]
		private AudioSource m_AudioSource = null!;

		/// <summary>
		/// Next screen to run.
		/// </summary>
		[SerializeField]
		private GameScreen? m_NextScreen;
#endregion

#region Properties
		/// <summary>
		/// All the video clips to play.
		/// </summary>
		public VideoClip?[] videoClips => m_VideoClips;
#endregion

#region Messages
		public async UniTaskVoid Start()
		{
			var cts = new CancellationTokenSource();

			m_VideoPlayer.targetCamera = m_GameState.activeCamera;

			m_GameState.bootstrapManager!.assetRefMockerManager!.StopBatchMode(false);
			// As first, load all the needed assets
			await m_GameState.bootstrapManager!.assetRefMockerManager!.LoadAssetsAsync();

			// Wait for the scene loading to finish, otherwise there could be old screen shown in split second while
			// the fade-out is being disabled
			while(m_GameState.screenManager.isSceneLoading)
				await UniTask.Yield(cts.Token);

			// Disable fade-out screen, if active
			m_GameState.bootstrapManager.DisableFadeOut();

			// Play all the clips
			foreach(VideoClip? it in m_VideoClips)
			{
				if(cts.IsCancellationRequested)
					break;

				Assert.IsNotNull(it);
				Assert.IsTrue(it!.audioTrackCount == 1);

				// Load the clip
				m_VideoPlayer.clip = it;
				// Set the audio source
				m_VideoPlayer.SetTargetAudioSource(0,
					m_AudioSource
				);

				await m_VideoPlayer.PrepareAsync(cts.Token);

				UniTask task = m_VideoPlayer.PlayAsync(cts.Token);
				while(task.Status == UniTaskStatus.Pending)
				{
					// Wait to be able to check for any input
					await UniTask.Yield();

					if(m_GameState.inputManager.inputReceived)
					{
						m_VideoPlayer.Stop();

						cts.Cancel();
						break;
					}
				}

				// Avoid leak
				task.Forget();
			}

			if(m_NextScreen != null)
			{
				m_GameState.screenManager.SetPendingScreen(m_NextScreen,
					new GameScreenOptions()
					{
						destroyActiveSceen = true
					}
				);
			}
		}
#endregion

#region Methods Private
		/// <inheritdoc/>
		protected override void DoAwake()
		{
			m_GameState.bootstrapManager!.assetRefMockerManager!.StartBatchMode();
		}
#endregion
	}
}
