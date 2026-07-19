namespace SharedKernel.Messaging.Abstractions;

public interface IMessagePublisher
{
    /// <summary>
    /// Publishes <paramref name="message"/> with <paramref name="routingKey"/>.
    /// </summary>
    /// <param name="exchange">
    /// Exchange to publish to. When null, the app's configured <c>RabbitMqOptions.ExchangeName</c> is used.
    /// </param>
    Task PublishAsync<T>(T message, string routingKey, string? exchange = null,
        CancellationToken cancellationToken = default)
        where T : class;
}
