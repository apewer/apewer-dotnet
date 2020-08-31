#if NETFX

using System;
using System.Runtime.InteropServices;

namespace IWshRuntimeLibrary
{
	// Token: 0x02000029 RID: 41
	[CoClass(typeof(FolderClass))]
	[Guid("C7C3F5A2-88A3-11D0-ABCB-00A0C90FFFC0")]
	[ComImport]
	internal interface Folder : IFolder
	{
	}
}

#endif
