#if NETFX

using System;
using System.Runtime.InteropServices;

namespace IWshRuntimeLibrary
{
	// Token: 0x0200004D RID: 77
	[CoClass(typeof(WshExecClass))]
	[Guid("08FED190-BE19-11D3-A28B-00104BD35090")]
	[ComImport]
	internal interface WshExec : IWshExec
	{
	}
}

#endif
