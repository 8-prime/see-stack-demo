using System.Runtime.CompilerServices;
using SseDemo.Models;

namespace SseDemo.Services;

public class DataGeneratorService : IAsyncDisposable
{
    private readonly ChangeInfoProvider<Data> _changeInfoProvider;
    private CancellationTokenSource _cancellationTokenSource = new();
    private Task _generationTask;
    private bool _disposed;

    public DataGeneratorService(ChangeInfoProvider<Data> changeInfoProvider)
    {
        _changeInfoProvider = changeInfoProvider;
    }

    public Guid GenerateData(int count, TimeSpan interval)
    {
        ChangeInfoWriter<Data> source = _changeInfoProvider.RegisterChangeInfoSource();
        _generationTask = Task.Run(() => RunGeneration(count, interval, source));
        return source.ChangeInfoId;
    }

    private async Task RunGeneration(int count, TimeSpan interval, ChangeInfoWriter<Data> infoWriter)
    {
        int generated = 0;
        while (!_cancellationTokenSource.Token.IsCancellationRequested && generated < count)
        {
            await infoWriter.ChangeWriter.WriteAsync(new Data
            {
                Message = $"Generating Datapoint {generated}"
            });
            generated++;
            try
            {
                await Task.Delay(interval, _cancellationTokenSource.Token);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
        infoWriter.ChangeWriter.Complete();
        await _changeInfoProvider.ClearUpdates(infoWriter.ChangeInfoId);
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }
        GC.SuppressFinalize(this);

        await _cancellationTokenSource.CancelAsync();
        if (_generationTask is not null)
        {
            await _generationTask;
        }
        _cancellationTokenSource.Dispose();
        _disposed = true;
    }
}