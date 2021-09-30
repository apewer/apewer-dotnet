#if NETFX

using System;
using System.Runtime.InteropServices;

namespace IWshRuntimeLibrary
{
	// Token: 0x0200003D RID: 61
	[Guid("24BE5A31-EDFE-11D2-B933-00104B365C9F")]
	[CoClass(typeof(WshNetworkClass))]
	[ComImport]
	internal interface WshNetwork : IWshNetwork2
	{
	}
}

#endif
