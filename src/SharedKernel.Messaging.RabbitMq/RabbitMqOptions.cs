namespace SharedKernel.Messaging.RabbitMq;

public class RabbitMqOptions
{
    public const string SectionName = "RabbitMQ";

    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string VirtualHost { get; set; } = "/";

    /// <summary>
    /// The primary exchange this app publishes to / consumes from. App-specific — set per product in
    /// config (e.g. "habits-direct", "payments-direct"). Intentionally has no default so the shared
    /// kernel carries no product name.
    /// </summary>
    public string ExchangeName { get; set; } = "";

    /// <summary>
    /// Exchange type for <see cref="ExchangeName"/>. Generic convention; defaults to "direct".
    /// </summary>
    public string ExchangeType { get; set; } = "direct";

    /// <summary>
    /// The Dead Letter Exchange failed messages are routed to. App-specific — set per product in config
    /// (e.g. "habits-dlx"). No default, for the same reason as <see cref="ExchangeName"/>.
    /// </summary>
    public string DeadLetterExchangeName { get; set; } = "";

    /// <summary>
    /// Suffix appended to a queue name to form its Dead Letter Queue. Generic convention; defaults to ".dlq".
    /// </summary>
    public string DeadLetterQueueSuffix { get; set; } = ".dlq";

    /// <summary>
    /// Maximum number of times a message will be requeued before being sent to the Dead Letter Exchange
    /// </summary>
    public int MaxRetryCount { get; set; } = 3;

    /// <summary>
    /// Delay in milliseconds before requeuing a failed message
    /// </summary>
    public int RetryDelayMs { get; set; } = 5000;
}