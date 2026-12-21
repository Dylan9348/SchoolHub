
using System.ComponentModel.DataAnnotations;

namespace SchoolHub.Infrastructure.Options;

public sealed class PostgresOptions
{
    public const string SectionName = "Postgres";

    [Required]
    public string Port { get; init; } = default!;
    
    [Required]
    public string Host { get; init; } = default!;
    
    [Required]
    public string Username { get; init; } = default!;
    
    [Required]
    public string Database { get; init; } = default!;
    
    [Required]
    public string Password { get; init; } = default!;
}
