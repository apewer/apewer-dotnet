using System;
using System.Collections.Generic;
using System.Text;

namespace Apewer.Web
{

    /// <summary>输出前的检查。</summary>
    /// <returns>True: 继续执行输出。<br />False: 终止输出。</returns>
    public delegate bool ApiPreOutput(ApiContext context);

}
