using System.ComponentModel.DataAnnotations;

namespace Demo.DTO;

public class LibraryDto
{
    public int Id { get; set; }

    [Required]
    [MaxLength(5)]
    public string Name { get; set; }
}
