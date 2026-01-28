using MongoNew.Data.Abstractions.Entity;
using MongoNew.Data.Abstractions.Services.Models;

using MongoDB.Driver;


namespace MongoNew.Data.Abstractions.Services;
public interface ISampleService
{
   
 
   
   
Task<string> CreateSampleAsync(Sample sample);
Task<SampleDefinition> GetSampleAsync(string sampleId);

Task<SampleDefinition> UpdateSampleAsync(string sampleId, string name, string description);


   
}