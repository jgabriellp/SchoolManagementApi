using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SchoolManagementApi.Models.Admin;

public class GradingConfiguration
{
    /// <summary>
    /// Total number of grading units per year (e.g., 4, 6, 8).
    /// </summary>
    public int TotalUnits { get; set; } = 6;

    /// <summary>
    /// Number of units per semester (e.g., 2, 3).
    /// Semester1 = units 1..UnitsPerSemester, Semester2 = remaining.
    /// </summary>
    public int UnitsPerSemester { get; set; } = 3;

    /// <summary>
    /// Minimum passing average (e.g., 6.0 or 7.0).
    /// </summary>
    public decimal MinimumPassingGrade { get; set; } = 6.0m;
}

public class School
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string Plan { get; set; } = "basic";
    public GradingConfiguration GradingConfig { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
