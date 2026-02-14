using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SchoolManagementApi.Models.Enums;

namespace SchoolManagementApi.Models.Tenant;

public class TeacherAssignment
{
    [BsonRepresentation(BsonType.ObjectId)]
    public string TeacherId { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string SubjectId { get; set; } = string.Empty;
}

public class Class
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.String)]
    public ClassType Type { get; set; }

    [BsonRepresentation(BsonType.ObjectId)]
    public string AcademicYearId { get; set; } = string.Empty;

    public string GradeLevel { get; set; } = string.Empty;
    public string Shift { get; set; } = string.Empty;

    public List<TeacherAssignment> TeacherAssignments { get; set; } = new();

    [BsonRepresentation(BsonType.ObjectId)]
    public List<string> StudentIds { get; set; } = new();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
