#if NETFX

using System;
using System.Runtime.InteropServices;

namespace IWshRuntimeLibrary
{
	// Token: 0x0200002F RID: 47
	[Guid("C7C3F5A5-88A3-11D0-ABCB-00A0C90FFFC0")]
	[CoClass(typeof(FilesClass))]
	[ComImport]
	internal interface Files : IFileCollection
	{
	}
}

#endif
