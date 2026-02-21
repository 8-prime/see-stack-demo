using System.Threading.Channels;

namespace SseDemo.Models;

public readonly struct ChangeInfoListener<T>
{
    public Guid ListenerId { get; init; }
    public Guid InfoId { get; init; }
    public ChannelReader<T> ListenerReader { get; init; }
}