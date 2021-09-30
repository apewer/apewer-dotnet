#if NET20

using Apewer.Internals.Interop;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;
using System;
using System.Security;
using System.Security.Permissions;

namespace Microsoft.Win32.SafeHandles
{

	[SecurityCritical(SecurityCriticalScope.Everything)]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
	internal sealed class SafePipeHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		private SafePipeHandle()
			: base(true)
		{
		}

		public SafePipeHandle(IntPtr preexistingHandle, bool ownsHandle)
			: base(ownsHandle)
		{
			base.SetHandle(preexistingHandle);
		}

		protected override bool ReleaseHandle()
		{
			return Kernel32.CloseHandle(base.handle);
		}
	}

}

#endif
