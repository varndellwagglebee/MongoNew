

using MongoDB.Driver;
using MongoDB.Bson;

using Hyperbee.Pipeline;
using Hyperbee.Pipeline.Commands;
using Hyperbee.Pipeline.Context;
using MongoNew.Core.Commands;
using MongoNew.Core.Commands.Middleware;
using MongoNew.Core.Extensions;
using MongoNew.Data.Abstractions.Services;
using MongoNew.Data.Abstractions.Services.Models;
using MongoNew.Core.Services;

namespace MongoNew.Api.Commands.SampleArea;





public record UpdateSample(string sampleId, string Name, string Description);

public interface IUpdateSampleCommand : ICommandFunction<UpdateSample, SampleDefinition>;

public class UpdateSampleCommand : ServiceCommandFunction<UpdateSample, SampleDefinition>, IUpdateSampleCommand
{
    private readonly ISampleService _sampleService;

    public UpdateSampleCommand(
        ISampleService sampleService,
        IPipelineContextFactory pipelineContextFactory,
        ILogger<UpdateSampleCommand> logger)
        : base(pipelineContextFactory, logger)
    {
        _sampleService = sampleService;
    }

    protected override FunctionAsync<UpdateSample, SampleDefinition> CreatePipeline()
    {
        return PipelineFactory
            .Start<UpdateSample>()
            .WithLogging()
            .PipeAsync(UpdateSampleAsync)
            .Build();
    }

    private async Task<SampleDefinition> UpdateSampleAsync(IPipelineContext context, UpdateSample update)
    {
        await _sampleService.UpdateSampleAsync(update.sampleId, update.Name, update.Description);
        return new SampleDefinition(
            update.sampleId,
            update.Name,
            update.Description
        );
    }
}

