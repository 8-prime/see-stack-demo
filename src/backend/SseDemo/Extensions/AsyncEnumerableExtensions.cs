using System.Diagnostics;
using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;

namespace SseDemo.Extensions;


public static class AsyncEnumerableExtensions
{
    extension<T>(IAsyncEnumerable<T> source)
    {
        public async IAsyncEnumerable<SseItem<T>> AsSseStream(string changeType, string finalType, T? finalItem = default, [EnumeratorCancellation] CancellationToken ct = default)
        {
            await foreach (var line in source.WithCancellation(ct))
            {
                yield return new SseItem<T>(line, changeType);
            }
            if (finalItem is not null)
            {
                yield return new SseItem<T>(finalItem, finalType);
            }
        }

        public async IAsyncEnumerable<SseItem<T>> AsThrottledSseStream(TimeSpan debounceInterval, string changeType, string finalType, T? finalItem = default, [EnumeratorCancellation] CancellationToken ct = default)
        {
            long lastTick = 0;
            await foreach (var line in source.WithCancellation(ct))
            {
                var currentTick = Stopwatch.GetTimestamp();
                if ((lastTick + debounceInterval.Ticks) > currentTick)
                {
                    continue;
                }
                lastTick = currentTick;
                yield return new SseItem<T>(line, changeType);
            }
            if (finalItem is not null)
            {
                yield return new SseItem<T>(finalItem, finalType);
            }
        }
    }
}