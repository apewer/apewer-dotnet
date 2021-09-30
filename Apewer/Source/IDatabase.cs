using Apewer;
using System;
using System.Collections.Generic;
using System.Data;

namespace Apewer.Source
{

    /// <summary>数据库引擎接口。</summary>
    public interface IDatabase : IDisposable, IDatabaseBase, IDatabaseQuery, IDatabaseExecute, IDatabaseOrm { }

}
