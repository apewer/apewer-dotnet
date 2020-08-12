#if NETFX

using System;
using System.Runtime.InteropServices;

namespace IWshRuntimeLibrary
{
	// Token: 0x02000027 RID: 39
	[Guid("C7C3F5A1-88A3-11D0-ABCB-00A0C90FFFC0")]
	[CoClass(typeof(DrivesClass))]
	[ComImport]
	internal interface Drives : IDriveCollection
	{
	}
}

#endif
