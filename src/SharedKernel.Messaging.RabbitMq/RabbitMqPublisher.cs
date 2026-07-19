using System.Collections.Concurrent;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using SharedKernel.Messaging.Abstractions;

namespace SharedKernel.Messaging.RabbitMq;



public sealed class RabbitMqPublisher : IMessagePublisher, IAsyncDisposable
{
    private readonly AsyncLazy<IChannel> _channel;
    private readonly ILogger<RabbitMqPublisher> _logger;
    private readonly RabbitMqOptions _options;

    // Each exchange is declared once, lazily, on first publish to it.
    private readonly ConcurrentDictionary<string, Lazy<Task>> _declaredExchanges = new();

    private int _disposed;

    public RabbitMqPublisher(
        IRabbitMqConnectionFactory connectionFactory,
        IOptions<RabbitMqOptions> options,
        ILogger<RabbitMqPublisher> logger)
    {
        _logger = logger;
        _options = options.Value;
        _channel = new AsyncLazy<IChannel>(async () =>
        {
            var connection = await connectionFactory.CreateConnection();

            var channelOptions = new CreateChannelOptions(true, true);
            var channel = await connection.CreateChannelAsync(channelOptions);

            return channel;
        });
    }

    public async Task PublishAsync<T>(T message, string routingKey, string? exchange = null,
        CancellationToken cancellationToken = default)
        where T : class
    {
        if (Interlocked.CompareExchange(ref _disposed, 0, 0) == 1)
        {
            throw new ObjectDisposedException(nameof(RabbitMqPublisher));
        }

        var targetExchange = string.IsNullOrEmpty(exchange) ? _options.ExchangeName : exchange;

        var channel = await _channel;

        if (!channel.IsOpen)
        {
            throw new InvalidOperationException("RabbitMQ channel is closed");
        }

        await EnsureExchangeDeclaredAsync(channel, targetExchange);

        var body = JsonSerializer.SerializeToUtf8Bytes(message);
        var properties = new BasicProperties
        {
            DeliveryMode = DeliveryModes.Persistent,
            ContentType = "application/json"
        };

        await channel.BasicPublishAsync(
            exchange: targetExchange,
            routingKey: routingKey,
            mandatory: false,
            basicProperties: properties,
            body: body,
            cancellationToken: cancellationToken
        );

        _logger.LogInformation(
            "Published message to exchange {Exchange} with routing key {RoutingKey}",
            targetExchange,
            routingKey);
    }

    private Task EnsureExchangeDeclaredAsync(IChannel channel, string exchange) =>
        _declaredExchanges.GetOrAdd(exchange, ex => new Lazy<Task>(() =>
            channel.ExchangeDeclareAsync(
                exchange: ex,
                type: _options.ExchangeType,
                durable: true,
                autoDelete: false))).Value;

    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 1)
        {
            return;
        }

        if (_channel.IsValueCreated)
        {
            var channel = await _channel;
            try
            {
                if (channel.IsOpen)
                {
                    await channel.CloseAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error closing channel");
            }
            finally
            {
                channel.Dispose();
            }
        }
    }
}
