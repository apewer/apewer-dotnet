namespace Apewer.Web
{

    /// <summary>执行 API 时发生的异常。</summary>
    public interface IApiException
    {

        /// <summary>异常状态。</summary>
        string Status { get; }

        /// <summary>错误消息。</summary>
        string Message { get; }

    }

}
