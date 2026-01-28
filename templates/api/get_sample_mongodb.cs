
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
