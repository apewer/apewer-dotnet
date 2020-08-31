using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Apewer.Internals.Interop
{
    
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    internal struct TokenPrivilege
    {

        public int Count;

        public long Luid;

        public int Attr;

    }

}
