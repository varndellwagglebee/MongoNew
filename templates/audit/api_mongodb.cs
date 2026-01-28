Audit.Core.Configuration
        .Setup()
        .UseMongoDB( config => config
            .ConnectionString( connectionString )
            .Database("mongonew")
            .Collection( "audit_event" ));