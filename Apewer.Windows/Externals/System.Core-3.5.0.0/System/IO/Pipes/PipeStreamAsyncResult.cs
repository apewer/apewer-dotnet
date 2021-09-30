#if NET20

using Microsoft.Win32.SafeHandles;
using System;
using System.Security;
using System.Security.Permissions;
using System.Threading;

namespace System.IO.Pipes
{

	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	internal sealed class PipeStreamAsyncResult : IAsyncResult
	{
		internal AsyncCallback _userCallback;

		internal object _userStateObject;

		internal ManualResetEvent _waitHandle;

		internal SafePipeHandle _handle;

		internal unsafe NativeOverlapped* _overlapped;

		internal int _EndXxxCalled;

		internal int _numBytes;

		internal int _errorCode;

		internal bool _isMessageComplete;

		internal bool _isWrite;

		internal bool _isComplete;

		internal bool _completedSynchronously;

		public object AsyncState
		{
			get
			{
				return _userStateObject;
			}
		}

		public bool IsCompleted
		{
			get
			{
				return _isComplete;
			}
		}

		public unsafe WaitHandle AsyncWaitHandle
		{
			[SecurityCritical]
			get
			{
				if (_waitHandle == null)
				{
					ManualResetEvent manualResetEvent = new ManualResetEvent(false);
					if (_overlapped != null && _overlapped->EventHandle != IntPtr.Zero)
					{
						manualResetEvent.SafeWaitHandle = new SafeWaitHandle(_overlapped->EventHandle, true);
					}
					if (_isComplete)
					{
						manualResetEvent.Set();
					}
					_waitHandle = manualResetEvent;
				}
				return _waitHandle;
			}
		}

		public bool CompletedSynchronously
		{
			get
			{
				return _completedSynchronously;
			}
		}

		private void CallUserCallbackWorker(object callbackState)
		{
			_isComplete = true;
			if (_waitHandle != null)
			{
				_waitHandle.Set();
			}
			_userCallback(this);
		}

		internal void CallUserCallback()
		{
			if (_userCallback != null)
			{
				_completedSynchronously = false;
				ThreadPool.QueueUserWorkItem(CallUserCallbackWorker);
			}
			else
			{
				_isComplete = true;
				if (_waitHandle != null)
				{
					_waitHandle.Set();
				}
			}
		}
	}

}

#endif
