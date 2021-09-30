using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Apewer.Source
{

    /// <summary>数据库引擎接口。</summary>
    public interface IDatabaseExecute
    {

        /// <summary>执行。</summary>
        IExecute Execute(string statement);

        /// <summary>执行。</summary>
        IExecute Execute(string statement, IEnumerable<IDataParameter> parameters);

    }

}
