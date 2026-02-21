using System.Collections.Concurrent;
using System.Threading.Channels;

namespace SseDemo.Models;

public class ChangeInfoManager<T> : IAsyncDisposable
{
    private readonly Guid _changeInfoId;
    private readonly ConcurrentDictionary<Guid, Channel<T>> _listeners = [];
    private readonly Channel<T> _receiver = Channel.CreateUnbounded<T>();
    private readonly CancellationTokenSource _cancellationTokenSource;
    private Task? _dispatcher;
    private bool _disposed = false;

    public ChannelWriter<T> Writer => _receiver.Writer;

    public ChangeInfoManager(Guid changeInfoId)
    {
        _changeInfoId = changeInfoId;
        _cancellationTokenSource = new CancellationTokenSource();
    }

    public ChangeInfoManager(Guid changeInfoId, CancellationToken cancellationToken)
    {
        _changeInfoId = changeInfoId;
        _cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
    }

    public void Start()
    {
        if (_dispatcher is not null)
        {

            return;
        }
        _dispatcher = Task.Run(() => RunCore(_cancellationTokenSource.Token));
    }

    public ChangeInfoListener<T>? AddListener()
    {
        if (_disposed)
        {
            return null;
        }
        var listenerGuid = Guid.NewGuid();
        var channel = _listeners.GetOrAdd(listenerGuid, Channel.CreateUnbounded<T>());
        return new ChangeInfoListener<T>
        {
            InfoId = _changeInfoId,
            ListenerId = listenerGuid,
            ListenerReader = channel.Reader
        };
    }

    public bool RemoveListener(Guid listenerId)
    {
        return _listeners.TryRemove(listenerId, out _);
    }

    private async Task RunCore(CancellationToken cancellationToken)
    {
        await foreach (var entry in _receiver.Reader.ReadAllAsync(cancellationToken))
        {
            foreach (var listener in _listeners.Values)
            {
                listener.Writer.TryWrite(entry);
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }
        GC.SuppressFinalize(this);
        await _cancellationTokenSource.CancelAsync();
        _cancellationTokenSource.Dispose();
        if (_dispatcher is not null)
        {
            await _dispatcher;
        }
        _disposed = true;
    }
}