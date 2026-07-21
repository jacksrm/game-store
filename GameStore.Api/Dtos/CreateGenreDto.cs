using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;

public record CreateGenreDto(
    [Required] string Name
);