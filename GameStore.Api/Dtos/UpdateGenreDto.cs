using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;

public record UpdateGenreDto(
    [Required] string Name
);