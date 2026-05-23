using System;
using System.Collections.Generic;
using System.Text;
using PublishSubscribeDemo.Observers;

namespace PublishSubscribeDemo
{
    internal class Publishers
    {
        private IMessageBroker _broker;
        private IDataTransformer _transformer;

        public Publishers (IMessageBroker broker, IDataTransformer transformer)
        {
            _broker = broker;
            _transformer = transformer;
        }

        /// <summary>
        /// Publish the message to the topic
        /// </summary>
        /// <param name="topic">topic to publish</param>
        /// <param name="userInput">message to publish</param>
        public async Task PublishAsync(string topic, string userInput)
        {
            string transformedText = _transformer.TransformText(userInput);

            await _broker.PublishAsync(topic, transformedText);
        }
    }
}
