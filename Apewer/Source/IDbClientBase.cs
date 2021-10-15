using System;
using System.Collections.Generic;
using System.Text;

namespace Apewer.Source
{

    /// <summary>数据库引擎接口。</summary>
    public interface IDbClientBase : IDisposable
    {

        /// <summary>获取或设置日志记录器。</summary>
        Logger Logger { get; set; }

    }

}
