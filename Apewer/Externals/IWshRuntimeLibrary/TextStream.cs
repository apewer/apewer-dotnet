#if NETFX

using System;
using System.Runtime.InteropServices;

namespace IWshRuntimeLibrary
{
	// Token: 0x02000031 RID: 49
	[CoClass(typeof(TextStreamClass))]
	[Guid("53BAD8C1-E718-11CF-893D-00A0C9054228")]
	[ComImport]
	internal interface TextStream : ITextStream
	{
	}
}

#endif
