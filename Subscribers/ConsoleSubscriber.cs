using System;
using System.Collections.Generic;
using System.Text;
using PublishSubscribeDemo.Observers;

namespace PublishSubscribeDemo.Subscribers
{
    /// <summary>
    /// Receive the message published and display in console
    /// </summary>
    internal class ConsoleSubscriber : ISubscriber
    {
        /// <summary>
        /// Receive the message and display in console
        /// </summary>
        /// <param name="message">message received from the publisher</param>
        public Task Receive(string message)
        {
            ///write to console
            Console.WriteLine(message);
            return Task.CompletedTask;
        }
    }
}
