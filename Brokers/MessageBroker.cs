using System;
using System.Collections.Generic;
using System.Text;
using PublishSubscribeDemo.Observers;

namespace PublishSubscribeDemo.Brokers
{
    internal class MessageBroker : IMessageBroker
    {
        private readonly Dictionary<string, List<ISubscriber>> _registry = new();
        private readonly Lock _lock = new();

        /// <summary>
        /// For subscriber to subscribe to a topic to receive messages
        /// </summary>
        /// <param name="topic">name of the topic</param>
        /// <param name="subscriber">subscriber to receive message</param>
        /// <exception cref="InvalidOperationException">If topic or subscriber is invalid</exception>
        public void Subscribe(string topic, ISubscriber subscriber)
        {
            ///if topic or subscriber is null then throw
            if (string.IsNullOrEmpty(topic) || subscriber == null)
            {
                throw new InvalidOperationException("Topic or subscriber is invalid");
            }

            ///lock it to ensure only one thread can access it prevent multi access
            lock (_lock)
            {
                ///get the list of subscribers subscribing to that topic
                ///if registry does not has the topic then add it to the list for the subscriber
                if (!_registry.TryGetValue(topic, out List<ISubscriber>? subscribers))
                {
                    subscribers = new List<ISubscriber>();
                    _registry[topic] = subscribers;
                }

                ///if subscribers already contain the topic then prevent it from being added again
                if (subscribers.Contains(subscriber))
                {
                    Console.WriteLine($"[Broker] {subscriber.GetType().Name} already subscribed to the topic");
                    return;
                }

                ///add the subscriber to the list
                subscribers.Add(subscriber);
            }

            Console.WriteLine($"[Broker] {subscriber.GetType().Name} subscribed successfully to topic: {topic}");
        }

        /// <summary>
        /// For subscriber to unsubscribe to a topic to stop receiving messages
        /// </summary>
        /// <param name="topic">name of the topic</param>
        /// <param name="subscriber">subscriber to receive message</param>
        /// <exception cref="InvalidOperationException">If topic or subscriber is invalid</exception>
        public void Unsubscribe(string topic, ISubscriber subscriber)
        {
            ///if topic or subscriber is null then throw
            if (string.IsNullOrEmpty(topic) || subscriber == null)
            {
                throw new InvalidOperationException("Topic or subscriber is null");
            }

            ///lock it to ensure only one thread can access it prevent multi access
            lock (_lock)
            {
                ///get the list of subscribers subscribing to that topic
                ///if registry does not has the topic then return
                if (!_registry.TryGetValue(topic, out List<ISubscriber>? subscribers))
                {
                    Console.WriteLine($"[Broker] Topic: {topic} not found");
                    return;
                }

                ///remove the subscriber from the list
                bool removed = subscribers.Remove(subscriber);

                ///if its not removed then subscriber was not subscribed to that topic
                if (!removed)
                {
                    Console.WriteLine($"[Broker] {subscriber.GetType().Name} was not subscribed to topic: {topic}");
                    return;
                }
            }

            Console.WriteLine($"[Broker] {subscriber.GetType().Name} removed for topic: {topic}");
        }

        /// <summary>
        /// Publish the message for subscribers who are subscribed to the topic
        /// </summary>
        /// <param name="topic">name of the topic</param>
        /// <param name="message">message to be published</param>
        /// <exception cref="InvalidOperationException">If topic or message is invalid</exception>
        public async Task PublishAsync(string topic, string message)
        {
            if (string.IsNullOrEmpty(topic) || string.IsNullOrEmpty(message))
            {
                throw new InvalidOperationException("Topic or message is null");
            }

            ///to get the current list of subscribers
            List<ISubscriber> snapshot;

            ///lock it to ensure only one thread can access it prevent multi access
            lock (_lock)
            {
                ///get the list of subscribers subscribing to that topic
                ///if registry does not has the topic then return
                if (!_registry.TryGetValue(topic, out List<ISubscriber>? subscribers))
                {
                    Console.WriteLine($"[Broker] No subscribers for topic: {topic}");
                    return;
                }

                ///prevent collection from being modified afterwards
                snapshot = subscribers;
            }

            ///define a list of tasks toperform
            List<Task> tasks = new List<Task>();

            ///loop through the list of subscribers and add them to receive the message
            foreach (ISubscriber subscriber in snapshot)
            {
                tasks.Add(subscriber.Receive(message));
            }

            ///perform the task after the loop is done
            await Task.WhenAll(tasks);

            Console.WriteLine($"[Broker] Message published to topic: {topic}");
        }
    }
}
