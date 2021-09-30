

using System.Runtime.InteropServices;

namespace Apewer.Internals.Interop
{

    /// <summary></summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct BlendFunction
    {

        /// <summary></summary>
        public byte blendop;

        /// <summary></summary>
        public byte blendflags;

        /// <summary></summary>
        public byte sourceconstantalpha;

        /// <summary></summary>
        public byte alphaformat;

    }

}
