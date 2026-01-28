using Microsoft.Extensions.Logging;
using NSubstitute;
using MongoNew.Api.Commands.SampleArea;
using MongoNew.Api.Validators;
using MongoNew.Core.Identity;
using MongoNew.Core.Validators;
using MongoNew.Data.Abstractions.Entity;
using MongoNew.Data.Abstractions.Services;
using MongoNew.Tests.TestSupport;

using MongoDB.Driver;


namespace MongoNew.Tests.Commands.SampleArea;

[TestClass]
public class CreateSampleCommandTests
{
   
   private readonly IMongoDatabase _database;

public CreateSampleCommandTests()
{
    // Initialize your MongoDB connection here (connect to your running container)
    var connectionString = "mongodb://test:test@mongodb:27017/";
    var client = new MongoClient(connectionString);
    _database = client.GetDatabase("test");
}

   
    // test support
    private static ICreateSampleCommand CreateCommand()
    {
        var logger = Substitute.For<ILogger<CreateSampleCommand>>();

        var validatorProvider = Substitute.For<IValidatorProvider>();
        validatorProvider.For<Sample>().Returns( new SampleValidation() );

        var prinicipalProvider = Substitute.For<IPrincipalProvider>();

        var pipelineContextFactory = PipelineContextFactoryFixture.Next( validatorProvider: validatorProvider );
        var sampleService = Substitute.For<ISampleService>();

        return new CreateSampleCommand( sampleService, prinicipalProvider, pipelineContextFactory, logger );
    }

    [TestMethod]
    public async Task Should_execute_command()
    {
        // arrange
        var command = CreateCommand();

        // act
        var result = await command.ExecuteAsync( new CreateSample( "Test Sample", "This is a test") );

        // assert
        Assert.IsTrue( result.Context.Success, result.ContextMessage() );
    }

    [TestMethod]
    public async Task Should_Create_Sample()
    {
        // arrange
        var command = CreateCommand();

        // act
        var result = await command.ExecuteAsync( new CreateSample( "Test Sample", "This is a test") );

        // assert
        Assert.IsTrue( result.Context.Success, result.ContextMessage() );
    }

    [TestMethod]
    public async Task Should_Fail_Create_Sample()
    {
        // arrange
        var command = CreateCommand();

        // act
        var result = await command.ExecuteAsync( new CreateSample( null, "This is a test" ) );

        // assert
        Assert.IsFalse( result.Context.Success, result.ContextMessage() );
    }
}
