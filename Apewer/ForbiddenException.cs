using Apewer.Web;
using System;

namespace Apewer
{

    /// <summary>表示被禁止访问的错误。</summary>
    public sealed class ForbiddenException : Exception, IApiException
    {

        const string DefaultMessage = "禁止访问。";

        /// <summary>表示禁止访问的状态。</summary>
        public string Status { get => "Forbidden"; }

        /// <summary></summary>
        public ForbiddenException(string message = DefaultMessage) : base(message.IsEmpty() ? DefaultMessage : message) { }

        /// <summary></summary>
        public override string ToString() => $"<ForbiddenException> {Message}";

    }

}
