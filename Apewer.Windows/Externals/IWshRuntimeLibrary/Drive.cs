#if NETFX

using System;
using System.Runtime.InteropServices;

namespace IWshRuntimeLibrary
{
	// Token: 0x02000025 RID: 37
	[Guid("C7C3F5A0-88A3-11D0-ABCB-00A0C90FFFC0")]
	[CoClass(typeof(DriveClass))]
	[ComImport]
	internal interface Drive : IDrive
	{
	}
}

#endif
