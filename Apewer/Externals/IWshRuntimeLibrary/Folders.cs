#if NETFX

using System;
using System.Runtime.InteropServices;

namespace IWshRuntimeLibrary
{
	// Token: 0x0200002B RID: 43
	[CoClass(typeof(FoldersClass))]
	[Guid("C7C3F5A3-88A3-11D0-ABCB-00A0C90FFFC0")]
	[ComImport]
	internal interface Folders : IFolderCollection
	{
	}
}

#endif
