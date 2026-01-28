protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.HasDefaultSchema("mongonew");

    var sampleTableBuilder = modelBuilder
        .Entity<Sample>()
        .ToTable("sample");
    sampleTableBuilder.HasKey(x => x.Id);
    sampleTableBuilder.Property(x => x.Id)
        .UseIdentityAlwaysColumn()
        .HasColumnName("id");
    sampleTableBuilder.Property(x => x.Name).HasColumnName("name");
    
    sampleTableBuilder.Property(x => x.Description).HasColumnName("description");
    
    sampleTableBuilder.Property(x => x.CreatedBy).HasColumnName("created_by");
    sampleTableBuilder.Property(x => x.CreatedDate).HasColumnName("created_date");
}

