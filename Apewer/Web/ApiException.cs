using System;
using System.Collections.Generic;
using System.Text;

namespace Apewer.Web
{

    /// <summary>表示在 API 执行过程中发生的错误。</summary>
    public sealed class ApiException : Exception
    {

        internal ApiException(string message) { }

    }

}
