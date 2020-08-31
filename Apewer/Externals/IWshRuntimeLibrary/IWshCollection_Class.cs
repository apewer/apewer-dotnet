#if NETFX

using System;
using System.Runtime.InteropServices;

namespace IWshRuntimeLibrary
{
	// Token: 0x02000043 RID: 67
	[Guid("F935DC27-1CF0-11D0-ADB9-00C04FD58A0B")]
	[CoClass(typeof(IWshCollection_ClassClass))]
	[ComImport]
	internal interface IWshCollection_Class : IWshCollection
	{
	}
}

#endif
