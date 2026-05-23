using System;
using System.Collections.Generic;
using System.Text;
using PublishSubscribeDemo.Brokers;
using PublishSubscribeDemo.Subscribers;
using Xunit;

namespace PublishSubscribeDemo.Tests
{
    /// <summary>
    /// Message broker test class to perform unit tests
    /// </summary>
    public class MessageBrokerTests
    {
        [Fact]
        public async Task PublishAsync_ShouldNotifySubscribers()
        {
            ///initialise the message broker and subscriber
            MessageBroker broker = new MessageBroker();
            TestConsoleSubscriber subscriber = new TestConsoleSubscriber();

            ///subscriber to subscribe to messages topic
            broker.Subscribe("messages", subscriber);

            ///broker publish hello to messages topic
            await broker.PublishAsync("messages", "hello");

            ///see if it recieves hello after publishing
            Assert.Equal("hello", subscriber.ReceivedMessage);
        }
    }
}
