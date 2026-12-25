using System.ComponentModel.DataAnnotations;

namespace SalonApp.Data.Options;

public class DatabaseOptions
{
    public const string SectionName = "Database";

    [Required]
    public string ConnectionString { get; init; } = "";

    [Range(1, 300)]
    public int CommandTimeoutSeconds { get; init; } = 30;

    public bool EnableSensitiveDataLogging { get; init; }
}
