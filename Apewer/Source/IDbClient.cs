using Apewer;
using System;
using System.Collections.Generic;
using System.Data;

namespace Apewer.Source
{

    /// <summary>数据库客户端。</summary>
    public interface IDbClient : IDisposable, IDbAdo, IDbOrm
    {

        /// <summary>获取或设置日志记录器。</summary>
        Logger Logger { get; set; }

    }

}
