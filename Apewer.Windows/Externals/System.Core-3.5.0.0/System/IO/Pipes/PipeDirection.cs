#if NET20

using System;
using System.Collections.Generic;
using System.Text;

namespace System.IO.Pipes
{

	[Serializable]
	internal enum PipeDirection
	{
		In = 1,
		Out,
		InOut
	}

}

#endif
