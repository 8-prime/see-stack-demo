using System.Threading.Channels;

namespace SseDemo.Models;

public readonly struct ChangeInfoWriter<T>
{
    public Guid ChangeInfoId { get; init; }
    public ChannelWriter<T> ChangeWriter { get; init; }
}