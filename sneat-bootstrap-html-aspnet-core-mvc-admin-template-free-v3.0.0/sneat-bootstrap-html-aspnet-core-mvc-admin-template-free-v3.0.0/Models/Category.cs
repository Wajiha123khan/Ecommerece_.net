using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
 
namespace AspnetCoreMvcFull.Models;

public class Category
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]

    public string? Id { get; set; } //// nullable: MongoDB assigns on insert
    public string Name { get; set; } = string.Empty;        // display label
    public string Slug { get; set; }  = string.Empty;        // URL-safe: "mobile-phones"
    public string? Description { get; set; }
    public string? ParentCategoryId { get; set; }// null = root, value = subcategory
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }                 // set once on Create
    public DateTime UpdatedAt { get; set; }                 // updated on every Update  ← added

}