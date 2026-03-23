using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos.Game;

public record UpdateGameDto(
    int Id,
    [Required] [StringLength(100)] string Name,
    [Required] [StringLength(100)] string Genre,
    [Range(1,100)] decimal Price,
    DateOnly ReleaseDate
);