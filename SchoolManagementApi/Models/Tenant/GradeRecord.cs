using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SchoolManagementApi.Models.Tenant;

public class GradeRecord
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

    [BsonRepresentation(BsonType.ObjectId)]
    public string StudentId { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string ClassId { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string SubjectId { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string AcademicYearId { get; set; } = string.Empty;

    /// <summary>
    /// Flexible unit grades: key = unit number (1, 2, 3...), value = grade.
    /// Number of units varies per school (e.g., 4, 6, or any other amount).
    /// </summary>
    [BsonDictionaryOptions(MongoDB.Bson.Serialization.Options.DictionaryRepresentation.Document)]
    public Dictionary<string, decimal> UnitGrades { get; set; } = new();

    public decimal? Semester1Average { get; set; }
    public decimal? Semester2Average { get; set; }
    public decimal? AnnualAverage { get; set; }
    public decimal? RecoveryGrade { get; set; }
    public decimal? FinalGrade { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
