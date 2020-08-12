#if NETFX

using System;
using System.Runtime.InteropServices;

namespace IWshRuntimeLibrary
{
	// Token: 0x0200003B RID: 59
	[CoClass(typeof(IWshShortcut_ClassClass))]
	[Guid("F935DC23-1CF0-11D0-ADB9-00C04FD58A0B")]
	[ComImport]
	internal interface IWshShortcut_Class : IWshShortcut
	{
	}
}

#endif
