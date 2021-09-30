#if NET20

using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;
using System;
using System.IO;
using System.IO.Pipes;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;

namespace System.IO.Pipes
{

	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	internal sealed class NamedPipeClientStream : PipeStream
	{
		private string m_normalizedPipePath;

		private TokenImpersonationLevel m_impersonationLevel;

		private PipeOptions m_pipeOptions;

		private HandleInheritability m_inheritability;

		private int m_access;

		public int NumberOfServerInstances
		{
			[SecurityCritical]
			get
			{
				CheckPipePropertyOperations();
				int result;
				if (!Microsoft.Win32.UnsafeNativeMethods.GetNamedPipeHandleState(base.InternalHandle, Microsoft.Win32.UnsafeNativeMethods.NULL, out result, Microsoft.Win32.UnsafeNativeMethods.NULL, Microsoft.Win32.UnsafeNativeMethods.NULL, Microsoft.Win32.UnsafeNativeMethods.NULL, 0))
				{
					base.WinIOError(Marshal.GetLastWin32Error());
				}
				return result;
			}
		}

		public NamedPipeClientStream(string pipeName)
			: this(".", pipeName, PipeDirection.InOut, PipeOptions.None, TokenImpersonationLevel.None, HandleInheritability.None)
		{
		}

		public NamedPipeClientStream(string serverName, string pipeName)
			: this(serverName, pipeName, PipeDirection.InOut, PipeOptions.None, TokenImpersonationLevel.None, HandleInheritability.None)
		{
		}

		public NamedPipeClientStream(string serverName, string pipeName, PipeDirection direction)
			: this(serverName, pipeName, direction, PipeOptions.None, TokenImpersonationLevel.None, HandleInheritability.None)
		{
		}

		public NamedPipeClientStream(string serverName, string pipeName, PipeDirection direction, PipeOptions options)
			: this(serverName, pipeName, direction, options, TokenImpersonationLevel.None, HandleInheritability.None)
		{
		}

		public NamedPipeClientStream(string serverName, string pipeName, PipeDirection direction, PipeOptions options, TokenImpersonationLevel impersonationLevel)
			: this(serverName, pipeName, direction, options, impersonationLevel, HandleInheritability.None)
		{
		}

		public NamedPipeClientStream(string serverName, string pipeName, PipeDirection direction, PipeOptions options, TokenImpersonationLevel impersonationLevel, HandleInheritability inheritability)
			: base(direction, 0)
		{
			if (pipeName == null)
			{
				throw new ArgumentNullException("pipeName");
			}
			if (serverName == null)
			{
				throw new ArgumentNullException("serverName", System.SR.GetString("ArgumentNull_ServerName"));
			}
			if (pipeName.Length == 0)
			{
				throw new ArgumentException(System.SR.GetString("Argument_NeedNonemptyPipeName"));
			}
			if (serverName.Length == 0)
			{
				throw new ArgumentException(System.SR.GetString("Argument_EmptyServerName"));
			}
			if ((options & (PipeOptions)1073741823) != 0)
			{
				throw new ArgumentOutOfRangeException("options", System.SR.GetString("ArgumentOutOfRange_OptionsInvalid"));
			}
			if (impersonationLevel >= TokenImpersonationLevel.None && impersonationLevel <= TokenImpersonationLevel.Delegation)
			{
				if (inheritability >= HandleInheritability.None && inheritability <= HandleInheritability.Inheritable)
				{
					m_normalizedPipePath = Path.GetFullPath("\\\\" + serverName + "\\pipe\\" + pipeName);
					if (string.Compare(m_normalizedPipePath, "\\\\.\\pipe\\anonymous", StringComparison.OrdinalIgnoreCase) == 0)
					{
						throw new ArgumentOutOfRangeException("pipeName", System.SR.GetString("ArgumentOutOfRange_AnonymousReserved"));
					}
					m_inheritability = inheritability;
					m_impersonationLevel = impersonationLevel;
					m_pipeOptions = options;
					if ((PipeDirection.In & direction) != 0)
					{
						m_access |= -2147483648;
					}
					if ((PipeDirection.Out & direction) != 0)
					{
						m_access |= 1073741824;
					}
					return;
				}
				throw new ArgumentOutOfRangeException("inheritability", System.SR.GetString("ArgumentOutOfRange_HandleInheritabilityNoneOrInheritable"));
			}
			throw new ArgumentOutOfRangeException("impersonationLevel", System.SR.GetString("ArgumentOutOfRange_ImpersonationInvalid"));
		}

		public NamedPipeClientStream(string serverName, string pipeName, PipeAccessRights desiredAccessRights, PipeOptions options, TokenImpersonationLevel impersonationLevel, HandleInheritability inheritability)
			: base(DirectionFromRights(desiredAccessRights), 0)
		{
			if (pipeName == null)
			{
				throw new ArgumentNullException("pipeName");
			}
			if (serverName == null)
			{
				throw new ArgumentNullException("serverName", System.SR.GetString("ArgumentNull_ServerName"));
			}
			if (pipeName.Length == 0)
			{
				throw new ArgumentException(System.SR.GetString("Argument_NeedNonemptyPipeName"));
			}
			if (serverName.Length == 0)
			{
				throw new ArgumentException(System.SR.GetString("Argument_EmptyServerName"));
			}
			if ((options & (PipeOptions)1073741823) != 0)
			{
				throw new ArgumentOutOfRangeException("options", System.SR.GetString("ArgumentOutOfRange_OptionsInvalid"));
			}
			if (impersonationLevel >= TokenImpersonationLevel.None && impersonationLevel <= TokenImpersonationLevel.Delegation)
			{
				if (inheritability >= HandleInheritability.None && inheritability <= HandleInheritability.Inheritable)
				{
					if ((desiredAccessRights & ~(PipeAccessRights.ReadData | PipeAccessRights.WriteData | PipeAccessRights.ReadAttributes | PipeAccessRights.WriteAttributes | PipeAccessRights.ReadExtendedAttributes | PipeAccessRights.WriteExtendedAttributes | PipeAccessRights.CreateNewInstance | PipeAccessRights.Delete | PipeAccessRights.ReadPermissions | PipeAccessRights.ChangePermissions | PipeAccessRights.TakeOwnership | PipeAccessRights.Synchronize | PipeAccessRights.AccessSystemSecurity)) != 0)
					{
						throw new ArgumentOutOfRangeException("desiredAccessRights", System.SR.GetString("ArgumentOutOfRange_InvalidPipeAccessRights"));
					}
					m_normalizedPipePath = Path.GetFullPath("\\\\" + serverName + "\\pipe\\" + pipeName);
					if (string.Compare(m_normalizedPipePath, "\\\\.\\pipe\\anonymous", StringComparison.OrdinalIgnoreCase) == 0)
					{
						throw new ArgumentOutOfRangeException("pipeName", System.SR.GetString("ArgumentOutOfRange_AnonymousReserved"));
					}
					m_inheritability = inheritability;
					m_impersonationLevel = impersonationLevel;
					m_pipeOptions = options;
					m_access = (int)desiredAccessRights;
					return;
				}
				throw new ArgumentOutOfRangeException("inheritability", System.SR.GetString("ArgumentOutOfRange_HandleInheritabilityNoneOrInheritable"));
			}
			throw new ArgumentOutOfRangeException("impersonationLevel", System.SR.GetString("ArgumentOutOfRange_ImpersonationInvalid"));
		}

		private static PipeDirection DirectionFromRights(PipeAccessRights rights)
		{
			PipeDirection pipeDirection = (PipeDirection)0;
			if ((rights & PipeAccessRights.ReadData) != 0)
			{
				pipeDirection |= PipeDirection.In;
			}
			if ((rights & PipeAccessRights.WriteData) != 0)
			{
				pipeDirection |= PipeDirection.Out;
			}
			return pipeDirection;
		}

		[SecurityCritical]
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		public NamedPipeClientStream(PipeDirection direction, bool isAsync, bool isConnected, SafePipeHandle safePipeHandle)
			: base(direction, 0)
		{
			if (Microsoft.Win32.UnsafeNativeMethods.GetFileType(safePipeHandle) != 3)
			{
				throw new IOException(System.SR.GetString("IO_IO_InvalidPipeHandle"));
			}
			base.InitializeHandle(safePipeHandle, true, isAsync);
			if (isConnected)
			{
				base.State = PipeState.Connected;
			}
		}

		~NamedPipeClientStream()
		{
			Dispose(false);
		}

		public void Connect()
		{
			Connect(-1);
		}

		[SecurityCritical]
		public void Connect(int timeout)
		{
			CheckConnectOperationsClient();
			if (timeout < 0 && timeout != -1)
			{
				throw new ArgumentOutOfRangeException("timeout", System.SR.GetString("ArgumentOutOfRange_InvalidTimeout"));
			}
			SECURITY_ATTRIBUTES secAttrs = PipeStream.GetSecAttrs(m_inheritability);
			int num = (int)m_pipeOptions;
			if (m_impersonationLevel != 0)
			{
				num |= 0x100000;
				num |= (int)(m_impersonationLevel - 1) << 16;
			}
			int tickCount = Environment.TickCount;
			int num2 = 0;
			do
			{
				if (!Microsoft.Win32.UnsafeNativeMethods.WaitNamedPipe(m_normalizedPipePath, timeout - num2))
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					switch (lastWin32Error)
					{
						case 2:
							continue;
						case 0:
							goto end_IL_005c;
					}
					System.IO.__Error.WinIOError(lastWin32Error, string.Empty);
				}
				SafePipeHandle safePipeHandle = Microsoft.Win32.UnsafeNativeMethods.CreateNamedPipeClient(m_normalizedPipePath, m_access, FileShare.None, secAttrs, FileMode.Open, num, Microsoft.Win32.UnsafeNativeMethods.NULL);
				if (safePipeHandle.IsInvalid)
				{
					int lastWin32Error2 = Marshal.GetLastWin32Error();
					if (lastWin32Error2 != 231)
					{
						System.IO.__Error.WinIOError(lastWin32Error2, string.Empty);
						goto IL_00cc;
					}
					continue;
				}
				goto IL_00cc;
			IL_00cc:
				base.InitializeHandle(safePipeHandle, false, (m_pipeOptions & PipeOptions.Asynchronous) != PipeOptions.None);
				base.State = PipeState.Connected;
				return;
				// continue;
			end_IL_005c:
				break;
			}
			while (timeout == -1 || (num2 = Environment.TickCount - tickCount) < timeout);
			throw new TimeoutException();
		}

		[SecurityCritical]
		protected internal override void CheckPipePropertyOperations()
		{
			base.CheckPipePropertyOperations();
			if (base.State == PipeState.WaitingToConnect)
			{
				throw new InvalidOperationException(System.SR.GetString("InvalidOperation_PipeNotYetConnected"));
			}
			if (base.State != PipeState.Broken)
			{
				return;
			}
			throw new IOException(System.SR.GetString("IO_IO_PipeBroken"));
		}

		private void CheckConnectOperationsClient()
		{
			if (base.State == PipeState.Connected)
			{
				throw new InvalidOperationException(System.SR.GetString("InvalidOperation_PipeAlreadyConnected"));
			}
			if (base.State == PipeState.Closed)
			{
				System.IO.__Error.PipeNotOpen();
			}
		}
	}

}

#endif
