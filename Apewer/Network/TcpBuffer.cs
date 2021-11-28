using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace Apewer
{

    internal class TcpBuffer
    {

        // TCP 传输缓冲区大小。
        public const int Size = 8192;

        public Socket Socket;
        public byte[] Buffer;

        public TcpBuffer()
        {
            Buffer = new byte[Size];
        }

    }

}
