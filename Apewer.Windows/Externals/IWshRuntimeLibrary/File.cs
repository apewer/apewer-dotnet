#if NETFX

using System;
using System.Runtime.InteropServices;

namespace IWshRuntimeLibrary
{
	// Token: 0x0200002D RID: 45
	[CoClass(typeof(FileClass))]
	[Guid("C7C3F5A4-88A3-11D0-ABCB-00A0C90FFFC0")]
	[ComImport]
	internal interface File : IFile
	{
	}
}

#endif
