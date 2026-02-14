using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SchoolManagementApi.Models.Admin;

public class UserSchoolMapping
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
}
