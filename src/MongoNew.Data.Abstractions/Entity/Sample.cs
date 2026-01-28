
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;



namespace MongoNew.Data.Abstractions.Entity;

public record Sample
{
   
private string _description;

[Key]
public ObjectId Id { get; set; } = ObjectId.GenerateNewId();
public required string Name { get; set; }

public required string Description { get; set; }

public required string CreatedBy { get; set; }
public string CreatedDate { get; set; } = DateTimeOffset.UtcNow.ToString();

}