using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Apewer.Source
{

    /// <summary>数据库引擎接口。</summary>
    public interface IDatabaseQuery
    {

        /// <summary>查询。</summary>
        IQuery Query(string statement);

        /// <summary>查询。</summary>
        IQuery Query(string statement, IEnumerable<IDataParameter> parameters);

    }

}
