#if !NET20

namespace Apewer.WebSocket
{

    /// <summary></summary>
    public delegate void SocketEvent(Connection socket);

    /// <summary></summary>
    public delegate void SocketEvent<T>(Connection socket, T argument);

    /// <summary></summary>
    public delegate void ServerEvent<T>(GenericServer server, T argument);

}

#endif