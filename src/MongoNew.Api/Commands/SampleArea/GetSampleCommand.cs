
using FluentValidation.Results;
using Hyperbee.Pipeline;
using Hyperbee.Pipeline.Commands;
using Hyperbee.Pipeline.Context;
using MongoNew.Core.Commands;
using MongoNew.Core.Commands.Middleware;
using MongoNew.Data.Abstractions.Services;
using MongoNew.Data.Abstractions.Services.Models;
using MongoNew.Core.Extensions;


namespace MongoNew.Api.Commands.SampleArea;



public interface IGetSampleCommand : ICommandFunction<string, SampleDefinition>;

public class GetSampleCommand : ServiceCommandFunction<string, SampleDefinition>, IGetSampleCommand
{
    private readonly ISampleService _sampleService;

    public GetSampleCommand(
        ISampleService sampleService,
        IPipelineContextFactory pipelineContextFactory,
        ILogger<GetSampleCommand> logger)
        : base(pipelineContextFactory, logger)
    {
        _sampleService = sampleService;
    }

    protected override FunctionAsync<string, SampleDefinition> CreatePipeline()
    {
        return PipelineFactory
            .Start<string>()
            .WithLogging()
            .PipeAsync(GetSampleAsync)
            .Build();
    }
    
private async Task<SampleDefinition> GetSampleAsync(IPipelineContext context, string sampleId)
{
    return await _sampleService.GetSampleAsync(sampleId);
}

}

