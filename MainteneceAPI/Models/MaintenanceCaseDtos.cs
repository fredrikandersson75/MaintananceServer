using System.ComponentModel.DataAnnotations;

namespace MainteneceAPI.Models;

/// <summary>Payload for creating a maintenance case.</summary>
public sealed record CreateMaintenanceCaseRequest
{
    [Required, MaxLength(200)]
    public required string Name { get; init; }

    [Required]
    public required DateTimeOffset Date { get; init; }

    [Required, MaxLength(2000)]
    public required string Description { get; init; }

    [Required, MaxLength(500)]
    public required string Address { get; init; }
}

/// <summary>Payload for updating a maintenance case.</summary>
public sealed record UpdateMaintenanceCaseRequest
{
    [Required, MaxLength(200)]
    public required string Name { get; init; }

    [Required]
    public required DateTimeOffset Date { get; init; }

    [Required, MaxLength(2000)]
    public required string Description { get; init; }

    [Required, MaxLength(500)]
    public required string Address { get; init; }
}

/// <summary>Represents a maintenance case returned by the API.</summary>
public sealed record MaintenanceCaseResponse(
    int Id,
    string Name,
    DateTimeOffset Date,
    string Description,
    string Address);
