#if NETFX

using System;
using System.Runtime.InteropServices;

namespace IWshRuntimeLibrary
{
	// Token: 0x02000045 RID: 69
	[Guid("F935DC29-1CF0-11D0-ADB9-00C04FD58A0B")]
	[CoClass(typeof(WshEnvironmentClass))]
	[ComImport]
	internal interface WshEnvironment : IWshEnvironment
	{
	}
}

#endif
