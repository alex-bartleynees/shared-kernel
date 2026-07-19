namespace SharedKernel.Messaging.Abstractions;

public interface IMessageConsumer
{
    /// <summary>
    /// Binds <paramref name="queueName"/> to <paramref name="routingKey"/> and starts consuming.
    /// </summary>
    /// <param name="exchange">
    /// Exchange to bind to. When null, the app's configured <c>RabbitMqOptions.ExchangeName</c> is used.
    /// Pass an explicit value to consume from another product's exchange (e.g. a gateway's "payments-direct").
    /// </param>
    /// <param name="deadLetterExchange">
    /// Dead-letter exchange for this queue. When null, the configured <c>RabbitMqOptions.DeadLetterExchangeName</c>
    /// is used.
    /// </param>
    Task Subscribe<T>(string queueName, string routingKey, Func<T, Task> handler,
        string? exchange = null, string? deadLetterExchange = null)
        where T : class;

    Task StartAsync(CancellationToken cancellationToken = default);
    Task StopAsync(CancellationToken cancellationToken = default);
}