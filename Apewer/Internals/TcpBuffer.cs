using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace Apewer.Internals
{
    internal class TcpBuffer
    {

        /// <summary>TCP 传输缓冲区大小。</summary>
        public const int Size= 8192;

        public Socket Socket;
        public byte[] Buffer;

        public TcpBuffer()
        {
            Buffer = new byte[Size];
        }

    }

}
