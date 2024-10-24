using System;
using System.Collections.Generic;
using System.Text;

namespace Apewer.Web
{

    /// <summary>定义 API 响应模型。</summary>
    public interface IApiModel
    {

        /// <summary>输出。</summary>
        void Output(ApiContext context);

    }

}
