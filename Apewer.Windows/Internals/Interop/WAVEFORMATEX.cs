using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Apewer.Internals.Interop
{

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
	internal class WAVEFORMATEX
	{
		internal short wFormatTag;

		internal short nChannels;

		internal int nSamplesPerSec;

		internal int nAvgBytesPerSec;

		internal short nBlockAlign;

		internal short wBitsPerSample;

		internal short cbSize;
	}

}
