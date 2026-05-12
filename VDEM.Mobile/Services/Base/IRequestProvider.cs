using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace VDEM.Mobile.Services.Base
{
    /// <summary>
    /// Interface RequestProvider
    /// </summary>
    public interface IRequestProvider
    {
        /// <summary>
        /// Get call
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="uri"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        Task<TResult> GetAsync<TResult>(string uri, string token = "");
        /// <summary>
        /// Post call
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="uri"></param>
        /// <param name="data"></param>
        /// <param name="token"></param>
        /// <param name="header"></param>
        /// <returns></returns>
        Task<TResult> PostAsync<TResult>(string uri, TResult data, string token = "", string header = "");

        Task<TResult> PostAsync<TRequest, TResult>(string uri, TRequest data, string token = "", string header = "");

    }
}
