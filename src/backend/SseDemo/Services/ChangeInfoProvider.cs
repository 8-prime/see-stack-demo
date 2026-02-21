using System.Collections.Concurrent;
using SseDemo.Models;

namespace SseDemo.Services;

public class ChangeInfoProvider<T>
{
    private readonly ConcurrentDictionary<Guid, ChangeInfoManager<T>> _changeInfoManagers = [];

    public ChangeInfoListener<T>? GetUpdates(Guid updateId)
    {
        if (!_changeInfoManagers.TryGetValue(updateId, out var manager))
        {
            return null;
        }

        return manager.AddListener();
    }

    public ChangeInfoWriter<T> RegisterChangeInfoSource()
    {
        var changeInfoId = Guid.NewGuid();
        var manager = _changeInfoManagers.GetOrAdd(changeInfoId, new ChangeInfoManager<T>(changeInfoId));
        return new ChangeInfoWriter<T>
        {
            ChangeInfoId = changeInfoId,
            ChangeWriter = manager.Writer
        };
    }

    public async Task ClearUpdates(Guid updateId)
    {
        if (!_changeInfoManagers.TryRemove(updateId, out var manager))
        {
            return;
        }
        await manager.DisposeAsync();
    }
}