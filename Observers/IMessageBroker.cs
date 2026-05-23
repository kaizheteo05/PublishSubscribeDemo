using System;
using System.Collections.Generic;
using System.Text;

namespace PublishSubscribeDemo.Observers
{
    internal interface IMessageBroker
    {
        /// <summary>
        /// For subscriber to subscribe to a topic to receive messages
        /// </summary>
        /// <param name="topic">name of the topic</param>
        /// <param name="subscriber">subscriber to receive message</param>
        /// <exception cref="InvalidOperationException">If topic or subscriber is invalid</exception>
        void Subscribe(string topic, ISubscriber subscriber);

        /// <summary>
        /// For subscriber to unsubscribe to a topic to stop receiving messages
        /// </summary>
        /// <param name="topic">name of the topic</param>
        /// <param name="subscriber">subscriber to receive message</param>
        /// <exception cref="InvalidOperationException">If topic or subscriber is invalid</exception>
        void Unsubscribe(string topic, ISubscriber subscriber);

        /// <summary>
        /// Publish the message for subscribers who are subscribed to the topic
        /// </summary>
        /// <param name="topic">name of the topic</param>
        /// <param name="message">message to be published</param>
        /// <exception cref="InvalidOperationException">If topic or message is invalid</exception>
        Task PublishAsync(string topic, string message);
    }
}
