using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Apewer.Internals.Interop
{

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    internal class MMCKINFO
    {
        internal int ckID;

        internal int cksize;

        internal int fccType;

        internal int dwDataOffset;

        internal int dwFlags;
    }

}
