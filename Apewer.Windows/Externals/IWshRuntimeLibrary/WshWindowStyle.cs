#if NETFX

using System;
using System.Runtime.InteropServices;

namespace IWshRuntimeLibrary
{
	// Token: 0x02000032 RID: 50
	[Guid("F935DC1F-1CF0-11D0-ADB9-00C04FD58A0B")]
	internal enum WshWindowStyle
	{
		// Token: 0x04000049 RID: 73
		WshHide,
		// Token: 0x0400004A RID: 74
		WshNormalFocus,
		// Token: 0x0400004B RID: 75
		WshMinimizedFocus,
		// Token: 0x0400004C RID: 76
		WshMaximizedFocus,
		// Token: 0x0400004D RID: 77
		WshNormalNoFocus,
		// Token: 0x0400004E RID: 78
		WshMinimizedNoFocus = 6
	}
}

#endif
