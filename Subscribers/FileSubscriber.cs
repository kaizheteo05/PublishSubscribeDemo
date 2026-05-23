using System;
using System.Collections.Generic;
using System.Text;
using PublishSubscribeDemo.Observers;

namespace PublishSubscribeDemo.Subscribers
{
    /// <summary>
    /// Receive the message published and write it into file
    /// </summary>
    internal class FileSubscriber : ISubscriber
    {
        /// <summary>
        /// Receive the message and write it into file
        /// </summary>
        /// <param name="message">message received from the publisher</param>
        public async Task Receive(string message)
        {
            ///write to file
            await File.AppendAllTextAsync("output.txt", message);
        }
    }
}
