#if NETFX

using System;
using System.Runtime.InteropServices;

namespace IWshRuntimeLibrary
{
	// Token: 0x0200004B RID: 75
	[Guid("F935DC2B-1CF0-11D0-ADB9-00C04FD58A0B")]
	[CoClass(typeof(IWshURLShortcut_ClassClass))]
	[ComImport]
	internal interface IWshURLShortcut_Class : IWshURLShortcut
	{
	}
}

#endif
