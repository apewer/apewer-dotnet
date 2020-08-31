#if NETFX

using System;
using System.Runtime.InteropServices;

namespace IWshRuntimeLibrary
{
	// Token: 0x02000039 RID: 57
	[CoClass(typeof(WshShortcutClass))]
	[Guid("F935DC23-1CF0-11D0-ADB9-00C04FD58A0B")]
	[ComImport]
	internal interface WshShortcut : IWshShortcut
	{
	}
}

#endif
