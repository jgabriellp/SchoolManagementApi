using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SchoolManagementApi.Models.Enums;

namespace SchoolManagementApi.Models.Tenant;

public class ReportSignature
{
    public string SignedBy { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public DateTime SignedAt { get; set; } = DateTime.UtcNow;
}

public class DevelopmentReport
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string StudentId { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string ClassId { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string AcademicYearId { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.String)]
    public Bimester Bimester { get; set; }

    public string ReportText { get; set; } = string.Empty;

    public List<ReportSignature> Signatures { get; set; } = new();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
