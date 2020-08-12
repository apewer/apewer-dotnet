#if NETFX

using System;
using System.Runtime.InteropServices;

namespace IWshRuntimeLibrary
{
	// Token: 0x02000041 RID: 65
	[Guid("F935DC27-1CF0-11D0-ADB9-00C04FD58A0B")]
	[CoClass(typeof(WshCollectionClass))]
	[ComImport]
	internal interface WshCollection : IWshCollection
	{
	}
}

#endif
