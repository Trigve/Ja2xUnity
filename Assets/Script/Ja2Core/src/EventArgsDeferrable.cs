using System;
using System.Threading;

using Cysharp.Threading.Tasks;

namespace Ja2
{
	/// <summary>
	/// Deferral event base class, based on the reference counting.
	/// </summary>
	internal abstract class EventArgsDeferrable : EventArgs
	{
#region Fields
		/// <summary>
		/// Starts at 1. The raiser holds one "virtual" deferral while handlers run,
		/// so the task can't complete before every handler has had a chance to call GetDeferral().
		/// </summary>
		private int m_Pending = 1;

		/// <summary>
		/// Task completion source signaling when event handling has ended.
		/// </summary>
		private readonly UniTaskCompletionSource m_Tcs = new();
#endregion

#region Methods Public
		/// <summary>
		/// Get the deferral.
		/// </summary>
		/// <returns>New deferral instance.</returns>
		public Deferral GetDeferral()
		{
			Interlocked.Increment(ref m_Pending);

			return new Deferral(Release);
		}
#endregion

#region Methods Private
		/// <summary>
		/// Called by the raiser after invoking the handlers, for waiting till all the handlers finish.
		/// </summary>
		/// <returns>Task to wait for.</returns>
		internal UniTask WaitForDeferralsAsync()
		{
			// Drop the raiser's own hold
			Release();

			return m_Tcs.Task;
		}

		/// <summary>
		/// Decrement the reference counter.
		/// </summary>
		private void Release()
		{
			// No more handlers, end the task
			if(Interlocked.Decrement(ref m_Pending) == 0)
				m_Tcs.TrySetResult();
		}
#endregion
	}

	/// <summary>
	/// Stores a <see cref="DeferralCompletedHandler"/> to be invoked upon completion of the
	/// deferral and manipulates the state of the deferral.
	/// </summary>
	internal class Deferral
	{
#region Delegates
		/// <summary>
		/// Completion delegate.
		/// </summary>
		public delegate void DeferralCompletedHandler();
#endregion

#region Fields
		/// <summary>
		/// Delegate called upon completion.
		/// </summary>
		private readonly DeferralCompletedHandler m_Handler;
#endregion

#region Methods Public
		/// <summary>
		/// If the <see cref="DeferralCompletedHandler"/> has not yet been invoked, this will call it and drop
		/// the reference to the delegate.
		/// </summary>
		public void Complete()
		{
			m_Handler.Invoke();
		}
#endregion

#region Construction
		/// <summary>
		/// Initializes a new Deferral object and specifies a <see cref="DeferralCompletedHandler"/> to be called
		/// upon completion of the deferral.
		/// </summary>
		/// <param name="Handler">A DeferralCompletedHandler to be called upon completion of the deferral.</param>
		public Deferral(DeferralCompletedHandler? Handler)
		{
			m_Handler = Handler ?? throw new ArgumentNullException(nameof(Handler), "Completion delegate cannot be null");
		}
#endregion
	}
}
