namespace Apewer.Web
{

    /// <summary>中间件。</summary>
    public interface IApiMiddleware
    {

        /// <summary>调用中间件。</summary>
        void Invoke(ApiContext context);

    }

}
