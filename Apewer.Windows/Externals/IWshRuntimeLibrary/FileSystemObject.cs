#if NETFX

using System;
using System.Runtime.InteropServices;

namespace IWshRuntimeLibrary
{
	// Token: 0x02000023 RID: 35
	[CoClass(typeof(FileSystemObjectClass))]
	[Guid("2A0B9D10-4B87-11D3-A97A-00104B365C9F")]
	[ComImport]
	internal interface FileSystemObject : IFileSystem3
	{
	}
}

#endif
