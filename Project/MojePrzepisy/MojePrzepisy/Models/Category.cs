using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MojePrzepisy.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Kategoria")]
        public required string Name { get; set; }

        public List<Recipe>? Recipes { get; set; }
    }
}