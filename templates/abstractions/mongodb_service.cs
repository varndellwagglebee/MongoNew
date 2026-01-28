
Task<string> CreateSampleAsync(Sample sample);
Task<SampleDefinition> GetSampleAsync(string sampleId);

Task<SampleDefinition> UpdateSampleAsync(string sampleId, string name, string description);

