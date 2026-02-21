using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SseDemo.Extensions;
using SseDemo.Models;
using SseDemo.Services;

namespace SseDemo.Endpoints;

public static class SseDemoEndpoints
{
    public static WebApplication MapSseEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("sse");

        group.MapPost("generate", StartGeneration);
        group.MapGet("{id:guid}", GetGeneratedData);
        group.MapGet("{id:guid}/throttled", GetThrottledGeneratedData);

        return app;
    }


    private static Results<NotFound, ServerSentEventsResult<Data>> GetGeneratedData(Guid id, [FromServices] ChangeInfoProvider<Data> changeInfoProvider)
    {
        if (changeInfoProvider.GetUpdates(id) is not { } updateInfo)
        {
            return TypedResults.NotFound();
        }
        return TypedResults.ServerSentEvents(updateInfo.ListenerReader.ReadAllAsync().AsSseStream("update", "final"));
    }

    private static Results<NotFound, ServerSentEventsResult<Data>> GetThrottledGeneratedData(Guid id, [FromServices] ChangeInfoProvider<Data> changeInfoProvider)
    {
        if (changeInfoProvider.GetUpdates(id) is not { } updateInfo)
        {
            return TypedResults.NotFound();
        }
        return TypedResults.ServerSentEvents(updateInfo.ListenerReader.ReadAllAsync().AsThrottledSseStream(TimeSpan.FromSeconds(2), "update", "final"));
    }

    private static Ok<GenerationResponseDto> StartGeneration([FromServices] DataGeneratorService dataGeneratorService)
    {
        Guid opid = dataGeneratorService.GenerateData(500, TimeSpan.FromMilliseconds(500));
        return TypedResults.Ok(new GenerationResponseDto
        {
            Id = opid
        });
    }
}