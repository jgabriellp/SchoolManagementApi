using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SchoolManagementApi.Models.Enums;

namespace SchoolManagementApi.Models.Tenant;

public class AttendanceRecord
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

    [BsonRepresentation(BsonType.ObjectId)]
    public string StudentId { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string ClassId { get; set; } = string.Empty;

    public int Month { get; set; }
    public int Year { get; set; }

    public Dictionary<string, AttendanceStatus> Days { get; set; } = new();

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
