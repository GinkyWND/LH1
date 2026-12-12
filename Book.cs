
using System.ComponentModel.DataAnnotations;

namespace BookShelf.Models;

public class Book
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Укажите название")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите автора")]
    [StringLength(100)]
    public string Author { get; set; } = string.Empty;

    [Range(1450, 2100, ErrorMessage = "Год должен быть от 1450 до 2100")]
    public int Year { get; set; }

    [Range(1, 10000)]
    public int Pages { get; set; }
}
