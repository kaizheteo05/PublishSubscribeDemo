using PublishSubscribeDemo;
using PublishSubscribeDemo.Brokers;
using PublishSubscribeDemo.Subscribers;
using PublishSubscribeDemo.Transformers;

///initialise the broker and transformer
MessageBroker broker = new MessageBroker();
DataTransformer transformer = new DataTransformer();

///initialise the publisher by passing the broker and transformer
Publishers publishers = new Publishers(broker, transformer);

///initialise the subscribers to receive messages
ConsoleSubscriber consoleSubscriber = new ConsoleSubscriber();
FileSubscriber fileSubscriber = new FileSubscriber();

///make the two subscribers subscribe to the topic messages at the broker
broker.Subscribe("messages", consoleSubscriber);
broker.Subscribe("messages", fileSubscriber);

///publish the first message hello
await publishers.PublishAsync("messages", "hello");

///unsubscribe for file subscriber
broker.Unsubscribe("messages", fileSubscriber);

///pubish second message second hello
await publishers.PublishAsync("messages", "second hello");
