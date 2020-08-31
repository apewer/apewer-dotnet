#if NET20

using System;
using System.Collections.Generic;
using System.Text;

namespace System.IO.Pipes
{

	[Serializable]
	internal enum PipeState
	{
		WaitingToConnect,
		Connected,
		Broken,
		Disconnected,
		Closed
	}

}

#endif
