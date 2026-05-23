using System;
using System.Collections.Generic;
using System.Text;

namespace PublishSubscribeDemo.Observers
{
    /// <summary>
    /// ISubscriber to receive the data passed
    /// </summary>
    internal interface ISubscriber
    {
        /// <summary>
        /// Receive the transformed message and perform actions with it
        /// </summary>
        /// <param name="message">Transformed message from the data transformer</param>
        /// <returns></returns>
        Task Receive(string message);
    }
}
