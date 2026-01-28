
using Hyperbee.Migrations;
using Hyperbee.Migrations.Providers.MongoDB.Resources;


namespace MongoNew.Migrations.Migrations;

[Migration( 1000 )]
public class Initial( MongoDBResourceRunner<Initial> resourceRunner ) : Migration
{
    public override async Task UpAsync( CancellationToken cancellationToken = default )
    {
        await resourceRunner.DocumentsFromAsync( ["mongonew/sample/sample.json"], cancellationToken );
    }
}
