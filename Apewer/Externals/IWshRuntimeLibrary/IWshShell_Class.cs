#if NETFX

using System;
using System.Runtime.InteropServices;

namespace IWshRuntimeLibrary
{
	// Token: 0x02000037 RID: 55
	[Guid("41904400-BE18-11D3-A28B-00104BD35090")]
	[CoClass(typeof(IWshShell_ClassClass))]
	[ComImport]
	internal interface IWshShell_Class : IWshShell3
	{
	}
}

#endif
