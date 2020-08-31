#if NETFX

using System;
using System.Runtime.InteropServices;

namespace IWshRuntimeLibrary
{
	// Token: 0x02000047 RID: 71
	[Guid("F935DC29-1CF0-11D0-ADB9-00C04FD58A0B")]
	[CoClass(typeof(IWshEnvironment_ClassClass))]
	[ComImport]
	internal interface IWshEnvironment_Class : IWshEnvironment
	{
	}
}

#endif
