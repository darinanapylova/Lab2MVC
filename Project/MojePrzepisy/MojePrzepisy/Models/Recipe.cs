using System.ComponentModel.DataAnnotations;

namespace MojePrzepisy.Models;

public class Recipe
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nazwa jest wymagana")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Nazwa musi mieć od 3 do 100 znaków")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Podaj składniki")]
    public string Ingredients { get; set; } = "";

    [Required(ErrorMessage = "Opisz sposób przygotowania")]
    public string Instructions { get; set; } = "";
    [Required(ErrorMessage = "Wybierz kategorię")]
    public int CategoryId { get; set; } 
    public Category? Category { get; set; }
    public bool IsUserAdded { get; set; } = false;
    public bool IsFavorite { get; set; } = false;

}