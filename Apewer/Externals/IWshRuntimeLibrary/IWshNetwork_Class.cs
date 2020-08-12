#if NETFX

using System;
using System.Runtime.InteropServices;

namespace IWshRuntimeLibrary
{
	// Token: 0x0200003F RID: 63
	[CoClass(typeof(IWshNetwork_ClassClass))]
	[Guid("24BE5A31-EDFE-11D2-B933-00104B365C9F")]
	[ComImport]
	internal interface IWshNetwork_Class : IWshNetwork2
	{
	}
}

#endif
