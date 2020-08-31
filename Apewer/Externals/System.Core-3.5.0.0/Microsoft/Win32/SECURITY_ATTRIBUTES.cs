#if NET20

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.Win32
{

	[StructLayout(LayoutKind.Sequential)]
	internal class SECURITY_ATTRIBUTES
	{
		internal int nLength;

		internal unsafe byte* pSecurityDescriptor;

		internal int bInheritHandle;
	}

}

#endif
