using System.Runtime.CompilerServices;

namespace SharedKernel.Messaging.RabbitMq;

public class AsyncLazy<T>(Func<Task<T>> valueFactory) : Lazy<Task<T>>(() => Task.Run(valueFactory))
{
    public TaskAwaiter<T> GetAwaiter() => Value.GetAwaiter();
}