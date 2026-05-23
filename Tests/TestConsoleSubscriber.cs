using System;
using System.Collections.Generic;
using System.Text;
using PublishSubscribeDemo.Observers;

namespace PublishSubscribeDemo.Tests
{
    internal class TestConsoleSubscriber : ISubscriber
    {
        /// <summary>
        /// Received message from publisher
        /// </summary>
        public string? ReceivedMessage { get; private set; }

        /// <summary>
        /// Receieve the message from publisher
        /// </summary>
        /// <param name="message">message published</param>
        public Task Receive(string message)
        {
            ///assign the received message variable
            ReceivedMessage = message;

            return Task.CompletedTask;
        }
    }
}
