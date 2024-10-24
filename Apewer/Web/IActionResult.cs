using System;
using System.Collections.Generic;
using System.Text;

namespace Apewer.Web
{

    /// <summary>定义如何输出 API 结果。</summary>
    public interface IActionResult
    {

        /// <summary>执行结果。</summary>
        void ExecuteResult(ApiContext context);

    }

}
