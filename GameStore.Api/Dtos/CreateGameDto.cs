
using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;

public record CreateGameDto(
  [Required][StringLength(50)] string Name,
  [Required] int GenreId,
  [Required][Range(0, 1000)] decimal Price,
  [Required] DateOnly ReleaseDate
);