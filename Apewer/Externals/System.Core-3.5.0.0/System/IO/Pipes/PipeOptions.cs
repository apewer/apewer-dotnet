#if NET20

using System;
using System.Collections.Generic;
using System.Text;

namespace System.IO.Pipes
{

	[Serializable]
	[Flags]
	internal enum PipeOptions
	{
		None = 0x0,
		WriteThrough = int.MinValue,
		Asynchronous = 0x40000000
	}

}

#endif
