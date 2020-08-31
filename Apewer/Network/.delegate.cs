using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace Apewer.Network
{

    /// <summary></summary>
    public delegate void SocketReceivedEventHandler(object sender, string ip, int port, byte[] bytes);

    /// <summary></summary>
    public delegate void SocketEndPointEventHandler(object sender, string ip, int port);

    ///// <summary></summary>
    //public delegate void SocketExceptionCallback(object argSender, SocketException value);

    ///// <summary>返回 Http Progress 对象。</summary>
    //public delegate void HttpProgressCallback(object argSender, HttpProgress argValue);

}
