using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using MongoNew.Infrastructure.Extensions;
using MongoNew.Api.Commands.SampleArea;

namespace MongoNew.Api.Endpoints;

public static class SampleEndpoints
{
    public static RouteGroupBuilder MapSampleEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("api/sample")
            .WithTags("Sample")
            .WithApiVersionSet(
                endpoints.NewApiVersionSet()
                         .HasApiVersion(new ApiVersion(1, 0))
                         .Build())
            .HasApiVersion(1.0);

        group.MapPost("/", async (
            [FromServices] ICreateSampleCommand command,
            [FromBody] SampleRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await command.ExecuteAsync(request.ToCommand(), cancellationToken);
            return result.ToResult();
        });

        
        
        group.MapGet("/{sampleId}", async (
          [FromServices] IGetSampleCommand command,
          string sampleId,
          CancellationToken cancellationToken) =>
      {
          var result = await command.ExecuteAsync(sampleId, cancellationToken);
          return result.ToResult();
      });

group.MapPut("/{sampleId}", async (
    [FromServices] IUpdateSampleCommand command,
    string sampleId,
    [FromBody] SampleRequest request,
    CancellationToken cancellationToken) =>
{
    var result = await command.ExecuteAsync(request.ToCommand(sampleId), cancellationToken);
    return result.ToResult();
});

        

        return group;
    }

    public record SampleRequest(string Name, string Description)
    {
        public CreateSample ToCommand() => new(Name, Description);
        

public UpdateSample ToCommand(string sampleId) => new(sampleId, Name, Description);

    }
}
