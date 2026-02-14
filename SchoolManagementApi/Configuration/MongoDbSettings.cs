namespace SchoolManagementApi.Configuration;

public class MongoDbSettings
{
    public const string SectionName = "MongoDb";

    public string ConnectionString { get; set; } = string.Empty;
    public string AdminDatabaseName { get; set; } = "school_admin";
}
