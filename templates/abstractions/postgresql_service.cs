Task<int> CreateSampleAsync(Sample sample);
Task<SampleDefinition> GetSampleAsync(int sampleId);

Task UpdateSampleAsync(int sampleId, string name, string description);
